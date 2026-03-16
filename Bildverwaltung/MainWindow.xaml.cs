using Microsoft.VisualBasic;
using Microsoft.Win32;
using System.Collections;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.IO.Compression;
using System.Runtime;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;

namespace Bildverwaltung
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    /// 
    public class AlbumCollection : ObservableCollection<Album> { }
    public partial class MainWindow : Window
    {
        public ImgPathCollection imgPaths { get; set; } = [];
        public AlbumCollection albums { get; set; } = [];
        private string exePath;
        private string albumDir;
        private string savePath;

        public MainWindow()
        {
            InitializeComponent();
            DataContext = this;
            exePath = AppDomain.CurrentDomain.BaseDirectory;
            savePath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "save.xaml");
            albumDir = System.IO.Path.Combine(exePath, "Images");
            Directory.CreateDirectory(albumDir);

            try
            {
                using var reader = new StreamReader(savePath);
                var loaded = (AlbumCollection)XamlReader.Load(reader.BaseStream);
                foreach (var album in loaded)
                    albums.Add(album);
            } catch { }
            
            //foreach (var item in Directory.GetFiles("", "", SearchOption.AllDirectories);)
        }

        protected override void OnClosing(CancelEventArgs e)
        {
            base.OnClosing(e);
            using var writer = new StreamWriter(savePath);
            XamlWriter.Save(albums, writer);
            // hier speichern
        }

        private void RotateImage(Rotation rotation)
        {
            var idx = galerie.SelectedIndex;
            var imgPath = imgPaths[idx].Path;

            var bitmap = new BitmapImage();
            bitmap.BeginInit();
            bitmap.UriSource = new Uri(imgPath, UriKind.Absolute);
            bitmap.CacheOption = BitmapCacheOption.OnLoad;
            bitmap.Rotation = rotation;
            bitmap.EndInit();
            bitmap.Freeze();

            BitmapEncoder enc = imgPath.EndsWith(".png", StringComparison.OrdinalIgnoreCase)
                ? new PngBitmapEncoder()
                : new JpegBitmapEncoder();
            enc.Frames.Add(BitmapFrame.Create(bitmap));

            using (var stream = new FileStream(imgPath, FileMode.Create))
                enc.Save(stream);

            // Thumbnail in der Liste aktualisieren
            var shortName = imgPaths[idx].ShortName;
            imgPaths.RemoveAt(idx);
            imgPaths.Insert(idx, new ImgPath { Path = imgPath, ShortName = shortName });
        }

        private void Rotate_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            RotateImage(Rotation.Rotate90);
        }

        private void Rotate_CanExecute(object sender, CanExecuteRoutedEventArgs e)
        {
            //e.CanExecute = true;
            e.CanExecute = galerie.SelectedItem != null ? true : false;
        }

        private void comboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            

            string temp = Path.Combine(albumDir, albums[comboBox.SelectedIndex].Name);
            var album = albums[comboBox.SelectedIndex];
            album.Images.Clear();
            foreach (var item in Directory.GetFiles(temp, "*", SearchOption.AllDirectories))
            {
                var img = new ImgPath();
                img.Path = item;
                img.ShortName = Path.GetFileNameWithoutExtension(item);
                album.Images.Add(img);
            }

            imgPaths.Clear();
            foreach (var img in albums[comboBox.SelectedIndex].Images)
                imgPaths.Add(img);
        }

        private void galerie_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }

        private void New_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            var win = new Window
            {
                Title = "Album umbenennen",
                Content = new InputDialog("Neuer Name:", ""),
                SizeToContent = SizeToContent.WidthAndHeight,
                ResizeMode = ResizeMode.NoResize,
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                Owner = this
            };
            //win.ShowDialog();
            if (win.ShowDialog() == true)
            {
                string result = ((InputDialog)win.Content).InputText;
                var match = albums
                    .FirstOrDefault(album => album.Name.Equals(result));
                if (match != null)
                {
                    MessageBox.Show("Album existiert schon");
                    return;
                }
                var temp = System.IO.Path.Combine(albumDir, result);
                Directory.CreateDirectory(temp);
                Album alb = new Album();
                alb.Name = result;
                albums.Add(alb);
            }
        }

        private void New_CanExecute(object sender, CanExecuteRoutedEventArgs e)
        {
            e.CanExecute = true;
        }

        private void Add_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            FileDialog fileDialog = new OpenFileDialog();
            fileDialog.Filter = "Zip Files |*.zip;";
            if (fileDialog.ShowDialog() == true)
            {
                string path = fileDialog.FileName;
                string temp = Path.Combine(albumDir, albums[comboBox.SelectedIndex].Name);
                ZipFile.ExtractToDirectory(path, temp);
                var album = albums[comboBox.SelectedIndex];
                foreach (var item in Directory.GetFiles(temp, "*", SearchOption.AllDirectories))
                {
                    var img = new ImgPath();
                    img.Path = item;
                    img.ShortName = Path.GetFileNameWithoutExtension(item);
                    album.Images.Add(img);
                    imgPaths.Add(img);
                }
            }
            ;
            

        }

        private void Add_CanExecute(object sender, CanExecuteRoutedEventArgs e)
        {
            e.CanExecute = comboBox.SelectedIndex != -1;
        }

        private void Move_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            var alben = albums.Select(x => x.Name).ToList();

            var win = new Window
            {
                Title = "Album auswählen",
                Content = new SelectorDialog("Album:", alben, "Urlaub 2024"),
                SizeToContent = SizeToContent.WidthAndHeight,
                ResizeMode = ResizeMode.NoResize,
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                Owner = this
            };

            if (win.ShowDialog() == true)
            {
                string selected = ((SelectorDialog)win.Content).SelectedItem;
                var idx = galerie.SelectedIndex;
                var sourcePath = imgPaths[idx].Path;
                var fileName = Path.GetFileName(sourcePath);
                var destPath = Path.Combine(albumDir, selected, fileName);

                imgPaths.RemoveAt(idx);
                File.Move(sourcePath, destPath);
            }
        }

        private void Move_CanExecute(object sender, CanExecuteRoutedEventArgs e)
        {
            e.CanExecute = galerie.SelectedItem != null ? true : false;
        }

        private void Delete_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            File.Delete(imgPaths[galerie.SelectedIndex].Path);
            imgPaths.RemoveAt(galerie.SelectedIndex);
        }

        private void Delete_CanExecute(object sender, CanExecuteRoutedEventArgs e)
        {
            e.CanExecute = galerie.SelectedItem != null ? true : false;
        }

        private void RotateCounter_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            RotateImage(Rotation.Rotate270);
        }

        private void RotateCounter_CanExecute(object sender, CanExecuteRoutedEventArgs e)
        {
            e.CanExecute = galerie.SelectedItem != null ? true : false;
        }

        private void Flip_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            RotateImage(Rotation.Rotate180);
        }

        private void Flip_CanExecute(object sender, CanExecuteRoutedEventArgs e)
        {
            e.CanExecute = galerie.SelectedItem != null ? true : false;
        }
    }

    public static class CustomCommands
    {
        public static readonly RoutedUICommand New = new RoutedUICommand
            (
                "New",
                "New",
                typeof(CustomCommands),
                new InputGestureCollection()
                {
                    new KeyGesture(Key.N, ModifierKeys.Control)
                }
            );

        public static readonly RoutedUICommand Add = new RoutedUICommand
            (
                "Add",
                "Add",
                typeof(CustomCommands),
                new InputGestureCollection()
                {
                    new KeyGesture(Key.A, ModifierKeys.Control)
                }
            );

        public static readonly RoutedUICommand Move = new RoutedUICommand
            (
                "Move",
                "Move",
                typeof(CustomCommands),
                new InputGestureCollection()
                {
                    new KeyGesture(Key.M, ModifierKeys.Control)
                }
            );

        public static readonly RoutedUICommand Delete = new RoutedUICommand
            (
                "Delete",
                "Delete",
                typeof(CustomCommands),
                new InputGestureCollection()
                {
                    new KeyGesture(Key.Delete, ModifierKeys.Control)
                }
            );

        public static readonly RoutedUICommand Rotate = new RoutedUICommand
            (
                "Rotate",
                "Rotate",
                typeof(CustomCommands),
                new InputGestureCollection()
                {
                    new KeyGesture(Key.R, ModifierKeys.Control)
                }
            );

        public static readonly RoutedUICommand RotateCounter = new RoutedUICommand
            (
                "RotateCounter",
                "RotateCounter",
                typeof(CustomCommands),
                new InputGestureCollection()
                {
                    new KeyGesture(Key.B, ModifierKeys.Control)
                }
            );

        public static readonly RoutedUICommand Flip = new RoutedUICommand
            (
                "Flip",
                "Flip",
                typeof(CustomCommands),
                new InputGestureCollection()
                {
                    new KeyGesture(Key.F, ModifierKeys.Control)
                }
            );

        //Define more commands here, just like the one above
    }
}