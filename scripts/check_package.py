"""check_package.py file.appx : checks every file in the finished app against its built-in list of checksums."""
import base64, hashlib, struct, sys, zipfile
import xml.etree.ElementTree as ET

raw = open(sys.argv[1], 'rb').read()
z = zipfile.ZipFile(sys.argv[1])
ns = '{http://schemas.microsoft.com/appx/2010/blockmap}'
seen = set()
for f in ET.fromstring(z.read('AppxBlockMap.xml')):
    i = z.getinfo(f.get('Name').replace('\\', '/'))
    seen.add(i.filename)
    d = z.read(i)
    a, b = struct.unpack('<HH', raw[i.header_offset + 26:i.header_offset + 30])
    blocks = [x.get('Hash') for x in f.findall(ns + 'Block')]
    real = [base64.b64encode(hashlib.sha256(d[k:k + 65536]).digest()).decode() for k in range(0, len(d), 65536)]
    if len(d) != int(f.get('Size')) or 30 + a + b != int(f.get('LfhSize')) or blocks != real:
        sys.exit('damaged: ' + i.filename)
extra = set(z.namelist()) - seen - {'[Content_Types].xml', 'AppxBlockMap.xml', 'AppxSignature.p7x'}
need = {f'{d}/wrestlefestplus{o}_libretro.{e}' for o in ('', '_online') for d, e in (('cores', 'dll'), ('info', 'info'))}
if extra or not need <= seen:
    sys.exit(f'unlisted files {extra}, missing {need - seen}')
for n in sorted(need):
    if n.endswith('.dll'):
        d = z.read(n)
        pe = struct.unpack('<I', d[60:64])[0]
        if not struct.unpack('<H', d[pe + 24 + 70:pe + 24 + 72])[0] & 0x1000:
            sys.exit(n + ' is not marked as an app library')
        print(hashlib.sha256(d).hexdigest(), n)
ET.fromstring(z.read('AppxManifest.xml'))
print(f'package is fine: {len(seen)} files')
