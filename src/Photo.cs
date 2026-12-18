using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace DrawPhoto
{
    internal sealed class PhotoException : IOException
    {
        internal readonly string Key, Folder;
        internal PhotoException(string key, string folder = null) : base(key)
        {
            Key = key;
            Folder = folder;
        }
    }

    internal sealed class Photo
    {
        internal const int Side = 240;
        internal const int Parts = 16;
        private const int PartLength = 14400;
        private readonly string data;
        internal readonly string Code;
        internal readonly BitmapSource Preview;

        private Photo(byte[] rgb)
        {
            Preview = BitmapSource.Create(Side, Side, 96, 96, PixelFormats.Rgb24,
                                          null, rgb, Side * 3);
            Preview.Freeze();
            // 240 RGB pixels per row are divisible by 3. A single Base64 pass
            // is identical to concatenating the 240 encoded rows without padding.
            data = Convert.ToBase64String(rgb);
            uint a = 1, b = 0;
            foreach (char c in data)
            {
                a = (a + c) % 65521;
                b = (b + a) % 65521;
            }
            Code = ((b << 16) | a).ToString("X8");
        }

        internal static Photo Load(string path)
        {
            using (var stream = File.OpenRead(path))
            {
                if (stream.Length > 200 * 1024 * 1024)
                    throw new PhotoException("TooLarge");
                int orientation = 1;
                BitmapSource source;
                if (Path.GetExtension(path).Equals(".tga", StringComparison.OrdinalIgnoreCase))
                {
                    source = ReadTga(stream);
                }
                else
                {
                    var decoder = BitmapDecoder.Create(stream, BitmapCreateOptions.PreservePixelFormat,
                                                        BitmapCacheOption.OnDemand);
                    var frame = decoder.Frames[0];
                    CheckSize(frame.PixelWidth, frame.PixelHeight);
                    if (decoder is JpegBitmapDecoder)
                    {
                        var meta = frame.Metadata as BitmapMetadata;
                        if (meta != null)
                        {
                            var tag = meta.GetQuery("/app1/ifd/{ushort=274}");
                            if (tag is ushort) orientation = (ushort)tag;
                        }
                    }
                    source = frame;
                }
                // Resize premultiplied colors, then composite on white.
                var pixels = new FormatConvertedBitmap(source, PixelFormats.Pbgra32, null, 0);
                var resized = new TransformedBitmap(pixels,
                    new ScaleTransform((double)Side / pixels.PixelWidth, (double)Side / pixels.PixelHeight));
                if (resized.PixelWidth != Side || resized.PixelHeight != Side)
                    throw new PhotoException("ResizeError");
                var bgra = new byte[Side * Side * 4];
                resized.CopyPixels(bgra, Side * 4, 0);
                var rgb = new byte[Side * Side * 3];
                for (int y = 0; y < Side; y++)
                for (int x = 0; x < Side; x++)
                {
                    int u = x, v = y;
                    if (orientation >= 5 && orientation <= 8) { u = y; v = x; }
                    if (orientation == 2 || orientation == 3 || orientation == 6 || orientation == 7)
                        u = Side - 1 - u;
                    if (orientation == 3 || orientation == 4 || orientation == 7 || orientation == 8)
                        v = Side - 1 - v;
                    int i = 4 * (y * Side + x), j = 3 * (v * Side + u);
                    int white = 255 - bgra[i + 3];
                    for (int k = 0; k < 3; k++)
                        rgb[j + k] = (byte)Math.Min(255, bgra[i + 2 - k] + white);
                }
                return new Photo(rgb);
            }
        }

        private static void CheckSize(int width, int height)
        {
            if (width < 1 || height < 1 || (long)width * height > 40000000)
                throw new PhotoException("Dimensions");
        }

        // True-color TGA, raw or RLE, with either horizontal and vertical origin.
        private static BitmapSource ReadTga(Stream stream)
        {
            var reader = new BinaryReader(stream);
            byte[] h = reader.ReadBytes(18);
            if (h.Length != 18 || h[1] != 0 || (h[2] != 2 && h[2] != 10)
                || (h[16] != 24 && h[16] != 32) || (h[17] & 192) != 0)
                throw new PhotoException("TgaFormat");
            int w = h[12] + h[13] * 256, height = h[14] + h[15] * 256;
            CheckSize(w, height);
            stream.Position = 18 + h[0];
            var bytes = new byte[w * height * 4];
            int i = 0;
            while (i < w * height)
            {
                int packet = h[2] == 10 ? reader.ReadByte() : 0;
                int count = (packet & 127) + 1;
                if (i + count > w * height) throw new PhotoException("TgaCorrupt");
                byte b = 0, g = 0, r = 0, a = 255;
                for (int n = 0; n < count; n++, i++)
                {
                    if (n == 0 || packet < 128)
                    {
                        b = reader.ReadByte(); g = reader.ReadByte(); r = reader.ReadByte();
                        if (h[16] == 32)
                        {
                            a = reader.ReadByte();
                            if ((h[17] & 15) == 0) a = 255;
                        }
                    }
                    int x = i % w, y = i / w;
                    if ((h[17] & 16) != 0) x = w - x - 1;
                    if ((h[17] & 32) == 0) y = height - y - 1;
                    int p = 4 * (y * w + x);
                    bytes[p] = b; bytes[p + 1] = g; bytes[p + 2] = r; bytes[p + 3] = a;
                }
            }
            return BitmapSource.Create(w, height, 96, 96, PixelFormats.Bgra32, null, bytes, w * 4);
        }

        internal string Part(int index)
        {
            var text = new StringBuilder(17000);
            text.Append("function PreloadFiles takes nothing returns nothing\r\n    local string data = \"\"\r\n");
            int start = index * PartLength;
            for (int i = start; i < start + PartLength; i += 180)
                text.Append("    set data = data + \"").Append(data, i, 180).Append("\"\r\n");
            return text.Append("    call BlzSetAbilityTooltip(1097690227, data, 0)\r\nendfunction\r\n").ToString();
        }

        internal static string GameFolder(string documents)
        {
            if (String.IsNullOrWhiteSpace(documents) || !Path.IsPathRooted(documents))
                throw new PhotoException("NoDocuments");
            return Path.Combine(documents, "Warcraft III", "CustomMapData", "DrawContest");
        }

        internal string Save(string documents)
        {
            string root = GameFolder(documents);
            string folder = Path.Combine(root, Code);
            if (Directory.Exists(folder))
            {
                // Adler-32 is a checksum, not a unique ID. Never overwrite a
                // different photo or silently reuse modified preload files.
                for (int i = 0; i < Parts; i++)
                {
                    string file = Path.Combine(folder, (i + 1) + ".pld");
                    byte[] expected = Encoding.ASCII.GetBytes(Part(i));
                    if (!File.Exists(file) || new FileInfo(file).Length != expected.Length ||
                        !File.ReadAllBytes(file).SequenceEqual(expected))
                        throw new PhotoException("Conflict", folder);
                }
                return folder;
            }
            // Publish only after all sixteen files have been written.
            // Keep staging paths close in length to the final eight-digit folder.
            string staging = Path.Combine(root, Path.GetRandomFileName());
            Directory.CreateDirectory(staging);
            try
            {
                for (int i = 0; i < Parts; i++)
                    File.WriteAllText(Path.Combine(staging, (i + 1) + ".pld"), Part(i), Encoding.ASCII);
                Directory.Move(staging, folder);
                return folder;
            }
            finally
            {
                if (Directory.Exists(staging))
                {
                    for (int i = 1; i <= Parts; i++) File.Delete(Path.Combine(staging, i + ".pld"));
                    Directory.Delete(staging);
                }
            }
        }
    }
}
