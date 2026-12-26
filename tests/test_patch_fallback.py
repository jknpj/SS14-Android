"""Fallback patch selection of prepare-engine-version.py --fallback-previous."""
import pathlib
import sys
import tempfile
import unittest

sys.path.insert(0, str(pathlib.Path(__file__).resolve().parent.parent / 'scripts'))
import patch_fallback as p  # noqa: E402


class FallbackSelection(unittest.TestCase):
    def directory(self, *names):
        holder = tempfile.TemporaryDirectory()
        self.addCleanup(holder.cleanup)
        root = pathlib.Path(holder.name)
        for name in names:
            (root / name).write_text('')
        return root

    def pick(self, root, version, suffix=''):
        found = p.closest_lower(root, version, suffix)
        return found.name if found else None

    def test_the_closest_lower_point_release_of_the_same_line_wins(self):
        root = self.directory('299.3.0.patch', '299.3.1.patch', '299.2.9.patch', '299.4.0.patch')
        self.assertEqual(self.pick(root, '299.3.2'), '299.3.1.patch')

    def test_numbers_compare_numerically_not_as_text(self):
        root = self.directory('284.0.9.patch', '284.0.11.patch', '284.0.2.patch')
        self.assertEqual(self.pick(root, '284.0.12'), '284.0.11.patch')
        self.assertEqual(self.pick(root, '284.0.10'), '284.0.9.patch')

    def test_other_lines_and_higher_versions_are_never_used(self):
        root = self.directory('299.2.4.patch', '299.4.0.patch', '300.3.0.patch', '299.3.5.patch')
        self.assertIsNone(self.pick(root, '299.3.2'))
        self.assertIsNone(self.pick(root, '299.3.5'))  # the exact version is not its own fallback

    def test_nothing_to_fall_back_on_gives_none(self):
        self.assertIsNone(self.pick(self.directory(), '299.3.2'))
        self.assertIsNone(self.pick(self.directory('security-uriopener.patch'), '299.3.2'))
        self.assertIsNone(self.pick(self.directory('299.3.1.patch'), 'not-a-version'))

    def test_shim_patches_are_chosen_on_their_own_and_never_as_the_plain_patch(self):
        root = self.directory('299.2.2.patch', '299.2.3.patch', '299.2.2-single-window-shim.patch',
                              '299.2.3-single-window-shim.patch')
        self.assertEqual(self.pick(root, '299.2.5'), '299.2.3.patch')
        self.assertEqual(self.pick(root, '299.2.5', p.SHIM_SUFFIX), '299.2.3-single-window-shim.patch')
        # A newer plain patch without a shim does not hide the closest lower one that has a shim.
        root = self.directory('299.2.2.patch', '299.2.4.patch', '299.2.2-single-window-shim.patch')
        self.assertEqual(self.pick(root, '299.2.5'), '299.2.4.patch')
        self.assertEqual(self.pick(root, '299.2.5', p.SHIM_SUFFIX), '299.2.2-single-window-shim.patch')

    def test_a_line_without_a_shim_gets_none(self):
        root = self.directory('299.3.0.patch', '299.3.1.patch', '299.2.4-single-window-shim.patch')
        self.assertIsNone(self.pick(root, '299.3.2', p.SHIM_SUFFIX))

    def test_select_uses_exact_patches_and_never_falls_back_without_the_flag(self):
        root = self.directory('299.2.3.patch', '299.2.3-single-window-shim.patch')
        self.assertEqual(p.select(root, '299.2.3')[2], {})
        self.assertEqual([x.name if x else None for x in p.select(root, '299.2.3')[:2]],
                         ['299.2.3.patch', '299.2.3-single-window-shim.patch'])
        self.assertEqual(p.select(root, '299.2.4'), (None, None, {}))

    def test_select_falls_back_to_the_closest_lower_patch_and_its_shim(self):
        root = self.directory('299.2.3.patch', '299.2.3-single-window-shim.patch')
        plain, shim, fallback = p.select(root, '299.2.4', fallback_previous=True)
        self.assertEqual((plain.name, shim.name), ('299.2.3.patch', '299.2.3-single-window-shim.patch'))
        self.assertEqual(fallback, {'patch': '299.2.3.patch', 'shim': '299.2.3-single-window-shim.patch'})
        self.assertEqual(p.select(root, '299.2.4', no_shim=True, fallback_previous=True)[1:], (None, {'patch': '299.2.3.patch'}))
        self.assertEqual(p.select(root, '300.0.0', fallback_previous=True), (None, None, {}))

    def test_a_version_with_its_own_plain_patch_and_no_shim_gets_no_shim(self):
        root = self.directory('299.2.3.patch', '299.2.4.patch', '299.2.3-single-window-shim.patch')
        plain, shim, fallback = p.select(root, '299.2.4', fallback_previous=True)
        self.assertEqual((plain.name, shim, fallback), ('299.2.4.patch', None, {}))

    def test_base_version_names_the_source_release(self):
        root = self.directory('299.2.3-single-window-shim.patch')
        found = p.closest_lower(root, '299.2.5', p.SHIM_SUFFIX)
        self.assertEqual(p.base_version(found, p.SHIM_SUFFIX), '299.2.3')


if __name__ == '__main__':
    unittest.main()
