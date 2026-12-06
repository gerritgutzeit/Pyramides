using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Windows.Forms;

internal static class IntroArt
{
    internal const int Width = 900, Height = 506, Duration = 3600;
    internal static float Ease(float t)
    {
        t = Math.Max(0, Math.Min(1, t));
        return t * t * (3 - 2 * t);
    }
    static int Alpha(float value) { return (int)(255 * Math.Max(0, Math.Min(1, value))); }

    internal static void Paint(Graphics g, Size size, double milliseconds)
    {
        float t = (float)milliseconds / 1000;
        var state = g.Save();
        g.Clear(Identity.Ink);
        g.ScaleTransform(size.Width / (float)Width, size.Height / (float)Height);
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.InterpolationMode = InterpolationMode.HighQualityBilinear;

        // A horizontal slit follows the timing needle. The slices settle into
        // a single photograph before the lettering is exposed.
        float camera = Ease((t - .25f) / 2.8f);
        float w = 736 - 70 * camera;
        float photoX = 567 - w / 2, photoY = 215 - w / 3;
        for (int i = 0; i < 12; i++)
        {
            float open = Ease((t - .29f - i * .042f) / .77f);
            if (open <= 0) continue;
            var clip = g.Save();
            float y = i * 36;
            g.SetClip(new RectangleF(0, y, Width, 36 * open + 0.6f));
            g.DrawImage(Identity.Prism, photoX + (1 - open) * (i % 2 == 0 ? 112 : -92), photoY, w, w * 2 / 3);
            g.Restore(clip);
        }
        using (var shade = new LinearGradientBrush(new RectangleF(photoX - 1, 0, 210, 1),
                   Identity.Ink, Color.FromArgb(0, Identity.Ink), 0f))
            g.FillRectangle(shade, photoX - 1, 0, 210, 432);
        using (var shade = new LinearGradientBrush(new Rectangle(0, 308, Width, 127),
                   Color.FromArgb(0, Identity.Ink), Identity.Ink, 90f))
            g.FillRectangle(shade, 0, 308, Width, 127);

        float lockIn = Ease((t - .46f) / 1.06f);
        float x = 413 - 379 * lockIn, yMark = 198 - 170 * lockIn;
        Identity.Draw(g, Identity.Mark, Identity.Lime, x, yMark, 74 - 36 * lockIn);
        float orbit = 1 - Ease((t - .46f) / .82f);
        using (var pen = new Pen(Color.FromArgb(Alpha(orbit * .76f), Identity.Lilac), 1.5f))
        {
            for (int j = 0; j < 3; j++)
            {
                float radius = 65 + 19 * j + 24 * Ease(t * 2);
                g.DrawArc(pen, 450 - radius, 229 - radius, radius * 2, radius * 2,
                          -130 + (float)(t * (78 + j * 20)), 72 + 28 * j);
            }
        }
        float scan = Ease((t - .16f) / 1.02f);
        using (var pen = new Pen(Color.FromArgb(Alpha((1 - scan) * .8f), Identity.Lime), 1))
            g.DrawLine(pen, 0, 492 - 465 * scan, Width, 492 - 465 * scan);
        float reveal = Ease((t - 1.10f) / .95f);
        var revealState = g.Save();
        g.SetClip(new RectangleF(30, 315, (Width - 60) * reveal, 125));
        Identity.Draw(g, Identity.Word, Identity.Paper, 32, 317 + (1 - reveal) * 38, 834);
        g.Restore(revealState);

        float caption = Ease((t - 1.86f) / .62f);
        using (var font = new Font("Segoe UI", 13, FontStyle.Regular, GraphicsUnit.Pixel))
        using (var mono = new Font("Consolas", 13, FontStyle.Regular, GraphicsUnit.Pixel))
        using (var paper = new SolidBrush(Color.FromArgb(Alpha(caption), Identity.Paper)))
        using (var lime = new SolidBrush(Color.FromArgb(Alpha(caption), Identity.Lime)))
        {
            g.DrawString("TRAININGSASSISTENZ", mono, lime, 80, 36);
            g.DrawString("How They Built the Pyramids", font, paper, 32, 455);
            g.DrawString("Esc  /  Überspringen", mono, paper, 712, 455);
        }
        using (var pen = new Pen(Color.FromArgb(75, Identity.Paper)))
            g.DrawLine(pen, 33, 440, 867, 440);
        using (var pen = new Pen(Identity.Lime, 2))
            g.DrawLine(pen, 33, 440, 33 + 834 * Ease(t / 3.42f), 440);
        g.Restore(state);
    }
}

sealed class Intro : Form
{
    readonly Timer timer = new Timer { Interval = 16 };
    readonly Stopwatch clock = new Stopwatch();
    [DllImport("user32.dll")] static extern bool SystemParametersInfo(uint action, uint param, out int value, uint flags);
    internal static bool MotionAllowed()
    {
        int animations;
        return !SystemInformation.HighContrast && SystemParametersInfo(0x1042, 0, out animations, 0) && animations != 0;
    }

    internal Intro()
    {
        Text = "PYRAMIDES";
        AccessibleName = "PYRAMIDES Startanimation. Escape überspringt das Intro.";
        FormBorderStyle = FormBorderStyle.None;
        StartPosition = FormStartPosition.CenterScreen;
        AutoScaleMode = AutoScaleMode.None;
        var area = Screen.FromPoint(Cursor.Position).WorkingArea;
        float scale = Math.Min(1, Math.Min(area.Width / 980f, area.Height / 570f));
        ClientSize = new Size((int)(IntroArt.Width * scale), (int)(IntroArt.Height * scale));
        BackColor = Identity.Ink;
        DoubleBuffered = true;
        KeyPreview = true;
        KeyDown += delegate(object sender, KeyEventArgs e) {
            if (e.KeyCode == Keys.Escape || e.KeyCode == Keys.Space || e.KeyCode == Keys.Enter) Close();
        };
        MouseClick += delegate { Close(); };
        Shown += delegate { clock.Start(); timer.Start(); };
        timer.Tick += delegate { if (clock.ElapsedMilliseconds >= IntroArt.Duration) Close(); else Invalidate(); };
    }
    protected override void OnPaint(PaintEventArgs e) { IntroArt.Paint(e.Graphics, ClientSize, clock.Elapsed.TotalMilliseconds); }
    protected override void Dispose(bool disposing) { if (disposing) timer.Dispose(); base.Dispose(disposing); }
}
