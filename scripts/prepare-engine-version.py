#!/usr/bin/env python3
"""Prepare an exact upstream engine tag with the reviewed Android patch.

Never substitute a different engine version when a port does not apply.
"""
import argparse
import hashlib
import json
import os
import pathlib
import re
import shutil
import subprocess
import sys

parser = argparse.ArgumentParser()
parser.add_argument('version')
parser.add_argument('--no-shim', action='store_true',
                    help='Do not apply the single-window shim (Android virtual windows), which is otherwise applied '
                         'for the versions that have one. Prepared in its own directory (engine/versions/VERSION-noshim).')
parser.add_argument('--with-shim', action='store_true', help=argparse.SUPPRESS)  # the default now; kept for old scripts
parser.add_argument('--fallback-previous', action='store_true',
                    help='CI pre-builds only: when VERSION has no patch of its own, use the patch (and shim patch) of the '
                         'closest lower point release on the same major.minor line. It must apply without fuzz. '
                         'Never use it for a release.')
args = parser.parse_args()
if not re.fullmatch(r'[0-9]+(?:\.[0-9]+){2,3}(?:-[A-Za-z0-9._-]+)?', args.version):
    raise SystemExit('Expected an upstream engine version, not a path or arbitrary ref.')
root = pathlib.Path(__file__).resolve().parent.parent
repository = root / 'engine/RobustToolbox'
if args.no_shim and args.with_shim:
    raise SystemExit('--no-shim and --with-shim contradict each other.')
# The variant without the shim lives in its own directory so it can never be mistaken for the public tree.
destination = root / 'engine/versions' / (args.version + ('-noshim' if args.no_shim else ''))
patches = [root / 'patches/engine-versions' / (args.version + '.patch'),
           root / 'patches/robust-android-platform.patch',
           root / 'patches/engine-versions/288.1.2.patch',
           root / 'patches/engine-versions/283.1.5.patch',
           root / 'patches/engine-versions/275.2.5.patch',
           root / 'patches/engine-versions/264.0.15.patch']
patches = [candidate for candidate in patches if candidate.exists()]
fallback = {}  # base patch names used instead of exact ones (--fallback-previous)
if args.fallback_previous:
    sys.path.insert(0, str(pathlib.Path(__file__).resolve().parent))
    import patch_fallback
    if not (root / 'patches/engine-versions' / (args.version + '.patch')).exists():
        base = patch_fallback.closest_lower(root / 'patches/engine-versions', args.version)
        if base is None:
            raise SystemExit(f'No patch for {args.version} and no lower point release with one on its line.')
        patches = [base]  # only this one: none of the generic candidates
        fallback['patch'] = base.name
# Single-window shim (Android virtual windows): a second patch on top of the Android one, for the exact versions
# that have it (the OpenDream engine and its point releases). It never replaces the Android patch and is not a candidate for it.
# In the engine it only does something while an OpenDream game runs on Android (or when
# ROBUST_ANDROID_SINGLE_WINDOW=always); an SS14 server keeps its behaviour.
shim_patch = None
if not args.no_shim:
    candidate_shim = root / 'patches/engine-versions' / (args.version + '-single-window-shim.patch')
    if candidate_shim.exists():
        shim_patch = candidate_shim
    elif args.fallback_previous and patch_fallback.closest_lower(
            root / 'patches/engine-versions', args.version, patch_fallback.SHIM_SUFFIX):
        shim_patch = patch_fallback.closest_lower(root / 'patches/engine-versions', args.version, patch_fallback.SHIM_SUFFIX)
        fallback['shim'] = shim_patch.name
    elif args.with_shim:
        raise SystemExit(f'There is no single-window shim patch for {args.version}.')

# Security patch shared by every version (UriOpener must not trust virtual members of a content Uri). It does not
# belong to the Android port, so a version cannot opt out of it, and it is applied on top of the Android patch.
security_patch = root / 'patches/engine-versions/security-uriopener.patch'
if not security_patch.exists():
    raise SystemExit('patches/engine-versions/security-uriopener.patch is missing.')

def git(directory, *arguments, **options):
    return subprocess.run(['git', '-C', str(directory), *arguments], check=True, **options)

if not destination.exists():
    git(repository, 'fetch', '--depth', '1', 'origin', f'refs/tags/v{args.version}')
    git(repository, 'worktree', 'add', '--detach', str(destination), 'FETCH_HEAD')
# A submodule that exists in the shared module store under the same name but a different URL in
# another version (NetSerializer moved repositories) keeps its old remote; sync before updating.
git(destination, 'submodule', 'init')
git(destination, 'submodule', 'sync', '--recursive')
git(destination, 'submodule', 'update', '--init', '--recursive')
marker = destination / '.android-platform-patch.json'

def fail_unless_applies(candidate):
    """git apply --check (no fuzz); on failure name the file and hunk that do not fit, and exit 1."""
    result = subprocess.run(['git', '-C', str(destination), 'apply', '--check', str(candidate)],
                            capture_output=True, text=True)
    if result.returncode != 0:
        raise SystemExit(f'{candidate.name} (base for {args.version}) does not apply without fuzz:\n' + result.stderr)

def report_fallback():
    """Say which base patches were used and keep ready-to-commit copies under artifacts/patch-copies."""
    if not fallback:
        return
    copies = root / 'artifacts/patch-copies'
    copies.mkdir(parents=True, exist_ok=True)
    lines = []
    if 'patch' in fallback:
        shutil.copyfile(patches[0], copies / (args.version + '.patch'))
        lines.append(f"{args.version}: built from {fallback['patch']} (fallback); copy saved as {args.version}.patch")
    if 'shim' in fallback:
        shutil.copyfile(shim_patch, copies / (args.version + '-single-window-shim.patch'))
        lines.append(f"{args.version}: single-window shim from {fallback['shim']} (fallback)")
    for line in lines:
        print(line, file=sys.stderr)
    if os.environ.get('GITHUB_STEP_SUMMARY'):
        with open(os.environ['GITHUB_STEP_SUMMARY'], 'a', encoding='utf-8') as summary:
            summary.write(''.join(f'- {line}\n' for line in lines))
def accepts(candidate, reverse=False):
    command = ['git', '-C', str(destination), 'apply', '--check']
    if reverse: command.append('--reverse')
    return subprocess.run(command + [str(candidate)], capture_output=True).returncode == 0
patch = next((candidate for candidate in patches if accepts(candidate, reverse=True) or accepts(candidate)), None)
if marker.exists():
    recorded = json.loads(marker.read_text())
    patch = next((candidate for candidate in patches if hashlib.sha256(candidate.read_bytes()).hexdigest() == recorded['patch']), patch)
if patch is None:
    if 'patch' in fallback:
        fail_unless_applies(patches[0])
    git(destination, 'apply', '--check', str(patches[0]))
    raise SystemExit('No reviewed Android patch applies to this exact engine version.')
def state(security=True):
    diff = subprocess.check_output(['git', '-C', str(destination), 'diff', 'HEAD', '--binary'])
    commit = subprocess.check_output(['git', '-C', str(destination), 'rev-parse', 'HEAD'], text=True).strip()
    result = dict(commit=commit, patch=hashlib.sha256(patch.read_bytes()).hexdigest(),
                  changes=hashlib.sha256(diff).hexdigest())
    if shim_patch:
        result['shim'] = hashlib.sha256(shim_patch.read_bytes()).hexdigest()
    if fallback:
        result['fallback'] = fallback
    if security:
        result['security'] = hashlib.sha256(security_patch.read_bytes()).hexdigest()
    return result

def apply_shim():
    """Apply the single-window shim (if this version has one) and make its new files visible to git diff."""
    if shim_patch is None:
        return
    reverse = subprocess.run(['git', '-C', str(destination), 'apply', '--reverse', '--check', str(shim_patch)],
                             capture_output=True).returncode == 0
    if not reverse:
        if 'shim' in fallback:
            fail_unless_applies(shim_patch)
        git(destination, 'apply', '--check', str(shim_patch))
        git(destination, 'apply', str(shim_patch))
    text = shim_patch.read_text(encoding='utf-8')
    created = re.findall(r'^diff --git a/(\S+) b/\S+\nnew file mode', text, re.MULTILINE)
    if created:
        git(destination, 'add', '-N', '--', *created)

def apply_security():
    """Apply the shared security patch. A tree that already has it (a newer upstream tag) is left alone.
    Falls back to a three-way apply for a version where the plain apply does not fit."""
    if subprocess.run(['git', '-C', str(destination), 'apply', '--reverse', '--check', str(security_patch)],
                      capture_output=True).returncode == 0:
        return
    if subprocess.run(['git', '-C', str(destination), 'apply', '--check', str(security_patch)],
                      capture_output=True).returncode == 0:
        git(destination, 'apply', str(security_patch))
        return
    # Three-way needs the blobs of the patch; it stages the result, which is fine for this tree.
    result = subprocess.run(['git', '-C', str(destination), 'apply', '--3way', str(security_patch)],
                            capture_output=True, text=True)
    if result.returncode != 0:
        raise SystemExit('The security patch does not apply to this engine version:\n' + result.stdout + result.stderr)

if marker.exists():
    recorded = json.loads(marker.read_text())
    if 'security' not in recorded and recorded == state(security=False):
        # Prepared before the security patch existed and untouched since: bring it up to date.
        apply_security()
        marker.write_text(json.dumps(state(), indent=2) + '\n')
        report_fallback()
        print(destination)
        raise SystemExit(0)
    if recorded != state():
        raise SystemExit('Prepared engine changed; review it before applying a new patch.')
    report_fallback()
    print(destination)
    raise SystemExit(0)
already_applied = subprocess.run(['git', '-C', str(destination), 'apply', '--reverse',
                                  '--check', str(patch)], capture_output=True).returncode == 0
if not already_applied:
    git(destination, 'apply', '--check', str(patch))
    git(destination, 'apply', str(patch))
# InputManager keeps the original event constructors; the removed action
# overlay no longer synthesizes cross-version mouse/modifier events.
# Keep the original protocol/API while applying the same ImageSharp security
# patch level used by the latest upstream engine. Do not disable NuGet auditing.
packages = destination / 'Directory.Packages.props'
if packages.exists():
    original = packages.read_text(encoding='utf-8-sig')
    def image_version(match):
        current = tuple(map(int, match.group(1).split('.')))
        return match.group(0).replace(match.group(1), '3.1.12') if current < (3, 1, 12) and current[:2] == (3, 1) else match.group(0)
    patched = re.sub(r'<PackageVersion Include="SixLabors.ImageSharp" Version="([0-9.]+)"', image_version, original)
    if patched != original: packages.write_text(patched)
git(destination, 'add', '-N', '--', 'Robust.Client/Input/TouchFingerEventArgs.cs',
    'Robust.Client/UserInterface/Mobile')
apply_shim()
apply_security()
marker.write_text(json.dumps(state(), indent=2) + '\n')
report_fallback()
print(destination)
