using System.Collections.ObjectModel;
using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using DataModel;
using LinqToDB;

namespace Waldwunder
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        CUsersClemensSourceReposWaldwunderWaldwunderDbDb db;
        public MainWindow()
        {
            InitializeComponent();
            this.DataContext = this;
            db = new CUsersClemensSourceReposWaldwunderWaldwunderDbDb(new DataOptions<CUsersClemensSourceReposWaldwunderWaldwunderDbDb>(new DataOptions().UseSQLite("Data Source=C:\\Users\\clemens\\source\\repos\\Waldwunder\\Waldwunder.db")));
        }

        public ObservableCollection<DataModel.Waldwunder> waldwunder { get; set; } = new();

        private void SuchenButton_Click(object sender, RoutedEventArgs e)
        {
            string text = string.Empty;
            decimal lat;
            decimal lon;
            if (StichwortRadio.IsChecked == true)
            {
                text = StichwortBox.Text;
                List<DataModel.Waldwunder> wunders = db.Waldwunders.Where(s => s.Name.Contains(text) || s.Description.Contains(text)).ToList();
                waldwunder.Clear();
                foreach (var item in wunders)
                {
                    waldwunder.Add(item);
                }
            }
            else if (ArtRadio.IsChecked == true)
            {
                text = ArtBox.Text;
                List<DataModel.Waldwunder> wunders = db.Waldwunders.Where(s => s.Type.Contains(text)).ToList();
                waldwunder.Clear();
                foreach (var item in wunders)
                {
                    waldwunder.Add(item);
                }
            }
            else if (LatLonRadio.IsChecked == true) 
            { 
                lon = decimal.Parse(LonBox.Text);
                lat = decimal.Parse(LonBox.Text);
                var minLat = decimal.Subtract(lat, decimal.Parse("0,5"));
                var maxLat = decimal.Add(lat, decimal.Parse("0,5"));
                var minLon = decimal.Subtract(lon, decimal.Parse("0,5"));
                var maxLon = decimal.Add(lon, decimal.Parse("0,5"));
                List<DataModel.Waldwunder> wunders = db.Waldwunders.Where(s => s.Latitude >= minLat && s.Latitude <= maxLat && s.Longitude >= minLon && s.Longitude <= maxLon).ToList();
                waldwunder.Clear();
                foreach (var item in wunders)
                {
                    waldwunder.Add(item);
                }
            }
            else
            {
                MessageBox.Show("Bitte wähle was aus");
                return;
            }
            Draw();
        }

        private void Draw()
        {
            foreach (var item in waldwunder)
            {
                Ellipse el = new Ellipse();
                el.Height = 20;
                el.Width = 20;
                el.ToolTip = item.Name;
                el.MouseDown += (o, e) => { 
                    WunderListBox.SelectedItem = item;
                };
                el.Fill = Brushes.Navy;
                Point poi = GeoToPX(item.Latitude, item.Longitude);
                Canvas.SetTop(el, poi.Y);
                Canvas.SetRight(el, poi.X);
                MapCanvas.Children.Add(el);
            }
        }

        private Point GeoToPX(decimal? lat, decimal? lon)
        {
            Point returner = new Point();
            returner.Y = ((49.063175 - (double)lat) / (49.063175 - 46.308597) * MapCanvas.ActualHeight);
            returner.X = ((17.231941 - (double)lon) / (17.231941 - 9.362383) * MapCanvas.ActualWidth);
            return returner;
        }

        private void MenuItem_Click(object sender, RoutedEventArgs e)
        {
            var temp = db.Waldwunders.Select(s => s.Province).Distinct().ToList<string>();
            WaldDialog dlg = new WaldDialog(temp);
            if (dlg.ShowDialog() == true) 
            {
                var wichtig = dlg.Zuruck;
                var dir = Directory.CreateDirectory("Images");
                DataModel.Waldwunder wald = new();
                wald.Latitude = (decimal) wichtig.lat;
                wald.Longitude = (decimal) wichtig.lon;
                wald.Name = wichtig.name;
                wald.Type = wichtig.Type;
                wald.Province = wichtig.provinz;
                wald.Description = wichtig.desc;

                List<Bilder> bildi = new();
                foreach (var item in wichtig.imgPath)
                {
                    //dir.FullName;
                    var ett = SafeCopy(item.Path, dir.FullName);
                    Bilder bild = new Bilder();
                    bild.Name =System.IO.Path.GetFileName(ett);
                    long id = (long) db.InsertWithIdentity(bild);
                    Bilder bil = db.Bilders.Where(s =>  s.Id == id).First();
                    bildi.Add(bild);
                }
                wald.Bilders = bildi;
                db.InsertWithIdentity(wald);
            }
        }

        private string SafeCopy(string from, string to)
        {
            try
            {
                File.Copy(from, System.IO.Path.Combine(to, System.IO.Path.GetFileName(from)));
                return System.IO.Path.Combine(to, System.IO.Path.GetFileName(from));
            }
            catch (Exception ex) 
            {
                var tempi = Directory.EnumerateFiles(to);
                string count = tempi.Count().ToString();
                var fileName = System.IO.Path.GetFileName(from).Split('.')[0] + '_' + count + '.' + System.IO.Path.GetFileName(from).Split('.')[1];
                var newFileName = System.IO.Path.Combine(to, fileName);
                File.Copy(from, newFileName);
                return newFileName;
            }
            
        }

        //Anzeigen
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            DataModel.Waldwunder wunder = (DataModel.Waldwunder)WunderListBox.SelectedItem;
            List<Bilder> bilder = db.Bilders.Where(s => s.Wonder == wunder.Id).ToList();
            //MessageBox.Show(bilder.Count.ToString());
            DetailDialog dlg = new DetailDialog(wunder,bilder);
            dlg.ShowDialog();
        }
    }
}