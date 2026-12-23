"""Look inside an Android APK's assembly stores (shared by check-bootstrap-apk.py and verify-release.py).

The launcher DLL is LZ4-compressed ('XALZ') inside lib/*/libassemblies.*.blob.so, so a plain byte search of the
APK sees nothing. This expands every compressed image and searches the ones that are the launcher assembly.
"""
import struct
import zipfile

# Strings that exist only in code compiled under '#if DEVELOPMENT' of the launcher (the Development tab, the engine
# override signature "DEADBEEF", and the [DEV] pointers). A FullRelease build compiles them out.
DEV_ONLY_STRINGS = ['DEADBEEF', '[DEV]']
# The Module table row of an assembly holds its own file name; other assemblies only reference "SS14.Launcher".
LAUNCHER_MARKER = b'SS14.Launcher.dll\x00'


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


def dev_only_strings_in(image):
    hits = []
    for text in DEV_ONLY_STRINGS:
        for encoded in (text.encode('ascii'), text.encode('utf-16-le')):
            if encoded in image:
                hits.append(text)
                break
    return hits


def scan_launcher(archive: zipfile.ZipFile):
    """Return (launcher_images_found, {entry: [dev-only strings]}) for an opened APK."""
    found = 0
    hits = {}
    for info in archive.infolist():
        if not info.filename.endswith('.blob.so'):
            continue
        for image in expand(archive.read(info.filename)):
            if LAUNCHER_MARKER not in image:
                continue
            found += 1
            for hit in dev_only_strings_in(image):
                hits.setdefault(info.filename, set()).add(hit)
    return found, hits
