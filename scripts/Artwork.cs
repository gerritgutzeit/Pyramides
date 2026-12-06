using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;

// Build-time artwork export. The player and the web film share IntroArt.Paint.
static class Artwork
{
    static void WriteIcon(string file)
    {
        var images = new List<byte[]>();
        int[] sizes = { 16, 24, 32, 48, 64, 128, 256 };
        foreach (int side in sizes)
        {
            using (var large = new Bitmap(512, 512))
            using (var g = Graphics.FromImage(large))
            {
                g.Clear(Identity.Lime);
                Identity.Draw(g, Identity.Mark, Identity.Ink, 48, 88, 416);
                using (var small = new Bitmap(side, side))
                using (var down = Graphics.FromImage(small))
                using (var data = new MemoryStream())
                {
                    down.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    down.DrawImage(large, 0, 0, side, side);
                    small.Save(data, ImageFormat.Png);
                    images.Add(data.ToArray());
                }
            }
        }
        using (var writer = new BinaryWriter(File.Create(file)))
        {
            writer.Write((ushort)0); writer.Write((ushort)1); writer.Write((ushort)sizes.Length);
            int offset = 6 + 16 * sizes.Length;
            for (int i = 0; i < sizes.Length; i++)
            {
                byte side = (byte)(sizes[i] % 256);
                writer.Write(side); writer.Write(side); writer.Write((ushort)0);
                writer.Write((ushort)1); writer.Write((ushort)32);
                writer.Write(images[i].Length); writer.Write(offset); offset += images[i].Length;
            }
            foreach (var image in images) writer.Write(image);
        }
    }

    static void Main(string[] args)
    {
        WriteIcon(args[0]);
        if (args.Length != 2) return;
        Directory.CreateDirectory(args[1]);
        using (var bitmap = new Bitmap(IntroArt.Width, IntroArt.Height, PixelFormat.Format24bppRgb))
        using (var g = Graphics.FromImage(bitmap))
        {
            for (int i = 0; i < IntroArt.Duration * 30 / 1000; i++)
            {
                IntroArt.Paint(g, bitmap.Size, i * 1000.0 / 30);
                bitmap.Save(Path.Combine(args[1], i.ToString("000") + ".png"), ImageFormat.Png);
            }
        }
    }
}
