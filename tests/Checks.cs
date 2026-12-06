using System;
using System.Drawing;
using System.Drawing.Imaging;

static class Checks
{
    static void Require(bool ok, string detail) { if (!ok) throw new Exception(detail); }
    static void Main()
    {
        using (var b = new Bitmap(880, 320, PixelFormat.Format32bppRgb))
        using (var g = Graphics.FromImage(b))
        {
            g.Clear(Color.Gray);
            int hint = 114;
            Reading r;
            Require(Recognition.Read(b, 1440, Training.None, ref hint, out r) == Training.None, "Leerlauf");
            g.FillRectangle(Brushes.Black, 40, 84, 750, 58);
            int x = 420;
            int[] widths = {38, 38, 64, 38, 38};
            Color[] colors = {Color.FromArgb(195,128,48), Color.FromArgb(215,176,77), Color.FromArgb(255,244,197),
                              Color.FromArgb(215,176,77), Color.FromArgb(195,128,48)};
            for (int i = 0; i < widths.Length; i++) {
                using (var brush = new SolidBrush(colors[i])) g.FillRectangle(brush, x, 94, widths[i], 36);
                x += widths[i];
            }
            using (var needle = new SolidBrush(Color.FromArgb(253,245,219))) g.FillRectangle(needle, 274, 84, 7, 58);
            Require(Recognition.Read(b, 1440, Training.None, ref hint, out r) == Training.Gains, "Gains");
            Require(Recognition.Read(b, 1440, Training.Treadmill, ref hint, out r) == Training.None, "Manuell Laufband");
            g.Clear(Color.FromArgb(210,179,139));
            using (var dark = new SolidBrush(Color.FromArgb(64,49,32))) g.FillRectangle(dark, 180, 90, 460, 36);
            using (var red = new SolidBrush(Color.FromArgb(198,53,28))) g.FillRectangle(red, 390, 87, 6, 43);
            Require(Recognition.Read(b, 1440, Training.None, ref hint, out r) == Training.Treadmill, "Laufband");
        }
        var timing = new Timing();
        var sample = new Reading {Center=500, Width=48, EdgeRed=200};
        int hits = 0;
        for (int n=0; n<36; n++) {
            double ms = n * 8.33;
            sample.Needle = (int)Math.Round(500 + (ms - 140) * 2.7);
            double due = timing.Deadline(sample, ms, ms);
            if (!double.IsInfinity(due)) { hits++; timing.Sent(sample, due); }
        }
        Require(hits == 1, "Ein Klick pro Durchlauf");
        using (var frame = new Bitmap(900,506))
        using (var g = Graphics.FromImage(frame)) {
            IntroArt.Paint(g, frame.Size, 0);
            var first = frame.GetPixel(300,360);
            IntroArt.Paint(g, frame.Size, 3200);
            Require(first != frame.GetPixel(300,360) || frame.GetPixel(32,320) != first, "Startfilm");
        }
        Console.WriteLine("OK: Leerlauf, Gains, Laufband, manuelle Auswahl, Timing und Startfilm.");
    }
}
