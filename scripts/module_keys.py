"""Module catalogue checks shared by verify-release.py: key filter, resolution and assembly references.

Mirrors the launcher: ModuleManifestMerge.Merge (only keys the official modules.json lists are taken, and only
android-* platforms the official entry lacks) and IEngineManager.ResolveEngineModuleVersion (highest key at or
below the engine version, then redirects).
"""
import struct

MODULE = 'Robust.Client.WebView'


def parse_version(text):
    return tuple(int(part) for part in text.split('.'))


def keys_missing_from_official(catalog_versions, official_versions):
    """Catalogue keys that Merge would ignore."""
    return sorted(key for key in catalog_versions if key not in official_versions)


def merged_versions(official_versions, catalog_versions):
    merged = dict(official_versions)
    for key, catalog_entry in catalog_versions.items():
        if key not in official_versions:
            continue
        official_entry = official_versions[key]
        platforms = dict(official_entry.get('platforms', {}))
        for rid, platform in catalog_entry.get('platforms', {}).items():
            if rid.startswith('android-') and rid not in platforms:
                platforms[rid] = platform
        merged[key] = dict(official_entry, platforms=platforms)
    return merged


def resolve(merged, engine_version):
    """Returns (key, entry) the launcher installs for an engine, or None when no key is at or below it."""
    engine = parse_version(engine_version)
    candidates = [key for key in merged if parse_version(key) <= engine]
    if not candidates:
        return None
    key = max(candidates, key=parse_version)
    seen = {key}
    while merged[key].get('redirect'):
        key = merged[key]['redirect']
        if key in seen or key not in merged:
            return None
        seen.add(key)
    return key, merged[key]


def built_for_engine(built, engine):
    """True when a module's Robust.Client reference ('a.b.c.d') is the exact engine version."""
    return built is not None and parse_version(built + '.0')[:4] == parse_version(engine + '.0')[:4]


def split_shim_engines(engines):
    """(required, older): the single module slot serves the newest shim build, so only it needs a module."""
    ordered = sorted(engines, key=parse_version)
    return ordered[-1:], ordered[:-1]


def no_module_note(engine, newest):
    return f'engine {engine}: no {MODULE} module: the slot serves {newest}'


def engine_module_results(official_versions, catalog_versions, engines, built_for, rids=('android-arm64', 'android-x64')):
    """(ok, message) for each engine: it must resolve to a module package built for that exact version.

    built_for(platform) returns (available, built): whether the package could be inspected, and the
    Robust.Client version it references (None when it has no such reference).
    """
    results = []
    merged = merged_versions(official_versions, catalog_versions)
    for engine in engines:
        resolved = resolve(merged, engine)
        if resolved is None:
            results.append((False, f'engine {engine}: no {MODULE} key at or below it'))
            continue
        key, entry = resolved
        for rid in rids:
            platform = entry.get('platforms', {}).get(rid)
            label = f'engine {engine}: {MODULE} {key}/{rid}'
            if platform is None:
                results.append((False, f'{label} has no package'))
                continue
            available, built = built_for(platform)
            if not available:
                results.append((False, f'{label} is not among the local module packages (pass --modules)'))
            else:
                results.append((built_for_engine(built, engine),
                                f'{label} was built for engine {built}' + ('' if built else ' (no Robust.Client reference)')))
    return results


def assembly_refs(dll):
    """Name -> 'a.b.c.d' of every AssemblyRef of a managed assembly (ECMA-335 metadata, no runtime needed)."""
    sections = []
    pe = struct.unpack_from('<I', dll, 0x3C)[0]
    count = struct.unpack_from('<H', dll, pe + 6)[0]
    optional_size = struct.unpack_from('<H', dll, pe + 20)[0]
    optional = pe + 24
    magic = struct.unpack_from('<H', dll, optional)[0]
    directories = optional + (112 if magic == 0x20B else 96)
    cli_rva = struct.unpack_from('<I', dll, directories + 14 * 8)[0]
    for index in range(count):
        base = pe + 24 + optional_size + index * 40
        virtual_size, rva, raw_size, raw = struct.unpack_from('<IIII', dll, base + 8)
        sections.append((rva, max(virtual_size, raw_size), raw))

    def offset(rva):
        for start, size, raw in sections:
            if start <= rva < start + size:
                return rva - start + raw
        raise ValueError('RVA outside every section')

    cli = offset(cli_rva)
    metadata = offset(struct.unpack_from('<I', dll, cli + 8)[0])
    if struct.unpack_from('<I', dll, metadata)[0] != 0x424A5342:
        raise ValueError('not a managed assembly')
    version_length = struct.unpack_from('<I', dll, metadata + 12)[0]
    position = metadata + 16 + version_length + 2
    stream_count = struct.unpack_from('<H', dll, position)[0]
    position += 2
    streams = {}
    for _ in range(stream_count):
        stream_offset, stream_size = struct.unpack_from('<II', dll, position)
        end = dll.index(b'\0', position + 8)
        streams[dll[position + 8:end].decode('ascii')] = (metadata + stream_offset, stream_size)
        position = (end + 1 + 3) & ~3
    strings = streams['#Strings'][0]
    table_stream = streams['#~'][0]
    heap_sizes = dll[table_stream + 6]
    valid = struct.unpack_from('<Q', dll, table_stream + 8)[0]
    rows = {}
    position = table_stream + 24
    for table in range(64):
        if valid >> table & 1:
            rows[table] = struct.unpack_from('<I', dll, position)[0]
            position += 4

    def wide(tables, bits):
        return 4 if max([rows.get(t, 0) for t in tables] + [0]) >= 1 << (16 - bits) else 2

    string = 4 if heap_sizes & 1 else 2
    guid = 4 if heap_sizes & 2 else 2
    blob = 4 if heap_sizes & 4 else 2
    coded = {
        'TypeDefOrRef': wide([2, 1, 27], 2), 'HasConstant': wide([4, 8, 23], 2),
        'HasCustomAttribute': wide([6, 4, 1, 2, 8, 9, 10, 0, 14, 23, 20, 17, 26, 27, 32, 35, 38, 39, 40, 42, 44, 43], 5),
        'CustomAttributeType': wide([6, 10], 3), 'HasFieldMarshal': wide([4, 8], 1),
        'HasDeclSecurity': wide([2, 6, 32], 2), 'MemberRefParent': wide([2, 1, 26, 6, 27], 3),
        'HasSemantics': wide([20, 23], 1), 'MethodDefOrRef': wide([6, 10], 1),
        'MemberForwarded': wide([4, 6], 1), 'ResolutionScope': wide([0, 26, 35, 1], 2),
    }

    def index(table):
        return 4 if rows.get(table, 0) >= 1 << 16 else 2

    schema = {
        0: [2, string, guid, guid, guid], 1: [coded['ResolutionScope'], string, string],
        2: [4, string, string, coded['TypeDefOrRef'], index(4), index(6)], 3: [index(4)], 4: [2, string, blob],
        5: [index(6)], 6: [4, 2, 2, string, blob, index(8)], 7: [index(8)], 8: [2, 2, string],
        9: [index(2), coded['TypeDefOrRef']], 10: [coded['MemberRefParent'], string, blob],
        11: [2, coded['HasConstant'], blob], 12: [coded['HasCustomAttribute'], coded['CustomAttributeType'], blob],
        13: [coded['HasFieldMarshal'], blob], 14: [2, coded['HasDeclSecurity'], blob], 15: [2, 4, index(2)],
        16: [4, index(4)], 17: [blob], 18: [index(2), index(20)], 19: [index(20)],
        20: [2, string, coded['TypeDefOrRef']], 21: [index(2), index(23)], 22: [index(23)], 23: [2, string, blob],
        24: [2, index(6), coded['HasSemantics']], 25: [index(2), coded['MethodDefOrRef'], coded['MethodDefOrRef']],
        26: [string], 27: [blob], 28: [2, coded['MemberForwarded'], string, index(26)], 29: [4, index(4)],
        30: [4, 4], 31: [4], 32: [4, 2, 2, 2, 2, 4, blob, string, string], 33: [4], 34: [4, 4, 4],
    }
    for table in range(35):
        if rows.get(table, 0):
            if table not in schema:
                raise ValueError(f'unsupported metadata table {table}')
            position += rows[table] * sum(schema[table])
    refs = {}
    for _ in range(rows.get(35, 0)):
        major, minor, build, revision = struct.unpack_from('<4H', dll, position)
        position += 12  # versions (8), flags (4)
        position += blob  # public key or token
        name_index = int.from_bytes(dll[position:position + string], 'little')
        position += string * 2 + blob  # name, culture, hash value
        start = strings + name_index
        refs[dll[start:dll.index(b'\0', start)].decode('utf-8')] = f'{major}.{minor}.{build}.{revision}'
    return refs
