#!/usr/bin/env python3
"""Build the PS4 ROM (wwfwfestp.zip) from your own files. Nothing is downloaded.

  python3 make_rom.py wwfwfest.zip WrestleFest_Plus_Patch_v3.0 wwfwfestp.zip [roms.h]

1. checks your WWF WrestleFest (World) set and the patch files against the
   checksums in the patch's own install.ps1
2. applies 31j10.bps, as INSTALL.bat does
3. packs the 4bpp tiles: duplicates removed, 32-bit index added, nibbles swapped
4. writes one zip; with a 4th argument also the ROM table for the driver
"""
import array, hashlib, os, re, sys, zipfile, zlib

crc = lambda d: '%08x' % zlib.crc32(d)
SWAP = bytes(((i & 15) << 4) | (i >> 4) for i in range(256))


def version(folder):
    """v3.1.5 from the first line of the patch's readme; the newest patch in the folder is used"""
    try:
        head = open(os.path.join(folder, 'README.txt'), encoding='utf-8-sig', errors='replace').readline()
        return tuple(map(int, re.search(r'v(\d+(?:\.\d+)*)', head).group(1).split('.')))
    except (OSError, AttributeError):
        return ()


def checksums(ps1, name):
    i = ps1.index(name)
    return dict(re.findall(r"'([\w.\-]+)'\s*=\s*'([0-9a-f]{8})'", ps1[i:ps1.index('}', i)]))


def bps(patch, src):
    pos = 4

    def num():
        nonlocal pos
        v, s = 0, 1
        while True:
            x = patch[pos]
            pos += 1
            v += (x & 127) * s
            if x & 128:
                return v
            s <<= 7
            v += s

    size_in, size_out, meta = num(), num(), num()
    pos += meta
    assert size_in == len(src), 'wrong source size for the BPS patch'
    out, sr, tr = bytearray(), 0, 0
    while pos < len(patch) - 12:
        q = num()
        cmd, n = q & 3, (q >> 2) + 1
        if cmd == 0:
            out += src[len(out):len(out) + n]
        elif cmd == 1:
            out += patch[pos:pos + n]
            pos += n
        else:
            d = num()
            off = -(d >> 1) if d & 1 else d >> 1
            if cmd == 2:
                sr += off
                out += src[sr:sr + n]
                sr += n
            else:
                tr += off
                for _ in range(n):
                    out.append(out[tr])
                    tr += 1
    assert len(out) == size_out
    return bytes(out)


def pack(chunks, size):
    """unique tiles (empty tile first) and a 32-bit index; every tile is checked back"""
    seen, tiles, index = {bytes(size): 0}, [bytes(size)], array.array('I')
    for d in chunks:
        d = d.translate(SWAP)
        for i in range(0, len(d), size):
            t = d[i:i + size]
            k = seen.get(t)
            if k is None:
                k = seen[t] = len(tiles)
                tiles.append(t)
            assert tiles[k] == t
            index.append(k)
    if sys.byteorder == 'big':
        index.byteswap()
    print('  %d tiles, %d different' % (len(index), len(tiles)))
    return b''.join(tiles), index.tobytes()


def pad(d, pieces):
    """always the same length, so a core also takes the ROM of the next patch version"""
    size = pieces * 0x1000000
    if len(d) > size:
        sys.exit('this patch version has more graphics than this script knows: get the newest one')
    return d + bytes(size - len(d))


def main(rom, patchdir, dst, header=None):
    found = sorted((root for root, _, names in os.walk(patchdir) if 'install.ps1' in names), key=version)
    if not found:
        sys.exit('install.ps1 not found: put the unzipped WrestleFest Plus patch in this folder')
    if not os.path.isfile(rom):
        sys.exit(rom + ' not found: put your WWF WrestleFest ROM (World set) in this folder')
    patchdir = found[-1]
    print('patch:', os.path.basename(os.path.abspath(patchdir)))
    ps1 = open(os.path.join(patchdir, 'install.ps1'), encoding='utf-8-sig').read()
    need, plus = checksums(ps1, '$need ='), checksums(ps1, '$plus =')

    have = {}
    with zipfile.ZipFile(rom) as z:
        for e in z.infolist():
            if 65536 <= e.file_size <= 1048576:
                d = z.read(e)
                for k, c in need.items():
                    if crc(d) == c:
                        have[k] = d
    if set(have) != set(need):
        sys.exit('missing from your ROM (World set needed): ' + ', '.join(sorted(set(need) - set(have))))

    def plusfile(n):
        d = open(os.path.join(patchdir, 'files', n), 'rb').read()
        if crc(d) != plus[n]:
            sys.exit('damaged patch file: ' + n)
        return d

    print('your ROM is right; patching')
    have['31j10.ic73'] = bps(open(os.path.join(patchdir, 'files', '31j10.bps'), 'rb').read(), have['31j10.ic73'])
    if crc(have['31j10.ic73']) != 'ef97828c':
        sys.exit('the BPS patch did not apply correctly')

    files, regions = {}, []
    get = lambda n: have[n] if n in have else plusfile(n)

    def region(name, flags, items):
        """items: (file name, data) one after the other"""
        lines, off = [], 0
        for n, d in items:
            files[n] = d
            lines.append(('ROM_LOAD', n, off, len(d)))
            off += len(d)
        regions.append((name, off, flags, lines))

    split = lambda p, d, c=0x1000000: [('%s%d.bin' % (p, i // c), d[i:i + c]) for i in range(0, len(d), c)]

    region('R_MUS', '0', [('plusmus.bin', get('plusmus.bin'))])
    print('sprites')
    tiles, index = pack(map(get, ('plusspr.bin', 'plusspr2.bin', 'plusspr3.bin')), 128)
    region('R_SPR', '0', split('pspr', pad(tiles, 6)))
    region('R_SPRIX', '0', [('psprix.bin', index)])
    print('backgrounds')
    tiles, index = pack(map(get, ('plusbg.bin', 'plusbg2.bin', 'plusbg3.bin')), 128)
    region('R_BG', '0', split('pbg', pad(tiles, 2)))
    region('R_BGIX', '0', [('pbgix.bin', index)])
    region('R_FG', '0', [('pfg.bin', (get('plusfg.bin') + get('plusfg2.bin')).translate(SWAP))])
    for n in ('31e13-0.ic19', '31e14-0.ic18'):
        files[n] = get(n)
    regions.append(('REGION_CPU1', 0x80000, '0', [('ROM_LOAD16_BYTE', '31e13-0.ic19', 1, 0x40000),
                                                  ('ROM_LOAD16_BYTE', '31e14-0.ic18', 0, 0x40000)]))
    for name, flags, names in (
            ('REGION_CPU2', '0', '31a11-2.ic42'),
            ('R_OKI', '0', '31j10.ic73 plusoki.bin'),
            ('REGION_GFX1', 'ROMREGION_DISPOSE', '31e12-0.ic33'),
            ('REGION_GFX2', 'ROMREGION_DISPOSE', '31j3.ic9 31j2.ic8 31j5.ic11 31j4.ic10 31j6.ic12 31j7.ic13 31j9.ic15 31j8.ic14'),
            ('REGION_GFX3', 'ROMREGION_DISPOSE', '31j1.ic2 31j0.ic1'),
            ('R_VOX', '0', 'plusvox.bin'), ('R_CROWD', '0', 'pluscrwd.bin'), ('R_SND', '0', 'plussnd.bin'),
            ('R_PRG', '0', 'plusprg.bin'), ('R_DAT', '0', 'plusdat.bin'), ('R_X', '0', 'plusx.bin'),
            ('R_Y', '0', 'plusy.bin'), ('R_Z', '0', 'plusz.bin'), ('R_LOOK', '0', 'pluslook.bin'),
            ('R_MOV', '0', 'plusmov.bin'), ('R_W', '0', 'plusw.bin plusw2.bin')):
        region(name, flags, [(n, get(n)) for n in names.split()])

    if header:
        with open(header, 'w', newline='\n') as f:
            f.write('ROM_START( wwfwfestp )\n')
            for name, size, flags, lines in regions:
                f.write('\tROM_REGION( 0x%x, %s, %s )\n' % (size, name, flags))
                for macro, n, off, length in lines:
                    f.write('\t%s( "%s", 0x%x, 0x%x, CRC(%s) SHA1(%s) )\n' % (macro, n, off, length, crc(files[n]), hashlib.sha1(files[n]).hexdigest()))
            f.write('ROM_END\n')

    print('writing', dst)
    with zipfile.ZipFile(dst, 'w', zipfile.ZIP_DEFLATED, compresslevel=9) as w:
        for n, d in files.items():
            w.writestr(zipfile.ZipInfo(n, (2026, 12, 30, 0, 0, 0)), d, zipfile.ZIP_DEFLATED, 9)
    with zipfile.ZipFile(dst) as z:
        assert z.testzip() is None
    print('done: %d files, %.1f MB unpacked, %.1f MB zipped' % (len(files), sum(map(len, files.values())) / 1e6, os.path.getsize(dst) / 1e6))


if __name__ == '__main__':
    if len(sys.argv) not in (4, 5):
        sys.exit(__doc__)
    main(*sys.argv[1:])
