// Turns your own WWF WrestleFest ROM and the WrestleFest Plus v3.1.5 patch into wwfwfestp.zip for RetroArch.
// Same result as scripts/make_rom.py, without Python. Nothing from the patch is ever run; its data files are only read.
using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Text;
using System.Text.RegularExpressions;

public class Problem : Exception { public Problem(string s) : base(s) { } }

// files of a zip, or of a folder that somebody already unzipped
public class Source : IDisposable
{
    ZipArchive zip; string dir; Dictionary<string, ZipArchiveEntry> entries;
    public Source(string path)
    {
        if (Directory.Exists(path)) { dir = path; return; }
        try { zip = new ZipArchive(File.OpenRead(path), ZipArchiveMode.Read); }
        catch (InvalidDataException) { throw new Problem("This is not a working zip file: " + path); }
        entries = new Dictionary<string, ZipArchiveEntry>(StringComparer.OrdinalIgnoreCase);
        foreach (ZipArchiveEntry e in zip.Entries) entries[e.FullName.Replace('\\', '/')] = e;
    }
    public IEnumerable<ZipArchiveEntry> Entries { get { return entries == null ? new List<ZipArchiveEntry>() : (IEnumerable<ZipArchiveEntry>)entries.Values; } }
    public bool IsZip { get { return zip != null; } }
    string Root()
    {
        foreach (string n in entries.Keys) if (n.EndsWith("install.ps1", StringComparison.OrdinalIgnoreCase)) return n.Substring(0, n.Length - 11);
        return null;
    }
    public byte[] Read(string name)   // relative to the folder that has install.ps1; null if missing
    {
        if (dir != null)
        {
            string p = Path.Combine(dir, name.Replace('/', Path.DirectorySeparatorChar));
            return File.Exists(p) ? File.ReadAllBytes(p) : null;
        }
        string r = Root(); ZipArchiveEntry e;
        return r != null && entries.TryGetValue(r + name, out e) ? Read(e) : null;
    }
    public static byte[] Read(ZipArchiveEntry e)
    {
        byte[] d = new byte[e.Length]; int at = 0;
        try
        {
            using (Stream s = e.Open())
                while (at < d.Length) { int n = s.Read(d, at, d.Length - at); if (n <= 0) break; at += n; }
        }
        catch (InvalidDataException) { at = -1; }
        if (at != d.Length) throw new Problem("This zip file is damaged (" + e.Name + ").");
        return d;
    }
    public void Dispose() { if (zip != null) zip.Dispose(); }
}

public static class Packer
{
    static uint[] table = MakeTable();
    static uint[] MakeTable()
    {
        uint[] t = new uint[256];
        for (uint i = 0; i < 256; i++) { uint c = i; for (int k = 0; k < 8; k++) c = (c & 1) != 0 ? 0xEDB88320u ^ (c >> 1) : c >> 1; t[i] = c; }
        return t;
    }
    public static string Crc(byte[] d)
    {
        uint c = 0xFFFFFFFFu; uint[] t = table;
        for (int i = 0; i < d.Length; i++) c = t[(c ^ d[i]) & 255] ^ (c >> 8);
        return (c ^ 0xFFFFFFFFu).ToString("x8");
    }

    static Dictionary<string, string> Checksums(string ps1, string name)
    {
        int a = ps1.IndexOf(name, StringComparison.Ordinal), b = a < 0 ? -1 : ps1.IndexOf('}', a);
        if (b < 0) throw new Problem("This patch looks different from v3.1.5.");
        Dictionary<string, string> r = new Dictionary<string, string>();
        foreach (Match m in Regex.Matches(ps1.Substring(a, b - a), @"'([\w.\-]+)'\s*=\s*'([0-9a-f]{8})'")) r[m.Groups[1].Value] = m.Groups[2].Value;
        return r;
    }
    static Dictionary<string, string> Checksums(Source patch, string name)
    {
        byte[] d = patch.Read("install.ps1");
        return d == null ? null : Checksums(Encoding.UTF8.GetString(d), name);
    }

    // "tested", "first" (v3.1.5 before its first refresh), "other" or "none"
    public static string WhichPatch(string path)
    {
        try
        {
            using (Source s = new Source(path))
            {
                Dictionary<string, string> p = Checksums(s, "$plus =");
                if (p == null) return "none";
                StringBuilder b = new StringBuilder(); List<string> k = new List<string>(p.Keys); k.Sort(StringComparer.Ordinal);
                foreach (string n in k) b.Append(n).Append(p[n]);
                string id = Crc(Encoding.ASCII.GetBytes(b.ToString()));
                return id == "d8c24cc5" ? "tested" : id == "f5949d78" ? "first" : "other";
            }
        }
        catch (Problem) { return "none"; }
        catch (IOException) { return "none"; }
        catch (UnauthorizedAccessException) { return "none"; }
    }

    // the 15 chips of the World set, found by content, so file names don't matter
    static readonly string[] chips = {
        "31a11-2.ic42", "5ddebfea", "31e12-0.ic33", "06f22615", "31e13-0.ic19", "bd02e3c4", "31e14-0.ic18", "933ea1a0",
        "31j0.ic1", "8a12b450", "31j1.ic2", "82ed7155", "31j10.ic73", "6c522edb", "31j2.ic8", "b5a97465", "31j3.ic9", "e395cf1d",
        "31j4.ic10", "00edb66a", "31j5.ic11", "2ce545e8", "31j6.ic12", "79956cf8", "31j7.ic13", "74d774c3", "31j8.ic14", "44abe127", "31j9.ic15", "dd387289" };
    static Dictionary<string, byte[]> Rom(string path)
    {
        Dictionary<string, byte[]> have = new Dictionary<string, byte[]>();
        using (Source s = new Source(path))
        {
            if (!s.IsZip) throw new Problem("Please choose the zip file, not a folder.");
            foreach (ZipArchiveEntry e in s.Entries)
            {
                if (e.Length < 65536 || e.Length > 1048576) continue;
                byte[] d = Source.Read(e); string c = Crc(d);
                for (int i = 0; i < chips.Length; i += 2) if (chips[i + 1] == c) have[chips[i]] = d;
            }
        }
        List<string> miss = new List<string>();
        for (int i = 0; i < chips.Length; i += 2) if (!have.ContainsKey(chips[i])) miss.Add(chips[i]);
        if (miss.Count == 15) throw new Problem("This zip is not WWF WrestleFest. Choose your wwfwfest.zip.");
        if (miss.Count > 0) throw new Problem("This is another version of WWF WrestleFest. The World set (wwfwfest.zip) is needed.\nNot found in it: " + string.Join(", ", miss.ToArray()));
        return have;
    }
    public static void CheckRom(string path) { Rom(path); }

    static long Num(byte[] p, ref int pos)
    {
        long v = 0, s = 1;
        while (true) { byte x = p[pos++]; v += (x & 127) * s; if ((x & 128) != 0) return v; s <<= 7; v += s; }
    }
    static byte[] Bps(byte[] p, byte[] src)
    {
        int pos = 4; long a = Num(p, ref pos), size = Num(p, ref pos), meta = Num(p, ref pos); pos += (int)meta;
        if (a != src.Length) throw new Problem("The patch does not fit this ROM.");
        byte[] o = new byte[size]; int at = 0; long sr = 0, tr = 0;
        while (pos < p.Length - 12)
        {
            long q = Num(p, ref pos); int cmd = (int)(q & 3), n = (int)(q >> 2) + 1;
            if (cmd == 0) { Array.Copy(src, at, o, at, n); at += n; }
            else if (cmd == 1) { Array.Copy(p, pos, o, at, n); pos += n; at += n; }
            else
            {
                long d = Num(p, ref pos), off = (d & 1) != 0 ? -(d >> 1) : d >> 1;
                if (cmd == 2) { sr += off; Array.Copy(src, sr, o, at, n); sr += n; at += n; }
                else { tr += off; while (n-- > 0) o[at++] = o[tr++]; }
            }
        }
        return o;
    }

    static void Swap(byte[] d) { for (int i = 0; i < d.Length; i++) d[i] = (byte)((d[i] << 4) | (d[i] >> 4)); }

    // keeps every different 128-byte tile once (the empty one first) and writes a 32-bit index
    static void Tiles(Func<string, byte[]> get, string[] names, int pieces, string prefix, Action<string, byte[]> put)
    {
        const int T = 128; int max = pieces * (0x1000000 / T), mask = (1 << 22) - 1, count = 1;
        byte[] store = new byte[max * T]; int[] slots = new int[mask + 1];   // tile number + 1
        slots[(int)(Hash(store, 0) & (uint)mask)] = 1;
        MemoryStream index = new MemoryStream();
        foreach (string name in names)
        {
            byte[] d = get(name); Swap(d); byte[] ix = new byte[d.Length / T * 4];
            for (int i = 0, w = 0; i < d.Length; i += T, w += 4)
            {
                int h = (int)(Hash(d, i) & (uint)mask), k;
                while (true)
                {
                    k = slots[h] - 1;
                    if (k < 0)
                    {
                        if (count == max) throw new Problem("This patch has more graphics than this builder knows.");
                        k = count++; Buffer.BlockCopy(d, i, store, k * T, T); slots[h] = k + 1; break;
                    }
                    if (Same(store, k * T, d, i)) break;
                    h = (h + 1) & mask;
                }
                ix[w] = (byte)k; ix[w + 1] = (byte)(k >> 8); ix[w + 2] = (byte)(k >> 16); ix[w + 3] = (byte)(k >> 24);
            }
            index.Write(ix, 0, ix.Length);
        }
        for (int i = 0; i < pieces; i++) { byte[] b = new byte[0x1000000]; Buffer.BlockCopy(store, i * 0x1000000, b, 0, b.Length); put(prefix + i + ".bin", b); }
        put(prefix + "ix.bin", index.ToArray());
    }
    static uint Hash(byte[] d, int at)
    {
        ulong h = 14695981039346656037UL;
        unchecked { for (int i = 0; i < 128; i += 8) { h = (h ^ BitConverter.ToUInt64(d, at + i)) * 1099511628211UL; h ^= h >> 29; } }
        return (uint)(h ^ (h >> 32));
    }
    static bool Same(byte[] a, int i, byte[] b, int j)
    {
        for (int k = 0; k < 128; k += 8) if (BitConverter.ToUInt64(a, i + k) != BitConverter.ToUInt64(b, j + k)) return false;
        return true;
    }

    public static void Build(string rom, string patchPath, string dst, Action<string> say)
    {
        say("Reading your ROM");
        Dictionary<string, byte[]> have = Rom(rom);
        string which = WhichPatch(patchPath);
        if (which != "tested" && which != "first") throw new Problem("This is not the v3.1.5 patch this builder was made for.");
        Dictionary<string, string> want = new Dictionary<string, string>();
        foreach (string l in (which == "tested" ? RESULT : RESULT + FIRST).Split(' ')) if (l != "") want[l.Split('=')[0]] = l.Split('=')[1];
        string tmp = dst + ".part"; int done = 0;
        using (Source patch = new Source(patchPath))
        {
            Dictionary<string, string> plus = Checksums(patch, "$plus =");
            Func<string, byte[]> get = delegate(string n)
            {
                byte[] d;
                if (have.TryGetValue(n, out d)) return d;
                d = patch.Read("files/" + n);
                if (d == null) throw new Problem("The patch is not complete (" + n + " is missing).");
                if (Crc(d) != plus[n]) throw new Problem("The patch is damaged (" + n + ").");
                return d;
            };
            byte[] bps = patch.Read("files/31j10.bps");
            if (bps == null) throw new Problem("The patch is not complete (31j10.bps is missing).");
            have["31j10.ic73"] = Bps(bps, have["31j10.ic73"]);
            using (ZipArchive z = new ZipArchive(new FileStream(tmp, FileMode.Create), ZipArchiveMode.Create))
            {
                Action<string, byte[]> put = delegate(string n, byte[] d)
                {
                    string w;
                    if (!want.TryGetValue(n, out w) || w != Crc(d)) throw new Problem("Something went wrong while making " + n + ".");
                    ZipArchiveEntry e = z.CreateEntry(n, CompressionLevel.Optimal);
                    e.LastWriteTime = new DateTimeOffset(2026, 12, 30, 0, 0, 0, TimeSpan.Zero);
                    using (Stream s = e.Open()) s.Write(d, 0, d.Length);
                    done++;
                };
                say("Packing the wrestlers (the longest step)");
                Tiles(get, new string[] { "plusspr.bin", "plusspr2.bin", "plusspr3.bin" }, 6, "pspr", put);
                say("Packing the arenas");
                Tiles(get, new string[] { "plusbg.bin", "plusbg2.bin", "plusbg3.bin" }, 2, "pbg", put);
                byte[] f1 = get("plusfg.bin"), f2 = get("plusfg2.bin"), fg = new byte[f1.Length + f2.Length];
                Buffer.BlockCopy(f1, 0, fg, 0, f1.Length); Buffer.BlockCopy(f2, 0, fg, f1.Length, f2.Length);
                Swap(fg); put("pfg.bin", fg);
                say("Packing music, voices and the rest");
                for (int i = 0; i < chips.Length; i += 2) put(chips[i], have[chips[i]]);
                foreach (string n in "plusmus plusoki plusvox pluscrwd plussnd plusprg plusdat plusx plusy plusz pluslook plusmov plusw plusw2".Split(' '))
                    put(n + ".bin", get(n + ".bin"));
            }
        }
        if (done != want.Count) throw new Problem("The game file is not complete.");
        say("Checking the finished game file");
        using (Source s = new Source(tmp))
            foreach (ZipArchiveEntry e in s.Entries)
                if (Crc(Source.Read(e)) != want[e.FullName]) throw new Problem("The finished game file could not be read back (" + e.Name + ").");
        if (File.Exists(dst)) File.Delete(dst);
        File.Move(tmp, dst);
    }
    const string RESULT = "plusmus.bin=3120153c pspr0.bin=3d10c903 pspr1.bin=703f40fa pspr2.bin=66b0d9f5 pspr3.bin=e951253e pspr4.bin=6b0d8cfd pspr5.bin=3c4ed027 psprix.bin=570c398a pbg0.bin=b3657c25 pbg1.bin=a27e9194 pbgix.bin=b0b5ee67 pfg.bin=5c580aef 31e13-0.ic19=bd02e3c4 31e14-0.ic18=933ea1a0 31a11-2.ic42=5ddebfea 31j10.ic73=ef97828c plusoki.bin=ac00d1b3 31e12-0.ic33=06f22615 31j3.ic9=e395cf1d 31j2.ic8=b5a97465 31j5.ic11=2ce545e8 31j4.ic10=00edb66a 31j6.ic12=79956cf8 31j7.ic13=74d774c3 31j9.ic15=dd387289 31j8.ic14=44abe127 31j1.ic2=82ed7155 31j0.ic1=8a12b450 plusvox.bin=6e852731 pluscrwd.bin=c60a3e12 plussnd.bin=a3964887 plusprg.bin=7535575a plusdat.bin=d67ea1be plusx.bin=26896d6a plusy.bin=ed14af7c plusz.bin=5e615cae pluslook.bin=e96a8f5b plusmov.bin=a472c508 plusw.bin=003b3bae plusw2.bin=3f772751";
    const string FIRST = " plusprg.bin=1cfb36f0 plusx.bin=38fc1e2e";   // files that differ in the first v3.1.5
}
