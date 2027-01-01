"""make_package.py RetroArch.7z cores_folder package_folder info_file out_folder
Unpacks the official RetroArch Xbox app and adds the two WrestleFest Plus cores to it."""
import os, shutil, sys, tempfile, zipfile
import py7zr

ra, cores, pkg, info, out = sys.argv[1:]
OLD = '1e4cf179-f3c2-404f-b9f3-cb2070a5aad8'   # RetroArch's own app name
NEW = '5f0e7c1a-3b64-4d1e-9a57-77e5f3a90315'   # ours, so both can be installed (same length on purpose)


def swap(data, a, b, n):
    if data.count(a) != n:
        sys.exit(f'RetroArch has changed: expected {n} of {a!r}, found {data.count(a)}')
    return data.replace(a, b)


def edit(name, pairs):
    p = os.path.join(pkg, name)
    d = open(p, 'rb').read()
    for a, b, n in pairs:
        d = swap(d, a, b, n)
    open(p, 'wb').write(d)


tmp = tempfile.mkdtemp()
with py7zr.SevenZipFile(ra) as z:
    names = z.getnames()
    app = [n for n in names if n.endswith('_x64.appx') and '/' not in n]
    lib = [n for n in names if n.endswith('Dependencies/x64/Microsoft.VCLibs.x64.14.00.appx')]
    if len(app) != 1 or len(lib) != 1:
        sys.exit('RetroArch package looks different than expected')
    z.extract(path=tmp, targets=app + lib)
with zipfile.ZipFile(os.path.join(tmp, app[0])) as z:
    z.extractall(pkg)
shutil.copy(os.path.join(tmp, lib[0]), os.path.join(out, '2_Microsoft.VCLibs.x64.14.00.appx'))
shutil.rmtree(tmp)

# the old signature and file list; new ones are made when packing
shutil.rmtree(os.path.join(pkg, 'AppxMetadata'))
for n in ('AppxBlockMap.xml', 'AppxSignature.p7x', '[Content_Types].xml'):
    os.remove(os.path.join(pkg, n))

# an own name, next to a normal RetroArch
edit('AppxManifest.xml', [(a.encode(), b.encode(), n) for a, b, n in [
    (OLD, NEW, 2),
    ('Publisher="CN=libretro"', 'Publisher="CN=WrestleFestPlusXbox"', 1),
    ('<DisplayName>RetroArch</DisplayName>', '<DisplayName>RetroArch WrestleFest Plus</DisplayName>', 1),
    ('VisualElements DisplayName="RetroArch"', 'VisualElements DisplayName="RetroArch WrestleFest Plus"', 1),
    ('<PublisherDisplayName>libretro<', '<PublisherDisplayName>Unofficial build (RetroArch by libretro)<', 1),
    ('Protocol Name="retroarch"', 'Protocol Name="retroarch-wfplus"', 1),
    ('<uap:DisplayName>retroarch<', '<uap:DisplayName>retroarch-wfplus<', 1)]])
edit('resources.pri', [(OLD.encode('utf-16le'), NEW.encode('utf-16le'), 2)])
# look for core info files inside the app (:) instead of in the user's folder (~)
exe = [n for n in os.listdir(pkg) if n.endswith('.exe')]
if len(exe) != 1:
    sys.exit('expected one program file')
edit(exe[0], [(b'~\\info\\\0', b':\\info\\\0', 1)])

os.makedirs(os.path.join(pkg, 'cores'))
os.makedirs(os.path.join(pkg, 'info'))
text = open(info).read()
for name, shown, short in (('wrestlefestplus', 'WrestleFest Plus (STABLE)', 'WrestleFest Plus'),
                           ('wrestlefestplus_online', 'WrestleFest Plus (ONLINE BETA)', 'WrestleFest Plus Online Beta')):
    shutil.copy(os.path.join(cores, name + '_libretro.dll'), os.path.join(pkg, 'cores'))
    lines = []
    for line in text.splitlines():
        if line.startswith('display_name ='):
            line = f'display_name = "{shown}"'
        elif line.startswith('corename ='):
            line = f'corename = "{short}"'
        lines.append(line)
    open(os.path.join(pkg, 'info', name + '_libretro.info'), 'w').write('\n'.join(lines) + '\n')
