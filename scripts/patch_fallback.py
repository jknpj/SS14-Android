"""Pick the patch of the closest lower point release on the same major.minor line (CI pre-builds only)."""
import re

SHIM_SUFFIX = '-single-window-shim'
NUMERIC = r'[0-9]+(?:\.[0-9]+){2,3}'


def version_key(version):
    return tuple(int(part) for part in version.split('.'))


def closest_lower(patch_dir, version, suffix=''):
    """The patch '<v><suffix>.patch' with the highest v below `version` on its line, or None.

    The exact version is never a candidate: this is only asked for when it has no patch of its own.
    """
    if not re.fullmatch(NUMERIC, version):
        return None
    line = version_key(version)[:2]
    best = None
    for path in patch_dir.glob('*.patch'):
        match = re.fullmatch(f'({NUMERIC})' + re.escape(suffix) + r'\.patch', path.name)
        if not match:
            continue
        candidate = version_key(match.group(1))
        if candidate[:2] == line and candidate < version_key(version) and (best is None or candidate > best[0]):
            best = (candidate, path)
    return best[1] if best else None


def base_version(path, suffix=''):
    return path.name[:-len(suffix + '.patch')]
