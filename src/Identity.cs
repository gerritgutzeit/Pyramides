using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Xml;

internal static class Identity
{
    internal static readonly Color Ink = ColorTranslator.FromHtml("#161319");
    internal static readonly Color Paper = ColorTranslator.FromHtml("#F5F1E8");
    internal static readonly Color Lime = ColorTranslator.FromHtml("#D1F553");
    internal static readonly Color Lilac = ColorTranslator.FromHtml("#B6A1FF");
    internal static readonly Color Ember = ColorTranslator.FromHtml("#FF895D");

    internal static readonly GraphicsPath Mark = ReadOutline("mark");
    internal static readonly GraphicsPath Word = ReadOutline("wordmark");
    internal static readonly Image Prism = ReadImage();

    static Stream Resource(string name)
    {
        var stream = typeof(Identity).Assembly.GetManifestResourceStream("PYRAMIDES." + name);
        if (stream == null) throw new InvalidDataException("Fehlende Markenressource: " + name);
        return stream;
    }

    static Image ReadImage()
    {
        using (var stream = Resource("prisma"))
        using (var decoded = Image.FromStream(stream)) return new Bitmap(decoded);
    }

    // The two SVG masters deliberately use only absolute M/L/C/Z and x translation.
    // Read the same outlines that the site serves, including the cut through the I.
    static GraphicsPath ReadOutline(string name)
    {
        var doc = new XmlDocument { XmlResolver = null };
        using (var stream = Resource(name)) doc.Load(stream);
        var outline = new GraphicsPath(FillMode.Alternate);
        foreach (XmlElement shape in doc.GetElementsByTagName("path"))
        {
            string transform = shape.GetAttribute("transform");
            float dx = transform.Length == 0 ? 0 : float.Parse(transform.Split('(', ' ')[1], CultureInfo.InvariantCulture);
            var tokens = shape.GetAttribute("d").Split(new[] {' ', '\r', '\n', '\t'}, StringSplitOptions.RemoveEmptyEntries);
            int i = 0;
            PointF current = PointF.Empty;
            Func<PointF> point = delegate {
                return new PointF(dx + float.Parse(tokens[i++], CultureInfo.InvariantCulture),
                                       float.Parse(tokens[i++], CultureInfo.InvariantCulture));
            };
            while (i < tokens.Length)
            {
                string command = tokens[i++];
                if (command == "M") { outline.StartFigure(); current = point(); }
                else if (command == "L") { var end = point(); outline.AddLine(current, end); current = end; }
                else if (command == "C") {
                    var first = point(); var second = point(); var end = point();
                    outline.AddBezier(current, first, second, end); current = end;
                }
                else if (command == "Z") outline.CloseFigure();
                else throw new InvalidDataException("Unbekannter SVG-Befehl: " + command);
            }
        }
        return outline;
    }

    internal static void Draw(Graphics g, GraphicsPath path, Color color, float x, float y, float width)
    {
        var state = g.Save();
        g.TranslateTransform(x, y);
        float scale = width / (path == Mark ? 108f : 501f);
        g.ScaleTransform(scale, scale);
        g.SmoothingMode = SmoothingMode.AntiAlias;
        using (var brush = new SolidBrush(color)) g.FillPath(brush, path);
        g.Restore(state);
    }

    internal static void Button(System.Windows.Forms.Button button, bool primary)
    {
        button.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        button.FlatAppearance.BorderColor = primary ? Lime : Color.FromArgb(98, 91, 104);
        button.FlatAppearance.BorderSize = 1;
        button.BackColor = primary ? Lime : Ink;
        button.ForeColor = primary ? Ink : Paper;
        button.UseVisualStyleBackColor = false;
    }
}

sealed class BrandHeader : System.Windows.Forms.Control
{
    public BrandHeader() { DoubleBuffered = true; AccessibleName = "PYRAMIDES"; }
    protected override void OnPaint(System.Windows.Forms.PaintEventArgs e)
    {
        var g = e.Graphics;
        g.Clear(Identity.Ink);
        g.ScaleTransform(Width / 500f, Height / 106f);
        g.DrawImage(Identity.Prism, 309, -14, 200, 133);
        Identity.Draw(g, Identity.Mark, Identity.Lime, 18, 30, 45);
        Identity.Draw(g, Identity.Word, Identity.Paper, 76, 36, 216);
        using (var pen = new Pen(Color.FromArgb(74, 67, 79))) g.DrawLine(pen, 18, 104, 482, 104);
    }
}
