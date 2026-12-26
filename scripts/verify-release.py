#!/usr/bin/env python3
"""Static verification of a signed release: APK, engine packages and the catalogue.

Nothing is installed or executed. Needs the Android build-tools (apksigner, aapt2) and
the python "cryptography" package. Exits non-zero when any check fails.
"""
import argparse
import hashlib
import json
import os
import pathlib
import re
import struct
import subprocess
import sys
import zipfile

sys.path.insert(0, str(pathlib.Path(__file__).resolve().parent))
import apkscan  # noqa: E402
import module_keys  # noqa: E402
from cryptography.hazmat.primitives import serialization
from cryptography.hazmat.primitives.asymmetric.ed25519 import Ed25519PublicKey

# Pins of the previous maintainer's trust root. None of them may appear in a build.
FORBIDDEN_TEXT = ['CibargStar', 'BnJ5qzNhytFxfjFD9IEfQrkMFDv', '88b3d66a87bfa6fb']
FORBIDDEN_BYTES = [bytes.fromhex('067279ab3361cad1717e3143f4811f42b90c143bfe48b79697c2bb99d3f3355a')]

parser = argparse.ArgumentParser()
parser.add_argument('--apk', type=pathlib.Path)
parser.add_argument('--build-tools', type=pathlib.Path, help='Directory with apksigner and aapt2')
parser.add_argument('--cert-sha256-file', type=pathlib.Path, default=pathlib.Path('updates/apk-certificate-sha256.txt'))
parser.add_argument('--public-key', type=pathlib.Path, default=pathlib.Path('updates/android-engine-public.pub'))
parser.add_argument('--engines', type=pathlib.Path, help='Directory with Robust.Client.Android-*.zip and .zip.sig')
parser.add_argument('--catalog', type=pathlib.Path, help='engines.json to check')
parser.add_argument('--modules', type=pathlib.Path, help='Directory with Robust.Client.WebView_*.zip and .zip.sig')
parser.add_argument('--module-catalog', type=pathlib.Path, help='modules.json to check')
parser.add_argument('--official', type=pathlib.Path, help='Official robust-builds manifest.json')
parser.add_argument('--official-modules', type=pathlib.Path,
                    help='Official robust-builds modules.json (needs --module-catalog; with --catalog and --modules it also'
                         ' checks that the module every single-window-shim engine resolves to was built for it)')
parser.add_argument('--updates-branch', default='updates',
                    help='Branch the APK reads its catalogues from. Only a staging build uses another one.')
parser.add_argument('--rollback', action='store_true', help='Accept a 299.2.2 package without the shim (rolling back to an older package)')
parser.add_argument('--allow-unfixed-uri', action='store_true',
                    help='Accept an engine package built before the UriOpener security patch (checking an old package only)')
parser.add_argument('--allow-version', action='append', default=[], help='Expected concrete engine version (repeatable)')
args = parser.parse_args()
if args.official_modules and not args.module_catalog:
    parser.error('--official-modules needs --module-catalog')
failures = []
shim_engines = set()


def check(ok, message):
    print(('PASS  ' if ok else 'FAIL  ') + message)
    if not ok:
        failures.append(message)


def lz4_block(data, position, length):
    out = bytearray()
    i = position
    while len(out) < length:
        token = data[i]
        i += 1
        literals = token >> 4
        if literals == 15:
            while True:
                extra = data[i]
                i += 1
                literals += extra
                if extra != 255:
                    break
        out += data[i:i + literals]
        i += literals
        if len(out) >= length:
            break
        offset = data[i] | (data[i + 1] << 8)
        i += 2
        match = token & 15
        if match == 15:
            while True:
                extra = data[i]
                i += 1
                match += extra
                if extra != 255:
                    break
        match += 4
        start = len(out) - offset
        for k in range(match):
            out.append(out[start + k])
    return bytes(out[:length])


def expand(blob):
    """Yield the blob and every LZ4 ('XALZ') compressed assembly inside an Android assembly store."""
    yield blob
    position = blob.find(b'XALZ')
    while position != -1:
        length = struct.unpack_from('<I', blob, position + 8)[0]
        if 0 < length < 256 * 1024 * 1024:
            try:
                yield lz4_block(blob, position + 12, length)
            except (IndexError, ValueError):
                pass
        position = blob.find(b'XALZ', position + 4)


def forbidden_in(blob):
    hits = []
    for text in FORBIDDEN_TEXT:
        for encoded in (text.encode('ascii'), text.encode('utf-16-le')):
            if encoded in blob:
                hits.append(text)
    for raw in FORBIDDEN_BYTES:
        if raw in blob:
            hits.append(raw.hex()[:16] + '...')
    return hits


def scan_archive(archive, label, expand_blobs):
    found = {}
    scanned = 0
    for info in archive.infolist():
        if info.is_dir() or info.filename.startswith('META-INF/'):
            continue
        data = archive.read(info.filename)
        for part in (expand(data) if expand_blobs and info.filename.endswith('.blob.so') else [data]):
            scanned += 1
            for hit in forbidden_in(part):
                found.setdefault(info.filename, set()).add(hit)
    check(not found, f'{label}: no old-maintainer strings or key in {scanned} scanned images/files'
          + ('' if not found else f' -> {found}'))


def tool(name):
    base = args.build_tools or max(pathlib.Path(os.environ['ANDROID_HOME']).glob('build-tools/*'))
    for suffix in ('.bat', '.exe', ''):
        candidate = pathlib.Path(base) / (name + suffix)
        if candidate.exists():
            return str(candidate)
    raise SystemExit('Missing build tool: ' + name)


public = serialization.load_pem_public_key(args.public_key.read_bytes())
assert isinstance(public, Ed25519PublicKey)

if args.apk:
    expected = args.cert_sha256_file.read_text().strip()
    result = subprocess.run([tool('apksigner'), 'verify', '--verbose', '--print-certs', str(args.apk)],
                            capture_output=True, text=True)
    print(result.stdout.strip())
    check(result.returncode == 0, 'apksigner verify succeeds')
    check('Verified using v2 scheme (APK Signature Scheme v2): true' in result.stdout, 'signed with the v2 scheme')
    check('Verified using v3 scheme (APK Signature Scheme v3): true' in result.stdout, 'signed with the v3 scheme')
    digests = set(re.findall(r'certificate SHA-256 digest: ([0-9a-f]{64})', result.stdout))
    check(digests == {expected}, f'signer certificate SHA-256 equals {expected}')
    dump = subprocess.run([tool('aapt2'), 'dump', 'badging', str(args.apk)], capture_output=True, text=True)
    badging = dump.stdout
    check(dump.returncode == 0 and badging.startswith('package:'), 'aapt2 dump badging succeeds and returns a package')
    # Only meaningful when the dump itself worked, otherwise the absence below would pass vacuously.
    check(dump.returncode == 0 and 'application-debuggable' not in badging, 'manifest is not debuggable')
    check('package: name=\'io.ss14.android\'' in badging, 'package id io.ss14.android')
    with zipfile.ZipFile(args.apk) as native:
        check(not any(re.search(r'lib/[^/]+/(libmscordbi|libmscordaccore)\.so$', n) for n in native.namelist()),
              'no managed-debugger shims (libmscordbi, libmscordaccore) in the APK')
    with zipfile.ZipFile(args.apk) as archive:
        check(archive.read('assets/android_signing_key') == args.public_key.read_bytes(),
              'APK pins this repository\'s engine public key')
        names = archive.namelist()
        check(not any(n.startswith('assets/engines/') or 'Robust.Client.Android-' in n for n in names),
              'no bundled engine in the APK')
        sources = json.loads(archive.read('assets/update-sources.json'))
        check(bool(sources.get('moduleManifest')), 'update-sources.json has a moduleManifest')
        urls = [sources['engineManifest'], sources.get('moduleManifest', ''), *sources['apkManifests'].values()]
        prefix = f'https://raw.githubusercontent.com/jknpj/SS14-Android/{args.updates_branch}/'
        check(all(u.startswith(prefix) for u in urls),
              f'update-sources.json points at jknpj/SS14-Android ({args.updates_branch} branch)')
        scan_archive(archive, 'APK', True)
        # A public APK has one launcher activity and none of the WebView spike's.
        check(len(re.findall(r'^launchable-activity:', badging, re.MULTILINE)) == 1, 'exactly one launchable activity')
        manifest = subprocess.run([tool('aapt2'), 'dump', 'xmltree', '--file', 'AndroidManifest.xml', str(args.apk)],
                                  capture_output=True, text=True).stdout
        check('WebViewSpike' not in manifest and 'android:name' in manifest,
              'the manifest has no WebView spike activity')
        spike = []
        for info in archive.infolist():
            if info.filename.endswith('.blob.so'):
                for part in expand(archive.read(info.filename)):
                    if b'WebViewSpikeActivity' in part or 'WebViewSpikeActivity'.encode('utf-16-le') in part:
                        spike.append(info.filename)
        check(not spike, 'no WebViewSpikeActivity type in the assemblies' + ('' if not spike else f' -> {spike}'))
        launcher_images, dev_hits = apkscan.scan_launcher(archive)
        check(launcher_images > 0, 'the launcher assembly was found in the APK')
        check(not dev_hits, 'launcher has no DEVELOPMENT-only strings (DEADBEEF, [DEV]): FullRelease build'
              + ('' if not dev_hits else f' -> {dev_hits}'))

if args.engines:
    for archive_path in sorted(args.engines.glob('Robust.Client.Android-*.zip')):
        signature = pathlib.Path(str(archive_path) + '.sig').read_bytes()
        try:
            public.verify(signature, archive_path.read_bytes())
            ok = True
        except Exception:
            ok = False
        check(ok, f'{archive_path.name}: Ed25519 signature verifies with {args.public_key.name}')
        with zipfile.ZipFile(archive_path) as archive:
            metadata = json.loads(archive.read('android-engine.json'))
            check(archive_path.name == f"Robust.Client.Android-{metadata['version']}.zip",
                  f"{archive_path.name}: metadata version {metadata['version']} (upstream {metadata['upstream'][:12]})")
            scan_archive(archive, archive_path.name, False)
            client = archive.read('Robust.Client.dll')
            has_shim = (b'OsWindowPosCommand' in client and b'TextInputGate' in client
                        and 'ROBUST_ANDROID_SINGLE_WINDOW'.encode('utf-16-le') in client)
            # A package carries the single-window shim exactly when patches/engine-versions has a shim patch for its version.
            if has_shim:
                shim_engines.add(metadata['version'])
            shim_expected = ((pathlib.Path(__file__).resolve().parent.parent / 'patches/engine-versions'
                              / f"{metadata['version']}-single-window-shim.patch").exists() and not args.rollback)
            check(has_shim == shim_expected or (args.rollback and not has_shim),
                  f"{archive_path.name}: single-window shim {'present' if has_shim else 'absent'}"
                  f" ({'expected' if has_shim == shim_expected else 'UNEXPECTED'})")
            # The embedded Sandbox.yml of the package must carry the UriOpener security fix (Uri cannot be subclassed
            # by content). The old line is the vulnerable one.
            shared = archive.read('Robust.Shared.dll')
            fixed_uri = b'Uri: { All: True, Inherit: Block }' in shared
            old_uri = b'Uri: { All: True }' in shared
            check(fixed_uri and not old_uri or args.allow_unfixed_uri,
                  f"{archive_path.name}: sandbox whitelist blocks content subclasses of Uri"
                  f" ({'fixed' if fixed_uri and not old_uri else 'NOT FIXED'})")

if args.modules:
    module_catalog = json.loads(args.module_catalog.read_text()) if args.module_catalog else {}
    for archive_path in sorted(args.modules.glob('Robust.Client.WebView*.zip')):
        data = archive_path.read_bytes()
        signature = pathlib.Path(str(archive_path) + '.sig').read_bytes()
        try:
            public.verify(signature, data)
            ok = True
        except Exception:
            ok = False
        check(ok, f'{archive_path.name}: Ed25519 signature verifies with {args.public_key.name}')
        with zipfile.ZipFile(archive_path) as archive:
            names = [n for n in archive.namelist() if not n.endswith('/')]
            check(names == ['Robust.Client.WebView.dll'], f'{archive_path.name}: exactly one file, Robust.Client.WebView.dll')
            scan_archive(archive, archive_path.name, False)
        found = False
        for module, info in module_catalog.get('modules', {}).items():
            for version, entry in info.get('versions', {}).items():
                for rid, platform in entry.get('platforms', {}).items():
                    # The hosted file may have another name than the local one (a build suffix): match by content.
                    if platform.get('sha256') == hashlib.sha256(data).hexdigest():
                        found = True
                        check(bytes.fromhex(platform['sig']) == signature,
                              f'{module} {version}/{rid}: catalogue sha256 and signature equal the local package')
                        check(platform['url'].startswith('https://'), f'{module} {version}/{rid}: HTTPS URL')
        if args.module_catalog:
            check(found, f'{archive_path.name}: listed in the module catalogue')

if args.catalog:
    catalog = json.loads(args.catalog.read_text())
    official = json.loads(args.official.read_text()) if args.official else {}
    concrete = sorted(v for v, e in catalog.items() if e.get('platforms'))
    if args.allow_version:
        check(concrete == sorted(args.allow_version), f'catalogue lists exactly the chosen versions {concrete}')
    for version in concrete:
        check(catalog[version].get('insecure') is False and not catalog[version].get('redirect'),
              f'{version}: concrete and not insecure in the catalogue')
        if official:
            check(version in official and not official[version].get('insecure'),
                  f'{version}: not insecure in the official manifest')
        for rid, entry in catalog[version]['platforms'].items():
            archive_path = args.engines / f'Robust.Client.Android-{version}.zip' if args.engines else None
            if archive_path and archive_path.exists():
                check(hashlib.sha256(archive_path.read_bytes()).hexdigest() == entry['sha256']
                      and bytes.fromhex(entry['sig']) == pathlib.Path(str(archive_path) + '.sig').read_bytes(),
                      f'{version}/{rid}: catalogue sha256 and signature equal the local package')
            check(entry['url'].startswith('https://github.com/jknpj/SS14-Android/releases/download/'),
                  f'{version}/{rid}: URL is a jknpj/SS14-Android release asset')
    aliases = [v for v in catalog if v not in concrete]
    bad = [v for v in aliases if catalog[v].get('redirect') not in concrete]
    check(not bad, f'{len(aliases)} redirect entries, all targeting a listed version')
    check('CibargStar' not in args.catalog.read_text(), 'catalogue has no CibargStar URL')

if args.official_modules:
    official_versions = json.loads(args.official_modules.read_text())['modules'][module_keys.MODULE]['versions']
    catalog_versions = json.loads(args.module_catalog.read_text())['modules'][module_keys.MODULE]['versions']
    for key in module_keys.keys_missing_from_official(catalog_versions, official_versions):
        check(False, f'{module_keys.MODULE} key {key} is not in the official modules.json: the launcher Merge would ignore it')
    check(not module_keys.keys_missing_from_official(catalog_versions, official_versions),
          f'every {module_keys.MODULE} catalogue key is listed in the official modules.json')
    # The engines that draw web pages are the ones with the single-window shim: a shim package, or a shim patch.
    shim_patches = pathlib.Path(__file__).resolve().parent.parent / 'patches/engine-versions'
    shim_engines |= {p.name[:-len('-single-window-shim.patch')] for p in shim_patches.glob('*-single-window-shim.patch')}
    if args.catalog:
        engine_catalog = json.loads(args.catalog.read_text())
        webview_engines = sorted((v for v in shim_engines
                                  if engine_catalog.get(v, {}).get('platforms') and not engine_catalog[v].get('redirect')),
                                 key=module_keys.parse_version)
        packages = {}
        if args.modules:
            for archive_path in args.modules.glob('Robust.Client.WebView*.zip'):
                packages[hashlib.sha256(archive_path.read_bytes()).hexdigest()] = archive_path
        merged = module_keys.merged_versions(official_versions, catalog_versions)
        for engine in webview_engines:
            resolved = module_keys.resolve(merged, engine)
            if resolved is None:
                check(False, f'engine {engine}: no {module_keys.MODULE} key at or below it')
                continue
            key, entry = resolved
            for rid in ('android-arm64', 'android-x64'):
                platform = entry.get('platforms', {}).get(rid)
                label = f'engine {engine}: {module_keys.MODULE} {key}/{rid}'
                if platform is None:
                    check(False, f'{label} has no package')
                elif platform['sha256'] not in packages:
                    check(False, f'{label} is not among the local module packages (pass --modules)')
                else:
                    with zipfile.ZipFile(packages[platform['sha256']]) as archive:
                        built = module_keys.assembly_refs(archive.read('Robust.Client.WebView.dll')).get('Robust.Client')
                    check(built is not None and module_keys.parse_version(built + '.0')[:4] == module_keys.parse_version(engine + '.0')[:4],
                          f'{label} was built for engine {built}' + ('' if built else ' (no Robust.Client reference)'))
print('\n' + ('ALL CHECKS PASSED' if not failures else f'{len(failures)} CHECK(S) FAILED'))
sys.exit(1 if failures else 0)
