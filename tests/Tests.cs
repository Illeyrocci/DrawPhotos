using System;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Threading;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace DrawPhoto
{
    internal static class Tests
    {
        private static void Check(bool value, string message)
        {
            if (!value) throw new Exception(message);
        }

        private static byte[] Pattern()
        {
            byte[] bytes = new byte[18 + 240 * 240 * 3];
            bytes[2] = 2; bytes[12] = bytes[14] = 240;
            bytes[16] = 24; bytes[17] = 32;
            for (int i = 0; i < 57600; i++)
            {
                bytes[18 + i * 3] = (byte)(i * 37);
                bytes[19 + i * 3] = (byte)(i / 240);
                bytes[20 + i * 3] = (byte)(i % 240);
            }
            return bytes;
        }

        private static void TestFiles(string temp)
        {
            string input = Path.Combine(temp, "Картинка с пробелами.tga");
            File.WriteAllBytes(input, Pattern());
            Photo photo = Photo.Load(input);
            // Known answer from the original DrawPhoto encoder, including CRLF.
            Check(photo.Code == "7D3FE4BF", "wrong Adler-32");
            string directory = photo.Save(temp);
            Check(directory == Path.Combine(temp, "Warcraft III", "CustomMapData", "DrawContest", photo.Code),
                "unexpected installation directory");
            Check(Directory.GetFiles(directory).Length == 16, "part count");
            var bytes = Enumerable.Range(1, 16).SelectMany(i =>
                File.ReadAllBytes(Path.Combine(directory, i + ".pld"))).ToArray();
            using (var hash = SHA256.Create())
                Check(BitConverter.ToString(hash.ComputeHash(bytes)).Replace("-", "").ToLowerInvariant()
                    == "fc0a78660cbf3fc931b0a4cebf4e1af392efb6cd1326a1b024631871174e6a4b",
                    "payload differs from the game fixture");
            Check(photo.Save(temp) == directory, "identical photo should be reusable");
            string first = Path.Combine(directory, "1.pld");
            File.WriteAllText(first, "changed");
            try { photo.Save(temp); throw new Exception("silent overwrite"); }
            catch (IOException) { Check(File.ReadAllText(first) == "changed", "changed data lost"); }

            byte[] compressed = new byte[18 + 5];
            compressed[2] = 10; compressed[12] = 2; compressed[14] = 3;
            compressed[16] = 32; compressed[17] = 8;
            compressed[18] = 133; compressed[19] = 255;
            File.WriteAllBytes(input, compressed);
            byte[] preview = new byte[240 * 240 * 3];
            Photo.Load(input).Preview.CopyPixels(preview, 720, 0);
            Check(preview.All(b => b == 255), "alpha should be white");
            File.WriteAllBytes(input, compressed.Take(22).ToArray());
            try { Photo.Load(input); throw new Exception("accepted truncated RLE"); }
            catch (EndOfStreamException) { }

            foreach (var encoder in new BitmapEncoder[] {new PngBitmapEncoder(), new JpegBitmapEncoder(), new BmpBitmapEncoder()})
            {
                string path = Path.Combine(temp, encoder.GetType().Name + ".img");
                encoder.Frames.Add(BitmapFrame.Create(photo.Preview));
                using (var file = File.Create(path)) encoder.Save(file);
                var decoded = Photo.Load(path);
                Check(decoded.Preview.PixelWidth == 240 && decoded.Preview.PixelHeight == 240, "preview size");
                if (!(encoder is JpegBitmapEncoder)) Check(decoded.Code == photo.Code, "lossless decode");
            }
        }

        private static void WaitFor(Task task)
        {
            var frame = new DispatcherFrame();
            task.ContinueWith(delegate { frame.Continue = false; }, TaskScheduler.FromCurrentSynchronizationContext());
            Dispatcher.PushFrame(frame);
            task.GetAwaiter().GetResult();
        }

        private static void CheckLanguages(Program program, string documents)
        {
            foreach (var row in Strings.Rows)
                Check(row.Value.Length == 7 && row.Value.All(s => !String.IsNullOrWhiteSpace(s)), row.Key);
            var window = program.Window;
            var folder = (TextBox)window.FindName("Folder");
            var code = (TextBox)window.FindName("Code");
            var choose = (Button)window.FindName("Choose");
            program.SetLanguage("pl");
            Check((string)choose.Content == "Choose photo", "English fallback");
            WaitFor(program.Load(Path.Combine(documents, "Картинка с пробелами.tga")));
            for (int i = 0; i < 7; i++)
            {
                program.SetLanguage(Strings.Codes[i]);
                Check((string)choose.Content == Strings.Rows["Choose"][i], "button language");
                Check(folder.Text == Photo.GameFolder(documents) + @"\<" + Strings.Rows["Placeholder"][i] + ">", "path preview");
                Check(((TextBlock)window.FindName("Status")).Text == Strings.Rows["Preview"][i], "status language");
            }
            WaitFor(program.Save());
            foreach (var id in Strings.Codes)
            {
                program.SetLanguage(id);
                Check(code.Text == "7D3FE4BF" && folder.Text == Path.Combine(Photo.GameFolder(documents), code.Text),
                    "code or path lost on language change");
            }
        }

        [STAThread]
        public static int Main(string[] args)
        {
            string temp = Path.Combine(Path.GetTempPath(), "DrawPhoto-test-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(temp);
            try
            {
                TestFiles(temp);
                SynchronizationContext.SetSynchronizationContext(new DispatcherSynchronizationContext());
                string docs = Path.Combine(temp, "Перенесённые документы");
                Directory.CreateDirectory(docs);
                File.WriteAllBytes(Path.Combine(docs, "Картинка с пробелами.tga"), Pattern());
                var program = new Program(docs);
                var window = program.Window;
                Check(!((Button)window.FindName("Save")).IsEnabled, "Save enabled before selection");
                Check(!((Button)window.FindName("Copy")).IsEnabled, "Copy enabled before save");
                CheckLanguages(program, docs);
                Console.WriteLine("PASS: 7 translations, English fallback, redirected Documents, preview and saved path.");
                foreach (string file in args)
                {
                    var photo = Photo.Load(file);
                    Console.WriteLine("{0}: {1}", Path.GetFileName(file), photo.Code);
                    Check(photo.Preview.PixelWidth == 240 && photo.Preview.PixelHeight == 240, "wrong output size");
                }
                window.Close();
                Console.WriteLine("PASS: desktop UI, TGA/RLE, PNG, JPEG, BMP, 16 files, code, byte compatibility and conflicts.");
                return 0;
            }
            catch (Exception ex) { Console.Error.WriteLine(ex); return 1; }
            finally { Directory.Delete(temp, true); }
        }
    }
}
