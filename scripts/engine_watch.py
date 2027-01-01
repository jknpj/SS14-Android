#!/usr/bin/env python3
"""Compare our live catalogues with upstream's: revoked engines, missed redirects, hub demand, module match.

Read-only. Everything fetched is untrusted: it is parsed as JSON, checked against a strict shape and never
executed. Nothing is signed or published here. Exit code: 0 clean, 1 findings, 2 a source could not be read.
"""
import argparse
import concurrent.futures
import datetime
import hashlib
import io
import json
import pathlib
import re
import struct
import sys
import urllib.error
import urllib.parse
import urllib.request
import zipfile

sys.path.insert(0, str(pathlib.Path(__file__).resolve().parent))
import module_keys  # noqa: E402

ROOT = pathlib.Path(__file__).resolve().parent.parent
# The launcher's own addresses (SS14.Launcher ConfigConstants: RobustBuildsBaseUrl, DefaultHubUrls), primary first.
OFFICIAL_BASES = ['https://robust-builds.cdn.spacestation14.com/', 'https://robust-builds.fallback.cdn.spacestation14.com/']
HUB_BASES = ['https://hub.spacestation14.com/', 'https://hub.fallback.spacestation14.com/']
UPDATES = 'https://raw.githubusercontent.com/jknpj/SS14-Android/updates/'
RELEASE_PREFIX = 'https://github.com/jknpj/SS14-Android/releases/download/'
VERSION_RE = re.compile(r'[0-9]+(?:\.[0-9]+){2,3}(?:-[A-Za-z0-9._-]+)?')
MAX_JSON = 32 * 1024 * 1024
MAX_INFO = 512 * 1024
MAX_MODULE = 64 * 1024 * 1024
SHIM_SUFFIX = '-single-window-shim.patch'


def die(message):
    """A source could not be read or is unusable: exit 2, which is not the same as 'findings' (1)."""
    print('engine-watch: ' + message, file=sys.stderr)
    sys.exit(2)


def version_key(version):
    """Sort key that never raises: '264.0.14-fix-physics' sorts by its numeric part."""
    numbers = re.match(r'[0-9]+(?:\.[0-9]+)*', version)
    return tuple(int(p) for p in numbers.group(0).split('.')) if numbers else ()


def line_of(version):
    return tuple(version.split('.')[:2])


def is_version(text):
    return isinstance(text, str) and VERSION_RE.fullmatch(text) is not None


# ---------------------------------------------------------------------------------------------------------
# Comparison logic (pure: dicts in, findings out)
# ---------------------------------------------------------------------------------------------------------

def served_builds(catalog):
    """Versions the catalogue serves as concrete packages."""
    return sorted((v for v, e in catalog.items() if e.get('platforms') and not e.get('redirect')), key=version_key)


def official_target(official, version):
    """Follow the official redirects. Returns (final version, entry), or None for unknown versions and loops."""
    seen = set()
    while version in official and official[version].get('redirect'):
        if version in seen:
            return None
        seen.add(version)
        version = official[version]['redirect']
    return (version, official[version]) if version in official else None


def usable_official_target(official, version):
    """The non-insecure, non-redirecting build upstream points a version at (it may be the version itself)."""
    target = official_target(official, version)
    if target and not target[1].get('insecure') and not target[1].get('redirect'):
        return target[0]
    return None


def catalogue_resolve(catalog, version):
    """The version our catalogue installs for a requested one (redirects, then a package), or None."""
    seen = set()
    while version in catalog and catalog[version].get('redirect'):
        if version in seen:
            return None
        seen.add(version)
        version = catalog[version]['redirect']
    entry = catalog.get(version)
    return version if entry and entry.get('platforms') and not entry.get('redirect') else None


def check_revoked(catalog, official):
    """(a) Versions we serve, or redirect to, that upstream marks insecure (or does not list at all)."""
    findings = []
    builds = set(served_builds(catalog))
    for version in sorted(builds, key=version_key):
        entry = official.get(version)
        if entry is None:
            findings.append(dict(check='a', version=version, problem='served build is not in the official manifest',
                                 replacement=None))
        elif entry.get('insecure'):
            findings.append(dict(check='a', version=version, problem='served build is marked insecure',
                                 replacement=usable_official_target(official, version)))
    for alias in sorted(catalog, key=version_key):
        if catalog[alias].get('redirect') and catalogue_resolve(catalog, alias) is None:
            findings.append(dict(check='a', version=alias, problem=f"redirect to {catalog[alias]['redirect']} leads to no package",
                                 replacement=None))
    return findings


def check_redirects(catalog, official):
    """(b) Official redirects inside the lines we serve that the catalogue does not mirror exactly.

    The catalogue mirrors the final target of an official chain; no mirror is expected when that target is
    insecure or unknown (the generator never invents a replacement).
    """
    lines = {line_of(v) for v in served_builds(catalog)}
    builds = set(served_builds(catalog))
    candidates = {v for v in official if line_of(v) in lines} | {v for v, e in catalog.items() if e.get('redirect')}
    by_target = {}
    for alias in sorted(candidates - builds, key=version_key):
        expected = usable_official_target(official, alias) if official.get(alias, {}).get('redirect') else None
        actual = catalog.get(alias, {}).get('redirect')
        if expected == actual:
            continue
        key = expected or actual
        group = by_target.setdefault(key, dict(check='b', target=expected, aliases=[], problems=set()))
        group['aliases'].append(alias)
        if expected and actual:
            group['problems'].add(f'catalogue redirects to {actual}')
        elif expected:
            group['problems'].add('missing in the catalogue' if expected in builds else f'not mirrored: {expected} is not built')
        else:
            group['problems'].add('the catalogue redirects but upstream has no usable redirect')
    findings = []
    for key in sorted(by_target, key=version_key):
        group = by_target[key]
        group['problems'] = sorted(group['problems'])
        group['replacement'] = group['target'] if group['target'] and group['target'] not in builds else None
        findings.append(group)
    return findings


def check_demand(catalog, official, requested):
    """(c) Engine versions hub servers request that the catalogue cannot resolve to a non-insecure build.

    requested: {version: {'servers': n, 'players': n}}. Returns (findings, info): only a version on a
    major.minor line we serve (a non-redirect build) is a finding; the rest is info only (not ported).
    """
    findings, info = [], []
    served = set(served_builds(catalog))
    lines = {line_of(v) for v in served}
    for version, demand in requested.items():
        final = catalogue_resolve(catalog, version)
        if final is not None and not official.get(final, {}).get('insecure') and not catalog[final].get('insecure'):
            continue
        replacement = usable_official_target(official, version)
        problem = ('no package or redirect in the catalogue' if final is None
                   else f'resolves to {final}, which upstream marks insecure')
        if replacement is None and version not in official:
            problem += ' (version unknown to upstream)'
        elif replacement is None:
            problem += ' (upstream has no usable replacement)'
        if replacement in served:
            replacement = None  # already built: the missing piece is a redirect, not a build
        (findings if line_of(version) in lines else info).append(
            dict(check='c', version=version, servers=demand['servers'], players=demand['players'],
                 problem=problem, replacement=replacement))
    for group in (findings, info):
        group.sort(key=lambda f: (-f['players'], -f['servers'], version_key(f['version'])))
    return findings, info


def check_modules(catalog, official_modules, module_catalog, shim_engines, built_for):
    """(d) Module keys the launcher merge would ignore, and shim engines without a module built for them."""
    official_versions = official_modules['modules'][module_keys.MODULE]['versions']
    catalog_versions = module_catalog['modules'][module_keys.MODULE]['versions']
    findings = []
    for key in module_keys.keys_missing_from_official(catalog_versions, official_versions):
        findings.append(dict(check='d', problem=f'{module_keys.MODULE} key {key} is not in the official modules.json:'
                                                ' the launcher merge would ignore it'))
    if built_for is None:
        return findings
    served = set(served_builds(catalog))
    engines, older = module_keys.split_shim_engines([v for v in shim_engines if v in served])
    for engine in older:
        print('INFO ' + module_keys.no_module_note(engine, engines[0]), file=sys.stderr)
    for ok, message in module_keys.engine_module_results(official_versions, catalog_versions, engines, built_for):
        if not ok:
            findings.append(dict(check='d', problem=message))
    return findings


def suggested_builds(findings, max_builds):
    """Versions to build, most urgent first: revoked lines, missed redirects in served lines, then hub demand."""
    order = []
    for kind in ('a', 'b', 'c'):
        for finding in findings:
            target = finding.get('replacement')
            if finding['check'] == kind and is_version(target) and target not in order:
                order.append(target)
    return order[:max_builds], order[max_builds:]


# ---------------------------------------------------------------------------------------------------------
# Input (all of it untrusted)
# ---------------------------------------------------------------------------------------------------------

class HttpsOnly(urllib.request.HTTPRedirectHandler):
    def redirect_request(self, req, fp, code, msg, headers, newurl):
        if urllib.parse.urlsplit(newurl).scheme != 'https':
            raise urllib.error.URLError('redirect left HTTPS')
        return super().redirect_request(req, fp, code, msg, headers, newurl)


OPENER = urllib.request.build_opener(HttpsOnly)


def fetch(url, limit=MAX_JSON, timeout=30):
    if urllib.parse.urlsplit(url).scheme != 'https':
        raise ValueError('only HTTPS sources are read: ' + url)
    request = urllib.request.Request(url, headers={'User-Agent': 'ss14-android-engine-watch/1'})
    with OPENER.open(request, timeout=timeout) as response:
        data = response.read(limit + 1)
    if len(data) > limit:
        raise ValueError(f'{url} is larger than {limit} bytes')
    return data


def load_json(source, fallbacks=()):
    """A local file or an HTTPS URL (then its fallbacks) parsed as JSON; nothing else is done with the text."""
    errors = []
    for candidate in (source, *fallbacks):
        try:
            data = pathlib.Path(candidate).read_bytes() if not candidate.startswith('https://') else fetch(candidate)
            return json.loads(data.decode('utf-8'))
        except (OSError, ValueError, urllib.error.URLError) as error:
            errors.append(f'{candidate}: {error}')
    die('Cannot read ' + '; '.join(errors))


def sanitize_catalog(raw, what):
    """Entries whose key is not a version are ignored; a malformed entry or redirect target is an error."""
    if not isinstance(raw, dict) or not all(isinstance(v, dict) for v in raw.values()):
        die(f'{what} is not a version -> entry object')
    clean = {}
    for version, entry in raw.items():
        if not is_version(version):
            continue
        if not isinstance(entry.get('platforms', {}), dict) or not (
                entry.get('redirect') is None or is_version(entry['redirect'])):
            die(f'{what}: malformed entry {version[:40]!r}')
        clean[version] = entry
    return clean


def hub_servers(raw):
    """[(address, players)] from the hub list; entries of the wrong shape are dropped."""
    servers = []
    for item in raw if isinstance(raw, list) else []:
        if not isinstance(item, dict) or not isinstance(item.get('address'), str):
            continue
        players = (item.get('statusData') or {}).get('players') if isinstance(item.get('statusData'), dict) else 0
        servers.append((item['address'], players if isinstance(players, int) and not isinstance(players, bool) and players > 0 else 0))
    return servers


def engine_version_of(info):
    build = info.get('build') if isinstance(info, dict) else None
    version = build.get('engine_version') if isinstance(build, dict) else None
    return version if is_version(version) else None


def query_engine_versions(servers, hub_base, limit, workers, timeout):
    """Ask the hub's own /api/servers/info proxy (the launcher does too) for the engine version of the busiest servers.

    Capped: at most `limit` servers (most players first), `workers` at a time, `timeout` seconds and 512 KiB each.
    Returns ({address: version}, queried, failed).
    """
    chosen = sorted(servers, key=lambda s: -s[1])[:limit]

    def one(address):
        url = f'{hub_base}api/servers/info?url=' + urllib.parse.quote(address, safe='')
        try:
            return address, engine_version_of(json.loads(fetch(url, MAX_INFO, timeout).decode('utf-8')))
        except (OSError, ValueError, urllib.error.URLError):
            return address, None

    with concurrent.futures.ThreadPoolExecutor(max_workers=workers) as pool:
        versions = dict(pool.map(one, [address for address, _ in chosen]))
    return {a: v for a, v in versions.items() if v}, len(chosen), sum(1 for v in versions.values() if not v)


def tally(servers, versions):
    requested = {}
    players = dict(servers)
    for address, version in versions.items():
        slot = requested.setdefault(version, dict(servers=0, players=0))
        slot['servers'] += 1
        slot['players'] += players.get(address, 0)
    return requested


def module_inspector(downloads):
    """built_for(platform) for check_modules: downloads each distinct package once, checks its SHA-256 and reads
    the assembly metadata (bytes only, nothing is loaded or run). Reports (False, None) when a package cannot be read."""
    cache = {}

    def built_for(platform):
        url, expected = platform.get('url', ''), str(platform.get('sha256', '')).lower()
        if expected not in cache:
            built = None
            try:
                if not url.startswith(RELEASE_PREFIX):
                    raise ValueError('not a release asset of this repository')
                data = downloads(url)
                if hashlib.sha256(data).hexdigest() != expected:
                    raise ValueError('SHA-256 differs from the catalogue')
                with zipfile.ZipFile(io.BytesIO(data)) as archive:
                    info = archive.getinfo('Robust.Client.WebView.dll')
                    if info.file_size > MAX_MODULE:
                        raise ValueError('assembly too large')
                    built = module_keys.assembly_refs(archive.read(info)).get('Robust.Client')
                cache[expected] = (True, built)
            except (OSError, ValueError, KeyError, zipfile.BadZipFile, urllib.error.URLError, struct.error) as error:
                print(f'warning: cannot inspect module package {url}: {error}', file=sys.stderr)
                cache[expected] = (False, None)
        return cache[expected]

    return built_for


# ---------------------------------------------------------------------------------------------------------
# Report
# ---------------------------------------------------------------------------------------------------------

def render(report):
    out = [f"Engine watch {report['date']}", '']
    stats = report['stats']
    out.append(f"Catalogue: {stats['builds']} builds, {stats['redirects']} redirects. Hub: {stats['servers']} servers, "
               f"{stats['queried']} queried, {stats['failed']} unreachable.")
    out.append('')
    findings = report['findings']
    rows = [('a', 'Revoked: our catalogue serves a version upstream marked insecure'),
            ('b', 'Redirect not mirrored from upstream'),
            ('c', 'Hub servers request a version we cannot resolve'),
            ('d', 'WebView module')]
    for kind, title in rows:
        group = [f for f in findings if f['check'] == kind]
        if not group:
            continue
        out.append(f'### ({kind}) {title}')
        out.append('')
        if kind == 'a':
            out += ['| Version | Problem | Build instead |', '| --- | --- | --- |']
            out += [f"| {f['version']} | {f['problem']} | {f['replacement'] or '-'} |" for f in group]
        elif kind == 'b':
            out += ['| Official target | Aliases | Problem |', '| --- | --- | --- |']
            for f in group:
                shown = ', '.join(f['aliases'][:6]) + (f" ... (+{len(f['aliases']) - 6})" if len(f['aliases']) > 6 else '')
                out.append(f"| {f['target'] or '-'} | {len(f['aliases'])}: {shown} | {'; '.join(f['problems'])} |")
        elif kind == 'c':
            out += ['| Requested | Servers | Players | Problem | Build instead |', '| --- | --- | --- | --- | --- |']
            out += [f"| {f['version']} | {f['servers']} | {f['players']} | {f['problem']} | {f['replacement'] or '-'} |"
                    for f in group]
        else:
            out += [f"- {f['problem']}" for f in group]
        out.append('')
    minor = report['minor_demand']
    if minor:
        shown = ', '.join(f"{f['version']} ({f['servers']} srv, {f['players']} pl)" for f in minor[:20])
        out.append(f'Info only (not ported, lines we never served; never counted): {shown}'
                   + (f' ... (+{len(minor) - 20})' if len(minor) > 20 else ''))
        out.append('')
    builds, overflow = report['suggested_builds'], report['suggested_overflow']
    if builds:
        out.append('Suggested build list (`engine-versions.yml` `versions=`): `' + ','.join(builds) + '`')
        if overflow:
            out.append(f"More targets beyond the {len(builds)}-version cap: {', '.join(overflow)}")
    elif findings:
        out.append('No new version can be built for these findings.')
    else:
        out.append('Clean: nothing to do.')
    return '\n'.join(out) + '\n'


def analyze(catalog, official, module_catalog, official_modules, requested, shim_engines, built_for, args, stats, date):
    findings = check_revoked(catalog, official) + check_redirects(catalog, official)
    demand, minor = check_demand(catalog, official, requested)
    for f in minor:
        f['replacement'] = None
    findings += demand + check_modules(catalog, official_modules, module_catalog, shim_engines, built_for)
    builds, overflow = suggested_builds(findings, args.max_builds)
    return dict(date=date, stats=stats, findings=findings, minor_demand=minor, suggested_builds=builds,
                suggested_overflow=overflow)


def main(argv=None):
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--official', default=OFFICIAL_BASES[0] + 'manifest.json', help='URL (HTTPS) or file')
    parser.add_argument('--official-modules', default=OFFICIAL_BASES[0] + 'modules.json')
    parser.add_argument('--catalog', default=UPDATES + 'engines.json')
    parser.add_argument('--module-catalog', default=UPDATES + 'modules.json')
    parser.add_argument('--hub', default=HUB_BASES[0], help='Hub base URL (ends with /)')
    parser.add_argument('--hub-list', help='Read the server list from a file instead of the hub (testing)')
    parser.add_argument('--patches', type=pathlib.Path, default=ROOT / 'patches/engine-versions')
    parser.add_argument('--max-servers', type=int, default=250, help='Most /info queries per run (busiest first)')
    parser.add_argument('--workers', type=int, default=8)
    parser.add_argument('--timeout', type=float, default=10)
    parser.add_argument('--max-builds', type=int, default=12)
    parser.add_argument('--no-modules', action='store_true', help='Skip downloading module packages')
    parser.add_argument('--json-out', type=pathlib.Path)
    parser.add_argument('--md-out', type=pathlib.Path)
    parser.add_argument('--print-served', action='store_true', help='Print the catalogue builds as a comma list and exit')
    args = parser.parse_args(argv)
    if not (1 <= args.max_servers <= 500 and 1 <= args.workers <= 16):
        parser.error('--max-servers must be 1-500 and --workers 1-16')
    if not args.hub.endswith('/') or not args.hub.startswith('https://'):
        parser.error('--hub must be an https URL ending with /')

    catalog = sanitize_catalog(load_json(args.catalog), 'engines.json')
    if args.print_served:
        builds = served_builds(catalog)
        if not builds or not all(is_version(v) for v in builds):
            die('The catalogue lists no usable builds.')
        print(','.join(builds))
        return 0
    official = sanitize_catalog(load_json(args.official, [OFFICIAL_BASES[1] + 'manifest.json']), 'official manifest')
    official_modules = load_json(args.official_modules, [OFFICIAL_BASES[1] + 'modules.json'])
    module_catalog = load_json(args.module_catalog)
    raw_hub = load_json(args.hub_list) if args.hub_list else load_json(args.hub + 'api/servers', [HUB_BASES[1] + 'api/servers'])
    servers = hub_servers(raw_hub)
    if not servers:
        die('The hub list is empty or malformed.')
    versions, queried, failed = query_engine_versions(servers, args.hub, args.max_servers, args.workers, args.timeout)
    if queried and failed > queried * 0.6:
        die(f'Only {queried - failed} of {queried} hub /info queries worked: result would be misleading.')
    shim = {p.name[:-len(SHIM_SUFFIX)] for p in args.patches.glob('*' + SHIM_SUFFIX)}
    built_for = None if args.no_modules else module_inspector(lambda url: fetch(url, MAX_MODULE, 120))
    date = datetime.datetime.now(datetime.timezone.utc).strftime('%Y-%m-%d %H:%M UTC')
    stats = dict(builds=len(served_builds(catalog)), redirects=sum(1 for e in catalog.values() if e.get('redirect')),
                 servers=len(servers), queried=queried, failed=failed)
    try:
        report = analyze(catalog, official, module_catalog, official_modules, tally(servers, versions), shim, built_for,
                         args, stats, date)
    except (KeyError, TypeError, AttributeError) as error:
        die(f'a source has an unexpected shape ({type(error).__name__}: {error})')
    text = render(report)
    print(text)
    if args.json_out:
        args.json_out.write_text(json.dumps(report, indent=2) + '\n', encoding='utf-8')
    if args.md_out:
        args.md_out.write_text(text, encoding='utf-8')
    return 1 if report['findings'] else 0


if __name__ == '__main__':
    sys.exit(main())
