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


def select(patch_dir, version, no_shim=False, fallback_previous=False):
    """(plain patch, shim patch, fallback) for a version; either patch is None when there is none.

    Exact patches always win. With fallback_previous a missing plain patch is replaced by the closest lower one
    of the line, and only then may the shim also fall back (a version with its own plain patch and no shim gets
    none). `fallback` names the base patches that stand in for exact ones.
    """
    fallback = {}
    plain = patch_dir / (version + '.patch')
    if not plain.exists():
        plain = closest_lower(patch_dir, version) if fallback_previous else None
        if plain is not None:
            fallback['patch'] = plain.name
    shim = None
    if not no_shim:
        exact = patch_dir / (version + SHIM_SUFFIX + '.patch')
        if exact.exists():
            shim = exact
        elif 'patch' in fallback:
            shim = closest_lower(patch_dir, version, SHIM_SUFFIX)
            if shim is not None:
                fallback['shim'] = shim.name
    return plain, shim, fallback


def base_version(path, suffix=''):
    return path.name[:-len(suffix + '.patch')]
