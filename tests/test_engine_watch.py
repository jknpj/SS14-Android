"""Comparison logic of scripts/engine_watch.py: revoked builds, missed redirects, hub demand, module match."""
import contextlib
import io
import pathlib
import sys
import unittest

sys.path.insert(0, str(pathlib.Path(__file__).resolve().parent.parent / 'scripts'))
import engine_watch as w  # noqa: E402

PLATFORM = {'url': 'https://example.test/x.zip', 'sha256': 'aa', 'sig': 'bb'}


def build(**extra):
    return dict({'insecure': False, 'platforms': {'android-arm64': PLATFORM}}, **extra)


def alias(target, insecure=True):
    return {'insecure': insecure, 'redirect': target, 'platforms': {}}


# Upstream revoked 1.0.1 in favour of 1.0.2; 1.0.0 chains to it. 2.0.0 is fine. 1.0.3 is brand new.
OFFICIAL = {
    '1.0.0': {'insecure': True, 'redirect': '1.0.1'},
    '1.0.1': {'insecure': True, 'redirect': '1.0.2'},
    '1.0.2': {'insecure': False},
    '2.0.0': {'insecure': False},
    '3.0.0': {'insecure': True},
}
CATALOG = {'1.0.2': build(), '2.0.0': build(), '1.0.0': alias('1.0.2'), '1.0.1': alias('1.0.2')}


class RevokedServedVersion(unittest.TestCase):
    def test_a_clean_catalogue_has_no_findings(self):
        self.assertEqual(w.check_revoked(CATALOG, OFFICIAL), [])

    def test_a_served_build_that_upstream_revoked_is_flagged_with_its_replacement(self):
        official = dict(OFFICIAL, **{'1.0.2': {'insecure': True, 'redirect': '1.0.3'}, '1.0.3': {'insecure': False}})
        found = w.check_revoked(CATALOG, official)
        self.assertEqual([(f['version'], f['replacement']) for f in found], [('1.0.2', '1.0.3')])

    def test_a_revoked_build_without_a_replacement_has_none_to_suggest(self):
        found = w.check_revoked(dict(CATALOG, **{'3.0.0': build()}), OFFICIAL)
        self.assertEqual([(f['version'], f['replacement']) for f in found], [('3.0.0', None)])

    def test_a_redirect_to_nothing_is_flagged(self):
        found = w.check_revoked(dict(CATALOG, **{'1.0.5': alias('9.9.9')}), OFFICIAL)
        self.assertEqual([f['version'] for f in found], ['1.0.5'])


class MissedRedirect(unittest.TestCase):
    def test_mirrored_redirects_are_clean(self):
        self.assertEqual(w.check_redirects(CATALOG, OFFICIAL), [])

    def test_a_new_official_redirect_we_lack_is_flagged_once_per_target(self):
        official = dict(OFFICIAL, **{'1.0.3': {'redirect': '1.0.2'}, '1.0.4': {'redirect': '1.0.2'}})
        found = w.check_redirects(CATALOG, official)
        self.assertEqual(len(found), 1)
        self.assertEqual((found[0]['target'], found[0]['aliases'], found[0]['replacement']), ('1.0.2', ['1.0.3', '1.0.4'], None))

    def test_a_redirect_to_a_target_we_did_not_build_asks_for_that_build(self):
        official = dict(OFFICIAL, **{'1.0.2': {'insecure': True, 'redirect': '1.0.3'}, '1.0.3': {'insecure': False}})
        catalog = {'1.0.2': build(), '1.0.0': alias('1.0.2')}
        found = w.check_redirects(catalog, official)
        self.assertEqual([(f['target'], f['replacement']) for f in found], [('1.0.3', '1.0.3')])
        self.assertEqual(found[0]['aliases'], ['1.0.0', '1.0.1'])

    def test_a_chain_is_mirrored_to_its_final_target(self):
        catalog = dict(CATALOG, **{'1.0.0': alias('1.0.1')})
        found = w.check_redirects(catalog, OFFICIAL)
        self.assertEqual([(f['target'], f['aliases']) for f in found], [('1.0.2', ['1.0.0'])])

    def test_lines_we_do_not_serve_are_ignored_and_an_invented_redirect_is_flagged(self):
        official = dict(OFFICIAL, **{'9.0.0': {'redirect': '9.0.1'}, '9.0.1': {'insecure': False}})
        self.assertEqual(w.check_redirects(CATALOG, official), [])
        found = w.check_redirects(dict(CATALOG, **{'3.0.1': alias('2.0.0')}), OFFICIAL)
        self.assertEqual([f['aliases'] for f in found], [['3.0.1']])


class HubDemand(unittest.TestCase):
    def test_versions_that_resolve_to_a_safe_build_are_fine(self):
        requested = {'1.0.0': dict(servers=2, players=5), '2.0.0': dict(servers=1, players=1)}
        self.assertEqual(w.check_demand(CATALOG, OFFICIAL, requested), ([], []))

    def test_a_served_line_version_we_lack_is_a_finding_with_counts_and_a_build(self):
        official = dict(OFFICIAL, **{'2.0.1': {'redirect': '2.0.3'}, '2.0.3': {'insecure': False}})
        requested = {'2.0.1': dict(servers=3, players=40), '2.0.0': dict(servers=9, players=90)}
        found, info = w.check_demand(CATALOG, official, requested)
        self.assertEqual([(f['version'], f['servers'], f['players'], f['replacement']) for f in found],
                         [('2.0.1', 3, 40, '2.0.3')])
        self.assertEqual(info, [])

    def test_an_unported_line_is_info_only_even_with_many_players(self):
        official = dict(OFFICIAL, **{'4.0.0': {'redirect': '4.0.2'}, '4.0.2': {'insecure': False}})
        found, info = w.check_demand(CATALOG, official, {'4.0.0': dict(servers=30, players=900)})
        self.assertEqual(found, [])
        self.assertEqual([(f['version'], f['servers'], f['players']) for f in info], [('4.0.0', 30, 900)])

    def test_a_redirect_only_gap_asks_for_no_build(self):
        official = dict(OFFICIAL, **{'2.0.1': {'redirect': '2.0.0'}})
        found, _ = w.check_demand(CATALOG, official, {'2.0.1': dict(servers=1, players=1)})
        self.assertEqual([(f['version'], f['replacement']) for f in found], [('2.0.1', None)])

    def test_a_revoked_resolution_counts_and_unknown_versions_have_no_build(self):
        official = dict(OFFICIAL, **{'2.0.0': {'insecure': True, 'redirect': '2.0.1'}, '2.0.1': {'insecure': False}})
        requested = {'2.0.0': dict(servers=1, players=7), '2.0.9': dict(servers=1, players=70)}
        found, _ = w.check_demand(CATALOG, official, requested)
        self.assertEqual([(f['version'], f['replacement']) for f in found], [('2.0.9', None), ('2.0.0', '2.0.1')])
    def test_the_hub_answer_is_validated_and_tallied(self):
        self.assertEqual(w.engine_version_of({'build': {'engine_version': '299.2.4'}}), '299.2.4')
        for bad in ({'build': {'engine_version': '1.0; rm -rf /'}}, {'build': None}, [], None, {'build': {'engine_version': 5}}):
            self.assertIsNone(w.engine_version_of(bad))
        servers = w.hub_servers([{'address': 'a', 'statusData': {'players': 4}}, {'address': 'b'}, 'junk', {'address': 7}])
        self.assertEqual(servers, [('a', 4), ('b', 0)])
        self.assertEqual(w.tally(servers, {'a': '1.0.0', 'b': '1.0.0'}), {'1.0.0': dict(servers=2, players=4)})


def dll_for(version):
    return (True, version + '.0')


class ModuleMatch(unittest.TestCase):
    official = {'1.0.0': {'platforms': {}}, '2.0.0': {'platforms': {}}}

    def modules(self, *keys):
        return {'modules': {'Robust.Client.WebView': {'versions': {
            key: {'platforms': {rid: dict(PLATFORM, sha256=key) for rid in ('android-arm64', 'android-x64')}} for key in keys}}}}

    def run_check(self, keys, shim, built, official=None):
        official_modules = {'modules': {'Robust.Client.WebView': {'versions': official or self.official}}}
        return w.check_modules(CATALOG, official_modules, self.modules(*keys), shim, lambda p: built[p['sha256']])

    def test_a_module_built_for_the_exact_engine_passes(self):
        self.assertEqual(self.run_check(['1.0.0'], {'1.0.2'}, {'1.0.0': dll_for('1.0.2')}), [])

    def test_a_module_built_for_the_wrong_version_is_flagged_per_platform(self):
        found = self.run_check(['1.0.0'], {'1.0.2'}, {'1.0.0': dll_for('1.0.1')})
        self.assertEqual(len(found), 2)
        self.assertIn('engine 1.0.2: Robust.Client.WebView 1.0.0/android-arm64 was built for engine 1.0.1.0', found[0]['problem'])

    def test_a_key_the_official_list_lacks_is_flagged(self):
        found = self.run_check(['1.0.0', '1.0.2'], {'1.0.2'}, {'1.0.0': dll_for('1.0.2'), '1.0.2': dll_for('1.0.2')})
        self.assertTrue(any('key 1.0.2 is not in the official modules.json' in f['problem'] for f in found))

    def test_a_package_that_cannot_be_inspected_is_flagged_and_engines_without_the_shim_are_skipped(self):
        found = self.run_check(['1.0.0'], {'1.0.2'}, {'1.0.0': (False, None)})
        self.assertEqual(len(found), 2)
        self.assertEqual(self.run_check(['1.0.0'], {'7.7.7'}, {'1.0.0': dll_for('0.0.1')}), [])


    def test_only_the_newest_shim_build_needs_the_module_the_older_one_is_info(self):
        err = io.StringIO()
        with contextlib.redirect_stderr(err):
            found = self.run_check(['2.0.0'], {'1.0.2', '2.0.0'}, {'2.0.0': dll_for('2.0.0')})
        self.assertEqual(found, [])
        self.assertIn('INFO engine 1.0.2: no Robust.Client.WebView module: the slot serves 2.0.0', err.getvalue())

    def test_the_newest_shim_build_is_still_flagged_when_its_module_is_wrong(self):
        with contextlib.redirect_stderr(io.StringIO()):
            found = self.run_check(['2.0.0'], {'1.0.2', '2.0.0'}, {'2.0.0': dll_for('1.0.2')})
        self.assertEqual(len(found), 2)
        self.assertTrue(all(f['problem'].startswith('engine 2.0.0:') for f in found))


class Suggestions(unittest.TestCase):
    def test_order_is_revoked_then_redirects_then_demand_and_capped(self):
        findings = [dict(check='c', replacement='3.0.0'), dict(check='b', replacement='2.0.0'),
                    dict(check='a', replacement='1.0.0'), dict(check='a', replacement='1.0.0'),
                    dict(check='a', replacement=None)]
        self.assertEqual(w.suggested_builds(findings, 10), (['1.0.0', '2.0.0', '3.0.0'], []))
        self.assertEqual(w.suggested_builds(findings, 2), (['1.0.0', '2.0.0'], ['3.0.0']))

    def test_versions_sort_numerically_even_with_suffixes(self):
        self.assertLess(w.version_key('299.2.4'), w.version_key('299.10.0'))
        self.assertEqual(w.version_key('264.0.14-fix-physics'), (264, 0, 14))
        self.assertEqual(w.served_builds(CATALOG), ['1.0.2', '2.0.0'])


if __name__ == '__main__':
    unittest.main()
