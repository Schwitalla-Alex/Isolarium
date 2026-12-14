using System.IO;
using System.IO.Compression;
using System.Text;
using System.Windows.Media;
using System.Windows.Media.Imaging;

// Verlustfreie Verkleinerung von PNG-Dateien: PngTool shrink <Datei oder Ordner> …
static class Program
{
    [STAThread]
    static int Main(string[] args)
    {
        if (args.Length < 2 || args[0] != "shrink")
        {
            Console.Error.WriteLine("Aufruf: PngTool shrink <Datei.png oder Ordner> …");
            return 2;
        }

        var files = args.Skip(1).SelectMany(a => Directory.Exists(a)
            ? Directory.GetFiles(a, "*.png", SearchOption.TopDirectoryOnly)
            : [a]).ToList();
        long before = 0, after = 0;
        foreach (var file in files)
        {
            var original = File.ReadAllBytes(file);
            var pixels = Decode(original, out int w, out int h);
            var best = Encode(pixels, w, h);
            before += original.Length;
            if (best.Length < original.Length)
            {
                var check = Decode(best, out int w2, out int h2);
                if (w2 != w || h2 != h || !SamePixels(pixels, check))
                {
                    Console.Error.WriteLine($"FEHLER: {Path.GetFileName(file)} – neue Fassung weicht ab, Original bleibt.");
                    after += original.Length;
                    continue;
                }
                File.WriteAllBytes(file, best);
                after += best.Length;
                Console.WriteLine($"{Path.GetFileName(file)}: {original.Length / 1024} → {best.Length / 1024} KB");
            }
            else
            {
                after += original.Length;
                Console.WriteLine($"{Path.GetFileName(file)}: {original.Length / 1024} KB (bleibt)");
            }
        }
        Console.WriteLine($"Gesamt: {before / 1024} → {after / 1024} KB");
        return 0;
    }

    /// <summary>Pixel als BGRA (nicht vormultipliziert), Zeilen von oben.</summary>
    static byte[] Decode(byte[] png, out int w, out int h)
    {
        using var ms = new MemoryStream(png);
        var frame = BitmapDecoder.Create(ms, BitmapCreateOptions.PreservePixelFormat, BitmapCacheOption.OnLoad).Frames[0];
        var bgra = new FormatConvertedBitmap(frame, PixelFormats.Bgra32, null, 0);
        w = bgra.PixelWidth; h = bgra.PixelHeight;
        var px = new byte[w * h * 4];
        bgra.CopyPixels(px, w * 4, 0);
        return px;
    }

    /// <summary>Gleich, wobei bei völlig durchsichtigen Pixeln die Farbe keine Rolle spielt.</summary>
    static bool SamePixels(byte[] a, byte[] b)
    {
        if (a.Length != b.Length) return false;
        for (int i = 0; i < a.Length; i += 4)
        {
            if (a[i + 3] != b[i + 3]) return false;
            if (a[i + 3] == 0) continue;
            if (a[i] != b[i] || a[i + 1] != b[i + 1] || a[i + 2] != b[i + 2]) return false;
        }
        return true;
    }

    static byte[] Encode(byte[] bgra, int w, int h)
    {
        int n = w * h;
        bool alpha = false;
        for (int i = 3; i < bgra.Length; i += 4) if (bgra[i] != 255) { alpha = true; break; }

        // Palette, wenn höchstens 256 Farben (RGBA, durchsichtige Pixel zusammengefasst)
        var palette = new Dictionary<uint, int>();
        var order = new List<uint>();
        for (int i = 0; i < n && palette.Count <= 256; i++)
        {
            uint key = Key(bgra, i);
            if (!palette.ContainsKey(key)) { palette[key] = palette.Count; order.Add(key); }
        }

        var candidates = new List<byte[]>();
        if (palette.Count <= 256)
        {
            // Durchsichtige Einträge nach vorn (kürzerer tRNS-Block)
            order = order.OrderBy(k => (k >> 24) == 255 ? 1 : 0).ToList();
            var index = order.Select((k, i) => (k, i)).ToDictionary(t => t.k, t => t.i);
            int depth = order.Count <= 2 ? 1 : order.Count <= 4 ? 2 : order.Count <= 16 ? 4 : 8;
            int stride = (w * depth + 7) / 8;
            var raw = new byte[h * stride];
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                {
                    int v = index[Key(bgra, y * w + x)];
                    int bit = x * depth;
                    raw[y * stride + bit / 8] |= (byte)(v << (8 - depth - bit % 8));
                }
            foreach (var adaptive in new[] { false, true })
                candidates.Add(Png(w, h, depth, 3, Filter(raw, h, stride, 1, adaptive), order));
        }

        int bpp = alpha ? 4 : 3;
        var rgb = new byte[h * w * bpp];
        for (int i = 0, o = 0; i < n; i++)
        {
            rgb[o++] = bgra[i * 4 + 2]; rgb[o++] = bgra[i * 4 + 1]; rgb[o++] = bgra[i * 4];
            if (alpha) rgb[o++] = bgra[i * 4 + 3];
        }
        candidates.Add(Png(w, h, 8, alpha ? 6 : 2, Filter(rgb, h, w * bpp, bpp, adaptive: true), null));
        return candidates.OrderBy(c => c.Length).First();
    }

    static uint Key(byte[] bgra, int i)
    {
        byte a = bgra[i * 4 + 3];
        if (a == 0) return 0;
        return (uint)(a << 24 | bgra[i * 4 + 2] << 16 | bgra[i * 4 + 1] << 8 | bgra[i * 4]);
    }

    /// <summary>Zeilenfilter: ohne (Palette) oder je Zeile der mit der kleinsten Summe der Beträge.</summary>
    static byte[] Filter(byte[] raw, int h, int stride, int bpp, bool adaptive)
    {
        var output = new byte[h * (stride + 1)];
        var line = new byte[stride];
        for (int y = 0; y < h; y++)
        {
            int best = 0; long bestSum = long.MaxValue;
            for (int f = 0; f < (adaptive ? 5 : 1); f++)
            {
                long sum = 0;
                for (int x = 0; x < stride; x++)
                {
                    line[x] = Apply(f, raw, y, x, stride, bpp);
                    sum += line[x] < 128 ? line[x] : 256 - line[x];
                }
                if (sum < bestSum) { bestSum = sum; best = f; }
            }
            output[y * (stride + 1)] = (byte)best;
            for (int x = 0; x < stride; x++)
                output[y * (stride + 1) + 1 + x] = Apply(best, raw, y, x, stride, bpp);
        }
        return output;
    }

    static byte Apply(int f, byte[] raw, int y, int x, int stride, int bpp)
    {
        int cur = raw[y * stride + x];
        int a = x >= bpp ? raw[y * stride + x - bpp] : 0;
        int b = y > 0 ? raw[(y - 1) * stride + x] : 0;
        int c = x >= bpp && y > 0 ? raw[(y - 1) * stride + x - bpp] : 0;
        return f switch
        {
            0 => (byte)cur,
            1 => (byte)(cur - a),
            2 => (byte)(cur - b),
            3 => (byte)(cur - (a + b) / 2),
            _ => (byte)(cur - Paeth(a, b, c)),
        };
    }

    static int Paeth(int a, int b, int c)
    {
        int p = a + b - c, pa = Math.Abs(p - a), pb = Math.Abs(p - b), pc = Math.Abs(p - c);
        return pa <= pb && pa <= pc ? a : pb <= pc ? b : c;
    }

    static byte[] Png(int w, int h, int depth, int colorType, byte[] filtered, List<uint>? palette)
    {
        using var ms = new MemoryStream();
        ms.Write([0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A]);
        var ihdr = new byte[13];
        BE(ihdr, 0, w); BE(ihdr, 4, h);
        ihdr[8] = (byte)depth; ihdr[9] = (byte)colorType;
        Chunk(ms, "IHDR", ihdr);
        if (palette != null)
        {
            Chunk(ms, "PLTE", palette.SelectMany(k => new[] { (byte)(k >> 16), (byte)(k >> 8), (byte)k }).ToArray());
            int transparent = palette.FindLastIndex(k => (k >> 24) != 255) + 1;
            if (transparent > 0)
                Chunk(ms, "tRNS", palette.Take(transparent).Select(k => (byte)(k >> 24)).ToArray());
        }
        using (var z = new MemoryStream())
        {
            using (var zs = new ZLibStream(z, CompressionLevel.SmallestSize, leaveOpen: true))
                zs.Write(filtered);
            Chunk(ms, "IDAT", z.ToArray());
        }
        Chunk(ms, "IEND", []);
        return ms.ToArray();
    }

    static void BE(byte[] b, int at, int v) { b[at] = (byte)(v >> 24); b[at + 1] = (byte)(v >> 16); b[at + 2] = (byte)(v >> 8); b[at + 3] = (byte)v; }

    static void Chunk(Stream s, string type, byte[] data)
    {
        var len = new byte[4]; BE(len, 0, data.Length); s.Write(len);
        var t = Encoding.ASCII.GetBytes(type); s.Write(t); s.Write(data);
        uint crc = Crc(Crc(0xFFFFFFFF, t), data) ^ 0xFFFFFFFF;
        var c = new byte[4]; BE(c, 0, (int)crc); s.Write(c);
    }

    static readonly uint[] CrcTable = Enumerable.Range(0, 256).Select(n =>
    {
        uint c = (uint)n;
        for (int k = 0; k < 8; k++) c = (c & 1) != 0 ? 0xEDB88320 ^ (c >> 1) : c >> 1;
        return c;
    }).ToArray();

    static uint Crc(uint crc, byte[] data)
    {
        foreach (var b in data) crc = CrcTable[(crc ^ b) & 0xFF] ^ (crc >> 8);
        return crc;
    }
}
