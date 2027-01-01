"""Module catalogue checks of verify-release.py: keys the launcher Merge would ignore, and module/engine match."""
import pathlib
import sys
import unittest

sys.path.insert(0, str(pathlib.Path(__file__).resolve().parent.parent / 'scripts'))
import module_keys as m  # noqa: E402

PLATFORM = {'url': 'https://example.test/x.zip', 'sha256': 'aa', 'sig': 'bb'}
# The shape of the official modules.json: keys without android platforms.
OFFICIAL = {'277.2.3': {'platforms': {'linux-x64': {}}}, '288.1.0': {'platforms': {'linux-x64': {}}}}


def catalogue(*keys):
    return {key: {'platforms': {'android-arm64': dict(PLATFORM, sha256=key)}} for key in keys}


class ModuleKeyChecks(unittest.TestCase):
    def test_keys_the_official_manifest_lacks_are_reported(self):
        self.assertEqual(m.keys_missing_from_official(catalogue('288.1.0'), OFFICIAL), [])
        self.assertEqual(m.keys_missing_from_official(catalogue('288.1.0', '299.2.3'), OFFICIAL), ['299.2.3'])

    def test_a_key_the_official_manifest_lacks_is_never_resolved(self):
        merged = m.merged_versions(OFFICIAL, catalogue('288.1.0', '299.2.3'))
        key, entry = m.resolve(merged, '299.2.3')
        self.assertEqual(key, '288.1.0')
        self.assertEqual(entry['platforms']['android-arm64']['sha256'], '288.1.0')

    def test_highest_key_at_or_below_the_engine_wins(self):
        merged = m.merged_versions(OFFICIAL, catalogue('277.2.3', '288.1.0'))
        self.assertEqual(m.resolve(merged, '288.1.0')[0], '288.1.0')
        self.assertEqual(m.resolve(merged, '283.1.5')[0], '277.2.3')
        self.assertIsNone(m.resolve(merged, '100.0.0'))

    def test_official_android_platforms_are_kept(self):
        official = {'288.1.0': {'platforms': {'android-arm64': {'url': 'official'}}}}
        merged = m.merged_versions(official, catalogue('288.1.0'))
        self.assertEqual(merged['288.1.0']['platforms']['android-arm64'], {'url': 'official'})

    def test_redirects_are_followed_and_loops_fail(self):
        official = {'1.0.0': {'redirect': '2.0.0'}, '2.0.0': {'platforms': {}}, '3.0.0': {'redirect': '4.0.0'},
                    '4.0.0': {'redirect': '3.0.0'}}
        self.assertEqual(m.resolve(official, '1.5.0')[0], '2.0.0')
        self.assertIsNone(m.resolve(official, '3.5.0'))

    def test_versions_compare_numerically(self):
        self.assertLess(m.parse_version('299.2.3'), m.parse_version('299.10.0'))

    def test_only_the_newest_shim_engine_is_required_to_have_the_module(self):
        self.assertEqual(m.split_shim_engines(['299.2.7', '300.0.4', '299.10.0']), (['300.0.4'], ['299.2.7', '299.10.0']))
        self.assertEqual(m.split_shim_engines(['299.2.7']), (['299.2.7'], []))
        self.assertEqual(m.split_shim_engines([]), ([], []))
        self.assertEqual(m.no_module_note('299.2.7', '300.0.4'),
                         'engine 299.2.7: no Robust.Client.WebView module: the slot serves 300.0.4')


if __name__ == '__main__':
    unittest.main()