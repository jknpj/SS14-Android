"""Package the spike Robust.Client.WebView.dll as a deterministic module zip and sign it with the engine key.

usage: package-module.py <dll> <out-dir> --key-env NAME
The key is read from the named environment variable (PEM, memory only) and popped at once. It is never printed.
"""
import hashlib, os, pathlib, subprocess, sys

dll = pathlib.Path(sys.argv[1]); out = pathlib.Path(sys.argv[2]); out.mkdir(parents=True, exist_ok=True)
key_env = sys.argv[sys.argv.index('--key-env') + 1]
KEY = os.environ.pop(key_env).encode('ascii')
pinned = pathlib.Path(__file__).resolve().parent.parent / 'updates' / 'android-engine-public.pub'
import zipfile
zp = out / 'Robust.Client.WebView_android-arm64.zip'
with zipfile.ZipFile(zp, 'w', zipfile.ZIP_DEFLATED, compresslevel=6) as z:
    info = zipfile.ZipInfo('Robust.Client.WebView.dll', (2026, 1, 1, 0, 0, 0))
    info.compress_type = zipfile.ZIP_DEFLATED
    info.external_attr = 0o644 << 16
    z.writestr(info, dll.read_bytes())
data = zp.read_bytes()
sha = hashlib.sha256(data).hexdigest()
from cryptography.hazmat.primitives import serialization
sig = serialization.load_pem_private_key(KEY, password=None).sign(data)
(out / (zp.name + '.sig')).write_bytes(sig)
subprocess.run(['openssl', 'pkeyutl', '-verify', '-rawin', '-pubin', '-inkey', str(pinned), '-in', str(zp),
                '-sigfile', str(out / (zp.name + '.sig'))], check=True)
import json
(out / 'module.json').write_text(json.dumps({'file': zp.name, 'sha256': sha, 'sig': sig.hex()}) + '\n')
print('zip', zp.name, len(data), 'sha256', sha, '| signed and verified with the pinned public key')
