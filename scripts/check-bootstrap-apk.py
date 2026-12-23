#!/usr/bin/env python3
"""Check that the launcher APK can bootstrap downloaded, signed engines."""
import argparse
from pathlib import Path
import sys
import zipfile

sys.path.insert(0, str(Path(__file__).resolve().parent))
import apkscan

parser = argparse.ArgumentParser()
parser.add_argument('--apk', type=Path, required=True)
parser.add_argument('--abi', choices=['arm64-v8a', 'x86_64'], required=True)
parser.add_argument('--public-key', type=Path, default=Path(__file__).resolve().parent.parent / 'updates/android-engine-public.pub')
parser.add_argument('--allow-dev', action='store_true',
                    help='Test APK: allow the DEVELOPMENT-only launcher code. Never for a public APK.')
args = parser.parse_args()
with zipfile.ZipFile(args.apk) as archive:
    names = archive.namelist()
    assert len(names) == len(set(names)), 'Duplicate APK entries'
    assert not any(n.startswith('assets/engines/') or 'Robust.Client.Android-' in n for n in names), 'APK bundles an engine'
    assert archive.read('assets/android_signing_key') == args.public_key.read_bytes(), 'Wrong engine channel key'
    assert 'assets/update-sources.json' in names, 'Missing update sources'
    for library in ['libcoreclr.so', 'libSDL3.so', 'libopenal.so', 'libfreetype.so', 'libzstd.so', 'libsodium.so']:
        assert f'lib/{args.abi}/{library}' in names, f'Missing runtime library: {library}'
    assert any('ss14_logo' in n for n in names), 'Missing original logo'
    # A FullRelease launcher has none of the DEVELOPMENT-only strings. Requiring the launcher image to be found
    # keeps the check from passing vacuously on a layout it can't read.
    launcher_images, dev_hits = apkscan.scan_launcher(archive)
    assert launcher_images > 0, 'Could not find the launcher assembly in the APK to check it'
    if args.allow_dev:
        print(f'DEV APK allowed: launcher DEV strings present = {bool(dev_hits)}')
    else:
        assert not dev_hits, f'The launcher contains DEVELOPMENT-only strings (build with FullRelease): {dev_hits}'
print(f'Bootstrap APK verified: {args.abi}, no bundled engines, pinned key and runtime present.')
