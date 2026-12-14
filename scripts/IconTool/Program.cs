using System.Globalization;
using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

// Werkzeug für das App-Symbol: Analyse (Wasserzeichen), Freistellen, Verkleinern mit Lanczos, Nachschärfen,
// ICO (BMP-Einträge bis 128, PNG für 256), PNG-Fassungen, Vorschau und Social-Preview-Bild.
static class Program
{
    [STAThread]
    static int Main(string[] args)
    {
        var src = Img.Load(args[1]);
        if (args[0] == "analyze") { Analyze(src); return 0; }
        if (args[0] == "build") { Build(src, args[2]); return 0; }
        Console.Error.WriteLine("analyze <bild> | build <bild> <ausgabe>");
        return 2;
    }

    // ---------------- Analyse: zusammenhängende nicht-weiße Bereiche ----------------
    static void Analyze(Img img)
    {
        int w = img.W, h = img.H;
        var dark = new bool[w * h];
        for (int i = 0; i < w * h; i++)
            dark[i] = Math.Min(img.R[i], Math.Min(img.G[i], img.B[i])) < 0.94f;
        var seen = new bool[w * h];
        var comps = new List<(int size, int x0, int y0, int x1, int y1, float minV)>();
        var q = new Queue<int>();
        for (int s = 0; s < w * h; s++)
        {
            if (!dark[s] || seen[s]) continue;
            int size = 0, x0 = w, y0 = h, x1 = 0, y1 = 0; float minV = 1;
            seen[s] = true; q.Enqueue(s);
            while (q.Count > 0)
            {
                int p = q.Dequeue(), x = p % w, y = p / w; size++;
                x0 = Math.Min(x0, x); x1 = Math.Max(x1, x); y0 = Math.Min(y0, y); y1 = Math.Max(y1, y);
                minV = Math.Min(minV, Math.Min(img.R[p], Math.Min(img.G[p], img.B[p])));
                foreach (var n in new[] { p - 1, p + 1, p - w, p + w })
                {
                    if (n < 0 || n >= w * h || seen[n] || !dark[n]) continue;
                    if ((n == p - 1 && x == 0) || (n == p + 1 && x == w - 1)) continue;
                    seen[n] = true; q.Enqueue(n);
                }
            }
            comps.Add((size, x0, y0, x1, y1, minV));
        }
        Console.WriteLine($"Bild {w}x{h}, nicht-weiße Bereiche (Kanal < 240): {comps.Count}");
        foreach (var c in comps.OrderByDescending(c => c.size).Take(15))
            Console.WriteLine($"  {c.size,8} px  x {c.x0}-{c.x1}  y {c.y0}-{c.y1}  dunkelster Wert {(int)(c.minV * 255)}");
        // Ecken: dunkelster Wert in je 400 x 400 px
        foreach (var (cx, cy, name) in new[] { (0, 0, "oben links"), (w - 400, 0, "oben rechts"), (0, h - 400, "unten links"), (w - 400, h - 400, "unten rechts") })
        {
            float m = 1; int n = 0;
            for (int y = cy; y < cy + 400; y++) for (int x = cx; x < cx + 400; x++)
            {
                int p = y * w + x; float v = Math.Min(img.R[p], Math.Min(img.G[p], img.B[p]));
                m = Math.Min(m, v); if (v < 0.94f) n++;
            }
            Console.WriteLine($"  Ecke {name}: dunkelster Wert {(int)(m * 255)}, Pixel unter 240: {n}");
        }
    }

    // ---------------- Erstellen ----------------
    static void Build(Img src, string outDir)
    {
        Directory.CreateDirectory(outDir);
        var cut = Matte(src);
        var square = CropSquare(cut, 0.94f);
        Console.WriteLine($"Freigestellt und zugeschnitten: {square.W}x{square.H}");

        var master = Resize(square, 1024, 1024);
        master.SavePng(Path.Combine(outDir, "isolarium-1024.png"));
        Resize(square, 512, 512).SavePng(Path.Combine(outDir, "isolarium-512.png"));
        Resize(square, 256, 256).SavePng(Path.Combine(outDir, "isolarium-256.png"));

        int[] sizes = [16, 20, 24, 32, 40, 48, 64, 96, 128, 256];
        var plain = new Dictionary<int, Img>();
        var final = new Dictionary<int, Img>();
        foreach (var s in sizes)
        {
            var r = Resize(square, s, s);
            plain[s] = r;
            final[s] = s <= 24 ? Sharpen(r, s == 16 ? 0.7f : s == 20 ? 0.6f : 0.5f) : r;
        }
        WriteIco(Path.Combine(outDir, "Isolarium.ico"), sizes.Select(s => final[s]).ToList());
        Console.WriteLine("Isolarium.ico: " + string.Join(", ", sizes));

        Preview(plain, final, Path.Combine(outDir, "vorschau-klein.png"));
        SocialPreview(square, Path.Combine(outDir, "social-preview-1280x640.png"));
    }

    // Hintergrund freistellen: von außen zusammenhängendes Weiß wird durchsichtig; am Übergang zur Kontur wird der
    // Anteil Weiß herausgerechnet (Kantenglättung bleibt, kein weißer Saum).
    static Img Matte(Img src)
    {
        int w = src.W, h = src.H, n = w * h;
        var outside = new bool[n];
        var q = new Queue<int>();
        bool Light(int p) => src.R[p] > 0.78f && src.G[p] > 0.78f && src.B[p] > 0.78f;
        for (int x = 0; x < w; x++) { Seed(x); Seed((h - 1) * w + x); }
        for (int y = 0; y < h; y++) { Seed(y * w); Seed(y * w + w - 1); }
        void Seed(int p) { if (!outside[p] && Light(p)) { outside[p] = true; q.Enqueue(p); } }
        while (q.Count > 0)
        {
            int p = q.Dequeue(), x = p % w;
            if (x > 0) Seed(p - 1);
            if (x < w - 1) Seed(p + 1);
            if (p >= w) Seed(p - w);
            if (p < n - w) Seed(p + w);
        }
        // Konturfarbe: Mittel der dunklen Pixel
        double rb = 0, gb = 0, bb = 0; int cnt = 0;
        for (int p = 0; p < n; p++)
            if (src.R[p] < 0.2f && src.G[p] < 0.6f) { rb += src.R[p]; gb += src.G[p]; bb += src.B[p]; cnt++; }
        rb /= cnt; gb /= cnt; bb /= cnt;
        Console.WriteLine($"Konturfarbe etwa #{(int)(rb * 255):X2}{(int)(gb * 255):X2}{(int)(bb * 255):X2}");

        // Übergangsband: bis 4 px neben dem Außenbereich
        var band = new bool[n];
        for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                int p = y * w + x;
                if (outside[p]) continue;
                for (int dy = -4; dy <= 4 && !band[p]; dy++)
                    for (int dx = -4; dx <= 4; dx++)
                    {
                        int xx = x + dx, yy = y + dy;
                        if (xx < 0 || yy < 0 || xx >= w || yy >= h) continue;
                        if (outside[yy * w + xx]) { band[p] = true; break; }
                    }
            }

        var o = new Img(w, h);
        for (int p = 0; p < n; p++)
        {
            float r = src.R[p], g = src.G[p], b = src.B[p], a = 1;
            if (outside[p] || band[p])
            {
                a = (float)Math.Clamp((1 - r) / (1 - rb), 0, 1);
                if (a < 0.04f) a = 0;
                if (a > 0.97f) a = 1;
                if (a > 0)
                {
                    r = Math.Clamp((r - (1 - a)) / a, 0, 1);
                    g = Math.Clamp((g - (1 - a)) / a, 0, 1);
                    b = Math.Clamp((b - (1 - a)) / a, 0, 1);
                }
            }
            o.A[p] = a; o.R[p] = r * a; o.G[p] = g * a; o.B[p] = b * a;   // vormultipliziert
        }
        return o;
    }

    static Img CropSquare(Img img, float fill)
    {
        int x0 = img.W, y0 = img.H, x1 = 0, y1 = 0;
        for (int y = 0; y < img.H; y++)
            for (int x = 0; x < img.W; x++)
                if (img.A[y * img.W + x] > 0.01f) { x0 = Math.Min(x0, x); x1 = Math.Max(x1, x); y0 = Math.Min(y0, y); y1 = Math.Max(y1, y); }
        int bw = x1 - x0 + 1, bh = y1 - y0 + 1;
        Console.WriteLine($"Symbol im Bild: x {x0}-{x1}, y {y0}-{y1} ({bw}x{bh})");
        int side = (int)Math.Ceiling(Math.Max(bw, bh) / fill);
        var o = new Img(side, side);
        int ox = (side - bw) / 2 - x0, oy = (side - bh) / 2 - y0;
        for (int y = y0; y <= y1; y++)
            for (int x = x0; x <= x1; x++)
            {
                int s = y * img.W + x, d = (y + oy) * side + x + ox;
                o.R[d] = img.R[s]; o.G[d] = img.G[s]; o.B[d] = img.B[s]; o.A[d] = img.A[s];
            }
        return o;
    }

    // Lanczos-3, getrennt nach Richtung, auf vormultiplizierten Werten
    static Img Resize(Img img, int nw, int nh) => ResizeV(ResizeH(img, nw), nh);

    static double Lanczos(double x)
    {
        x = Math.Abs(x);
        if (x < 1e-9) return 1;
        if (x >= 3) return 0;
        double px = Math.PI * x;
        return 3 * Math.Sin(px) * Math.Sin(px / 3) / (px * px);
    }

    static (int start, double[] weights)[] Weights(int srcLen, int dstLen)
    {
        double scale = (double)dstLen / srcLen, support = scale < 1 ? 3 / scale : 3, f = Math.Min(scale, 1);
        var result = new (int, double[])[dstLen];
        for (int i = 0; i < dstLen; i++)
        {
            double center = (i + 0.5) / scale - 0.5;
            int start = (int)Math.Floor(center - support), end = (int)Math.Ceiling(center + support);
            var ws = new double[end - start + 1]; double sum = 0;
            for (int j = start; j <= end; j++) { ws[j - start] = Lanczos((j - center) * f); sum += ws[j - start]; }
            for (int k = 0; k < ws.Length; k++) ws[k] /= sum;
            result[i] = (start, ws);
        }
        return result;
    }

    static Img ResizeH(Img img, int nw)
    {
        var o = new Img(nw, img.H); var ws = Weights(img.W, nw);
        Parallel.For(0, img.H, y =>
        {
            for (int x = 0; x < nw; x++)
            {
                var (start, w) = ws[x]; double r = 0, g = 0, b = 0, a = 0;
                for (int k = 0; k < w.Length; k++)
                {
                    int sx = Math.Clamp(start + k, 0, img.W - 1), p = y * img.W + sx;
                    r += img.R[p] * w[k]; g += img.G[p] * w[k]; b += img.B[p] * w[k]; a += img.A[p] * w[k];
                }
                int d = y * nw + x;
                o.R[d] = (float)r; o.G[d] = (float)g; o.B[d] = (float)b; o.A[d] = (float)a;
            }
        });
        return o.Clamp();
    }

    static Img ResizeV(Img img, int nh)
    {
        var o = new Img(img.W, nh); var ws = Weights(img.H, nh);
        Parallel.For(0, nh, y =>
        {
            var (start, w) = ws[y];
            for (int x = 0; x < img.W; x++)
            {
                double r = 0, g = 0, b = 0, a = 0;
                for (int k = 0; k < w.Length; k++)
                {
                    int sy = Math.Clamp(start + k, 0, img.H - 1), p = sy * img.W + x;
                    r += img.R[p] * w[k]; g += img.G[p] * w[k]; b += img.B[p] * w[k]; a += img.A[p] * w[k];
                }
                int d = y * img.W + x;
                o.R[d] = (float)r; o.G[d] = (float)g; o.B[d] = (float)b; o.A[d] = (float)a;
            }
        });
        return o.Clamp();
    }

    // Unscharf maskieren (Radius etwa 1 px) – macht Konturen in 16–24 px deutlicher. Farben werden ohne Alpha geschärft
    // (Unschärfe alphagewichtet), damit an der Außenkante keine fremden Farbsäume entstehen; Alpha nur leicht.
    static Img Sharpen(Img img, float amount)
    {
        int w = img.W, h = img.H; var o = new Img(w, h);
        float[] k = [0.25f, 0.5f, 0.25f];
        for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                int p = y * w + x;
                float br = 0, bg = 0, bb = 0, ba = 0;
                for (int dy = -1; dy <= 1; dy++)
                    for (int dx = -1; dx <= 1; dx++)
                    {
                        int q = Math.Clamp(y + dy, 0, h - 1) * w + Math.Clamp(x + dx, 0, w - 1);
                        float kw = k[dx + 1] * k[dy + 1];
                        br += img.R[q] * kw; bg += img.G[q] * kw; bb += img.B[q] * kw; ba += img.A[q] * kw;
                    }
                float a = img.A[p];
                float na = Math.Clamp(a + amount * 0.4f * (a - ba), 0, 1);
                if (a <= 0 || na <= 0) { o.A[p] = 0; continue; }
                // Farben ohne Alpha: Pixel und alphagewichtete Umgebung
                float r = img.R[p] / a, g = img.G[p] / a, b = img.B[p] / a;
                float mr = ba > 0 ? br / ba : r, mg = ba > 0 ? bg / ba : g, mb = ba > 0 ? bb / ba : b;
                r = Math.Clamp(r + amount * (r - mr), 0, 1); g = Math.Clamp(g + amount * (g - mg), 0, 1); b = Math.Clamp(b + amount * (b - mb), 0, 1);
                o.A[p] = na; o.R[p] = r * na; o.G[p] = g * na; o.B[p] = b * na;
            }
        return o.Clamp();
    }

    // ICO: Einträge bis 128 px als 32-Bit-BMP (mit AND-Maske), 256 px als PNG
    static void WriteIco(string path, List<Img> images)
    {
        var data = images.Select(i => i.W >= 256 ? i.PngBytes() : i.DibBytes()).ToList();
        using var fs = File.Create(path);
        using var bw = new BinaryWriter(fs);
        bw.Write((short)0); bw.Write((short)1); bw.Write((short)images.Count);
        int offset = 6 + 16 * images.Count;
        for (int i = 0; i < images.Count; i++)
        {
            bw.Write((byte)(images[i].W >= 256 ? 0 : images[i].W));
            bw.Write((byte)(images[i].H >= 256 ? 0 : images[i].H));
            bw.Write((byte)0); bw.Write((byte)0);
            bw.Write((short)1); bw.Write((short)32);
            bw.Write(data[i].Length); bw.Write(offset);
            offset += data[i].Length;
        }
        foreach (var d in data) bw.Write(d);
    }

    // ---------------- Vorschau ----------------
    static void Preview(Dictionary<int, Img> plain, Dictionary<int, Img> final, string path)
    {
        const int zoom = 8, W = 1560, H = 1500;
        var dv = new DrawingVisual();
        using (var dc = dv.RenderOpen())
        {
            dc.DrawRectangle(Brushes.White, null, new Rect(0, 0, W, H / 2));
            dc.DrawRectangle(new SolidColorBrush(Color.FromRgb(0x20, 0x20, 0x20)), null, new Rect(0, H / 2, W, H / 2));
            int[] small = [16, 20, 24, 32];
            for (int half = 0; half < 2; half++)
            {
                var fg = half == 0 ? Brushes.Black : Brushes.White;
                double top = half * H / 2.0;
                Text(dc, half == 0 ? "Heller Hintergrund" : "Dunkler Hintergrund", 20, top + 12, 22, fg, true);
                double x = 20;
                foreach (var s in small)
                {
                    Text(dc, $"{s} px", x, top + 50, 18, fg, true);
                    Text(dc, "ohne Nachschärfen", x, top + 74, 14, fg, false);
                    dc.DrawImage(plain[s].Nearest(zoom).ToBitmap(), new Rect(x, top + 96, s * zoom, s * zoom));
                    if (s <= 24)
                    {
                        Text(dc, "mit Nachschärfen (im ICO)", x, top + 104 + s * zoom, 14, fg, false);
                        dc.DrawImage(final[s].Nearest(zoom).ToBitmap(), new Rect(x, top + 126 + s * zoom, s * zoom, s * zoom));
                    }
                    x += s * zoom + 40;
                }
                // Originalgröße aller Stufen
                double y = top + H / 2.0 - 175; x = 20;
                Text(dc, "Originalgröße:", x, y - 30, 16, fg, true);
                foreach (var s in final.Keys.Where(k => k <= 128))
                {
                    dc.DrawImage(final[s].ToBitmap(), new Rect(x, y + (128 - s), s, s));
                    Text(dc, s.ToString(), x, y + 132, 12, fg, false);
                    x += s + 24;
                }
            }
        }
        Render(dv, W, H, path);
    }

    static void SocialPreview(Img square, string path)
    {
        const int W = 1280, H = 640;
        var dv = new DrawingVisual();
        using (var dc = dv.RenderOpen())
        {
            var bg = new LinearGradientBrush(Color.FromRgb(0xF7, 0xFB, 0xFF), Color.FromRgb(0xD6, 0xE8, 0xFA), 30);
            dc.DrawRectangle(bg, null, new Rect(0, 0, W, H));
            dc.DrawImage(Resize(square, 380, 380).ToBitmap(), new Rect(90, 130, 380, 380));
            var dark = new SolidColorBrush(Color.FromRgb(0x0B, 0x3A, 0x6E));
            var mid = new SolidColorBrush(Color.FromRgb(0x2B, 0x4A, 0x6B));
            Text(dc, "Isolarium", 530, 175, 112, dark, true);
            Text(dc, "Hyper-V and Windows Sandbox made easy", 536, 330, 34, mid, false);
            Text(dc, "VMs · checkpoints · sandbox profiles · system images", 536, 384, 26, mid, false);
            Text(dc, "Windows 11 · open source (Apache 2.0)", 536, 424, 26, mid, false);
        }
        Render(dv, W, H, path);
    }

    static void Text(DrawingContext dc, string s, double x, double y, double size, Brush b, bool bold)
    {
        var tf = new Typeface(new FontFamily("Segoe UI"), FontStyles.Normal, bold ? FontWeights.SemiBold : FontWeights.Normal, FontStretches.Normal);
        dc.DrawText(new FormattedText(s, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, tf, size, b, 1.0), new Point(x, y));
    }

    static void Render(Visual v, int w, int h, string path)
    {
        var rtb = new RenderTargetBitmap(w, h, 96, 96, PixelFormats.Pbgra32);
        rtb.Render(v);
        var enc = new PngBitmapEncoder(); enc.Frames.Add(BitmapFrame.Create(rtb));
        using var fs = File.Create(path); enc.Save(fs);
        Console.WriteLine("Bild: " + path);
    }
}

/// <summary>Bild mit vormultiplizierten Kanälen 0..1.</summary>
sealed class Img(int w, int h)
{
    public int W = w, H = h;
    public float[] R = new float[w * h], G = new float[w * h], B = new float[w * h], A = new float[w * h];

    public static Img Load(string path)
    {
        using var fs = File.OpenRead(path);
        var frame = BitmapDecoder.Create(fs, BitmapCreateOptions.PreservePixelFormat, BitmapCacheOption.OnLoad).Frames[0];
        var bgra = new FormatConvertedBitmap(frame, PixelFormats.Bgra32, null, 0);
        int w = bgra.PixelWidth, h = bgra.PixelHeight;
        var px = new byte[w * h * 4]; bgra.CopyPixels(px, w * 4, 0);
        var img = new Img(w, h);
        for (int i = 0; i < w * h; i++)
        {
            float a = px[i * 4 + 3] / 255f;
            img.B[i] = px[i * 4] / 255f * a; img.G[i] = px[i * 4 + 1] / 255f * a; img.R[i] = px[i * 4 + 2] / 255f * a; img.A[i] = a;
        }
        return img;
    }

    public Img Clamp()
    {
        for (int i = 0; i < A.Length; i++)
        {
            A[i] = Math.Clamp(A[i], 0, 1);
            R[i] = Math.Clamp(R[i], 0, A[i]); G[i] = Math.Clamp(G[i], 0, A[i]); B[i] = Math.Clamp(B[i], 0, A[i]);
        }
        return this;
    }

    public Img Nearest(int f)
    {
        var o = new Img(W * f, H * f);
        for (int y = 0; y < o.H; y++)
            for (int x = 0; x < o.W; x++)
            {
                int s = (y / f) * W + x / f, d = y * o.W + x;
                o.R[d] = R[s]; o.G[d] = G[s]; o.B[d] = B[s]; o.A[d] = A[s];
            }
        return o;
    }

    /// <summary>BGRA, nicht vormultipliziert, von oben nach unten.</summary>
    /// <remarks>
    /// Randpixel (Deckkraft unter 50 %) und durchsichtige Pixel bekommen die Farbe ihrer deckenden Nachbarn
    /// („Farbe ausbluten lassen“). Sonst wären sie fast schwarz und zeigen sich als dunkler Saum, wenn ein Programm
    /// den Alphakanal grob behandelt (GDI ohne Alpha, Skalierung ohne Vormultiplikation).
    /// </remarks>
    public byte[] Bgra()
    {
        int n = W * H;
        var r = new float[n]; var g = new float[n]; var b = new float[n]; var known = new bool[n];
        for (int i = 0; i < n; i++)
            if (A[i] >= 0.5f) { r[i] = R[i] / A[i]; g[i] = G[i] / A[i]; b[i] = B[i] / A[i]; known[i] = true; }
        for (int pass = 0; pass < 8; pass++)
        {
            var next = (bool[])known.Clone();
            for (int y = 0; y < H; y++)
                for (int x = 0; x < W; x++)
                {
                    int p = y * W + x; if (known[p]) continue;
                    float sr = 0, sg = 0, sb = 0; int c = 0;
                    for (int dy = -1; dy <= 1; dy++)
                        for (int dx = -1; dx <= 1; dx++)
                        {
                            int xx = x + dx, yy = y + dy;
                            if (xx < 0 || yy < 0 || xx >= W || yy >= H) continue;
                            int q = yy * W + xx; if (!known[q]) continue;
                            sr += r[q]; sg += g[q]; sb += b[q]; c++;
                        }
                    if (c > 0) { r[p] = sr / c; g[p] = sg / c; b[p] = sb / c; next[p] = true; }
                }
            known = next;
        }
        var px = new byte[n * 4];
        for (int i = 0; i < n; i++)
        {
            byte Ch(float v) => (byte)Math.Round(Math.Clamp(v, 0, 1) * 255);
            px[i * 4] = Ch(b[i]); px[i * 4 + 1] = Ch(g[i]); px[i * 4 + 2] = Ch(r[i]); px[i * 4 + 3] = (byte)Math.Round(A[i] * 255);
        }
        return px;
    }

    public BitmapSource ToBitmap()
    {
        var bmp = BitmapSource.Create(W, H, 96, 96, PixelFormats.Bgra32, null, Bgra(), W * 4);
        bmp.Freeze();
        return bmp;
    }

    public byte[] PngBytes()
    {
        var enc = new PngBitmapEncoder(); enc.Frames.Add(BitmapFrame.Create(ToBitmap()));
        using var ms = new MemoryStream(); enc.Save(ms); return ms.ToArray();
    }

    public void SavePng(string path) { File.WriteAllBytes(path, PngBytes()); Console.WriteLine($"PNG: {path} ({W}x{H})"); }

    /// <summary>ICO-Eintrag als DIB: BITMAPINFOHEADER, 32-Bit-Zeilen von unten, danach 1-Bit-AND-Maske.</summary>
    public byte[] DibBytes()
    {
        var px = Bgra();
        int maskStride = ((W + 31) / 32) * 4;
        using var ms = new MemoryStream(); using var bw = new BinaryWriter(ms);
        bw.Write(40); bw.Write(W); bw.Write(H * 2); bw.Write((short)1); bw.Write((short)32);
        bw.Write(0); bw.Write(W * H * 4 + maskStride * H); bw.Write(0); bw.Write(0); bw.Write(0); bw.Write(0);
        for (int y = H - 1; y >= 0; y--) bw.Write(px, y * W * 4, W * 4);
        for (int y = H - 1; y >= 0; y--)
        {
            var row = new byte[maskStride];
            for (int x = 0; x < W; x++)
                if (px[(y * W + x) * 4 + 3] < 128) row[x / 8] |= (byte)(0x80 >> (x % 8));
            bw.Write(row);
        }
        return ms.ToArray();
    }
}
