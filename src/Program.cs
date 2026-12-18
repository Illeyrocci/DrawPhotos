using System;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using Microsoft.Win32;

[assembly: AssemblyTitle("DrawPhoto")]
[assembly: AssemblyDescription("Draw Contest photo converter for Warcraft III")]
[assembly: AssemblyProduct("DrawPhoto")]
[assembly: AssemblyVersion("1.1.0.0")]
[assembly: System.Runtime.Versioning.TargetFramework(".NETFramework,Version=v4.8")]

namespace DrawPhoto
{
    internal sealed class Program
    {
        internal readonly Window Window;
        private readonly Button choose, save, copy, languagePicker;
        private readonly TextBlock status, label;
        private readonly TextBox code, folder;
        private readonly string documents;
        private int language;
        private string statusKey = "Initial", fileName, savedFolder;
        private readonly Image preview;
        private readonly StackPanel hint;
        private bool busy;
        private Photo photo;

        [STAThread]
        private static void Main(string[] args)
        {
            var app = new Application();
            var program = new Program();
            if (args.Length == 1)
                program.Window.ContentRendered += async delegate { await program.Load(args[0]); };
            app.Run(program.Window);
        }

        internal Program() : this(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments,
                                  Environment.SpecialFolderOption.DoNotVerify)) { }

        internal Program(string documentsPath)
        {
            documents = documentsPath;
            using (var stream = typeof(Program).Assembly.GetManifestResourceStream("DrawPhoto.Window.xaml"))
                Window = (Window)XamlReader.Load(stream);
            choose = (Button)Window.FindName("Choose");
            save = (Button)Window.FindName("Save");
            copy = (Button)Window.FindName("Copy");
            code = (TextBox)Window.FindName("Code");
            status = (TextBlock)Window.FindName("Status");
            label = (TextBlock)Window.FindName("NameLabel");
            folder = (TextBox)Window.FindName("Folder");
            languagePicker = (Button)Window.FindName("LanguagePicker");
            var menu = new ContextMenu { PlacementTarget = languagePicker,
                Placement = System.Windows.Controls.Primitives.PlacementMode.Bottom };
            for (int i = 0; i < Strings.Codes.Length; i++)
            {
                string id = Strings.Codes[i];
                var item = new MenuItem { Header = Strings.Names[i] };
                item.Click += delegate { SetLanguage(id); };
                menu.Items.Add(item);
            }
            languagePicker.Click += delegate { menu.IsOpen = true; };
            SetLanguage(CultureInfo.CurrentUICulture.TwoLetterISOLanguageName);
            preview = (Image)Window.FindName("Preview");
            hint = (StackPanel)Window.FindName("Hint");
            var zone = (Grid)Window.FindName("DropZone");
            zone.MouseLeftButtonUp += delegate { Pick(); };
            choose.Click += delegate { Pick(); };
            save.Click += async delegate { await Save(); };
            copy.Click += delegate
            {
                try
                {
                    Clipboard.SetText(photo.Code);
                    Status("Copied");
                }
                catch (System.Runtime.InteropServices.ExternalException)
                {
                    code.Focus();
                    code.SelectAll();
                    Status("ClipboardBusy");
                }
            };
            Window.PreviewDragOver += delegate(object sender, DragEventArgs e)
            {
                e.Effects = !busy && e.Data.GetDataPresent(DataFormats.FileDrop)
                    ? DragDropEffects.Copy : DragDropEffects.None;
                e.Handled = true;
            };
            Window.PreviewDrop += async delegate(object sender, DragEventArgs e)
            {
                e.Handled = true;
                var files = e.Data.GetData(DataFormats.FileDrop) as string[];
                if (!busy && files != null && files.Length > 0) await Load(files[0]);
            };
        }

        private string T(string key) { return Strings.Rows[key][language]; }

        private void Status(string key)
        {
            statusKey = key;
            status.Text = T(key);
        }

        internal void SetLanguage(string id)
        {
            language = Strings.Find(id);
            Window.Language = XmlLanguage.GetLanguage(Strings.Codes[language]);
            languagePicker.Content = Strings.Names[language] + "    ▾";
            languagePicker.ToolTip = T("Language");
            ((TextBlock)Window.FindName("Mode")).Text = "DRAW CONTEST    /    " + T("Mode").ToUpperInvariant();
            ((TextBlock)Window.FindName("DropHint")).Text = T("Drop");
            ((TextBlock)Window.FindName("Heading")).Text = T("Title");
            foreach (string key in new[] { "Instruction", "CodeTitle", "FolderHint", "Privacy" })
                ((TextBlock)Window.FindName(key)).Text = T(key);
            choose.Content = T("Choose");
            save.Content = T("Save");
            copy.Content = T("Copy");
            label.Text = fileName ?? T("Size");
            Status(statusKey);
            UpdatePath();
        }

        private void UpdatePath()
        {
            try
            {
                folder.Text = savedFolder ?? (Photo.GameFolder(documents) + @"\<" + T("Placeholder") + ">");
            }
            catch (PhotoException ex) { folder.Text = T(ex.Key); }
            folder.ToolTip = folder.Text;
            folder.ScrollToHome();
        }

        private async void Pick()
        {
            if (busy) return;
            var dialog = new OpenFileDialog {
                Title = T("Pick"),
                Filter = T("Images") + "|*.jpg;*.jpeg;*.png;*.bmp;*.webp;*.tga"
            };
            if (dialog.ShowDialog(Window) == true) await Load(dialog.FileName);
        }

        private void SetBusy(bool value)
        {
            busy = value;
            choose.IsEnabled = !value;
            save.IsEnabled = !value && photo != null && !copy.IsEnabled;
            Window.Cursor = value ? Cursors.Wait : null;
        }

        internal async Task Load(string path)
        {
            if (busy) return;
            photo = null;
            copy.IsEnabled = false;
            SetBusy(true);
            preview.Source = null;
            preview.Visibility = Visibility.Collapsed;
            hint.Visibility = Visibility.Visible;
            fileName = Path.GetFileName(path);
            label.Text = fileName;
            label.ToolTip = label.Text;
            status.ToolTip = null;
            savedFolder = null;
            UpdatePath();
            code.Text = "········";
            Status("Loading");
            try
            {
                photo = await Task.Run(() => Photo.Load(path));
                preview.Source = photo.Preview;
                hint.Visibility = Visibility.Collapsed;
                preview.Visibility = Visibility.Visible;
                Status("Preview");
            }
            catch (Exception ex)
            {
                if (!Window.IsVisible) throw;
                Status("LoadError");
                var error = ex as PhotoException;
                string key = error != null ? error.Key :
                    ex is EndOfStreamException ? "TgaCorrupt" :
                    String.Equals(Path.GetExtension(path), ".webp", StringComparison.OrdinalIgnoreCase)
                        ? "WebP" : "InvalidImage";
                MessageBox.Show(Window, T(key), "DrawPhoto", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            finally { SetBusy(false); }
        }

        internal async Task Save()
        {
            if (busy || photo == null) return;
            SetBusy(true);
            Status("Saving");
            try
            {
                savedFolder = await Task.Run(() => photo.Save(documents));
                code.Text = photo.Code;
                UpdatePath();
                copy.IsEnabled = true;
                Status("Saved");
                status.ToolTip = savedFolder;
                copy.Focus();
            }
            catch (Exception ex)
            {
                if (!Window.IsVisible) throw;
                Status("SaveError");
                var error = ex as PhotoException;
                string reason = error == null ? status.Text : T(error.Key);
                if (error != null && error.Folder != null) reason += Environment.NewLine + error.Folder;
                MessageBox.Show(Window, reason, "DrawPhoto", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            finally { SetBusy(false); }
        }
    }
}
