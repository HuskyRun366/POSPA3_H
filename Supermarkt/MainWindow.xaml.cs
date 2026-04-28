using Microsoft.Win32;
using System.IO;
using System.Reflection.PortableExecutable;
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
using System.Xml;

namespace Supermarkt
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        List<Filiale> Filialen = new();
        int clusterCount = 0;
        public MainWindow()
        {
            InitializeComponent();
        }

        private void loadXML()
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "(XML) | *.xml";
            var test = ofd.ShowDialog();
            if (test != true)
            {
                return;
            }
            XmlReader reader = XmlReader.Create(ofd.OpenFile());
            while (reader.Read())
            {
                // Prüfen, ob es sich aktuell um ein Element handelt
                if (reader.NodeType == XmlNodeType.Element)
                {
                    Filiale filiale = new Filiale();
                    // Alle relevanten Elemente untersuchen
                    switch (reader.Name)
                    {
                        case "Filiale":
                            if (reader.HasAttributes)
                            {
                                // Attributsliste durchlaufen
                                while (reader.MoveToNextAttribute())
                                {
                                    if (reader.Name == "id")
                                        filiale.id = int.Parse(reader.Value);
                                    else if (reader.Name == "name")
                                        filiale.name = reader.Value;
                                    else if (reader.Name == "lat")
                                        filiale.lat = double.Parse(reader.Value.Replace('.',','));
                                    else if (reader.Name == "lon")
                                        filiale.lon = double.Parse(reader.Value.Replace('.', ','));
                                }
                            }
                            Filialen.Add(filiale);
                            break;

                    }
                }
            }
        }

        private void MenuItem_Click(object sender, RoutedEventArgs e)
        {
            loadXML();
            Draw(Filialen);
        }

        private void Draw(List<Filiale> all)
        {
            Karte.Children.Clear();
            foreach (var fili in all)
            {
                Point point = geoToPx(fili.lat, fili.lon);
                Ellipse el = new Ellipse();
                el.Height = 20;
                el.Width = 20;
                el.Fill = fili.brush;
                el.ToolTip = fili.name;
                el.Visibility = Visibility.Visible;
                Canvas.SetLeft(el, point.X);
                Canvas.SetTop(el, point.Y);
                Karte.Children.Add(el);
            }
        }

        private Point geoToPx(double lat, double lon)
        { 
            Point returner = new Point();
            returner.X = (lon - 9.4) / (17.3 - 9.4) * Karte.ActualWidth;
            returner.Y = ((49.1 - lat) / (49.1 - 46.2) * Karte.ActualHeight);
            return returner;
        }

        private void Karte_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            Draw(Filialen);
        }

        private void MenuItem_Click_1(object sender, RoutedEventArgs e)
        {
            Window window = new Window();
            StackPanel panel = new StackPanel();
            Slider slider = new Slider();
            Button btn = new Button();

            slider.Maximum = Filialen.Count == 0 ? 7 : Filialen.Count;
            slider.Minimum = 1;
            slider.Value = 4;
            slider.Height = 60;
            slider.TickFrequency = 1;
            slider.TickPlacement = System.Windows.Controls.Primitives.TickPlacement.BottomRight;
            slider.IsSnapToTickEnabled = true;
            slider.ToolTip = slider.Value;

            btn.Content = "Ok";
            btn.Click += (s, e) => { 
                window.Close();
                clusterCount = (int) slider.Value;
            };

            panel.Children.Add(slider);
            panel.Children.Add(btn);

            window.Title = "Select Cluster Count";
            window.Height = 200;
            window.Width = 400;
            window.Content = panel;

            window.Show();
        }

        private void MenuItem_Click_2(object sender, RoutedEventArgs e)
        {
            var listi = KMeans(Filialen, clusterCount);
            Brush[] brushes = new Brush[clusterCount];
            brushes[0] = Brushes.Black;
            brushes[1] = Brushes.Green;
            brushes[2] = Brushes.Red;
            brushes[3] = Brushes.Blue;
            brushes[4] = Brushes.Violet;
            brushes[5] = Brushes.Gray;
            List<Filiale> aus = new();
            int counter = 0;
            foreach (var item in listi)
            {
                foreach (var item1 in item)
                {
                    item1.brush = brushes[counter];
                    aus.Add(item1);
                }
                counter++;
            }
            Draw(aus);
        }

        private List<List<Filiale>> KMeans(List<Filiale> filiali, int k)
        {
            List<List<Filiale>> returner = new();
            List<Filiale> cluster = new List<Filiale>();
            Random random = new Random();
            bool converged = false;
            List<Filiale> newClusters = new();
            List<Filiale> grr = filiali.ToList();

            for (int i = 0; i < k; i++)
            {
                int randi = random.Next(0,grr.Count);
                cluster.Add(grr[randi]);
                grr.RemoveAt(randi);
                returner.Add(new List<Filiale>());
                newClusters.Add(new Filiale());
            }

            foreach (var item in filiali)
            {
                double dist = double.PositiveInfinity;
                int index = 0;
                for (int i = 0; i < cluster.Count; i++)
                {
                    double distNew = Distance(item, cluster[i]);
                    if (dist > distNew)
                    {
                        dist = distNew;
                        index = i;
                    }
                }
                returner[index].Add(item);
            }

            while (!converged)
            {
                for (int h=0; h<k;h++)
                {
                    if (returner[h].Count == 0)
                    {
                        // Leeren Cluster neu auf zufällige Filiale setzen
                        var fallback = filiali[random.Next(filiali.Count)];
                        newClusters[h].lat = fallback.lat;
                        newClusters[h].lon = fallback.lon;
                        continue;
                    }


                    double lat = returner[h].Sum((g) => g.lat) / returner[h].Count;
                    double lon = returner[h].Sum(g => g.lon)/ returner[h].Count;
                    newClusters[h].lat = lat;
                    newClusters[h].lon = lon;
                }
                for (int i = 0; i < returner.Count; i++)
                {
                    returner[i].Clear();
                }
                foreach (var item in filiali)
                {
                    double dist = double.PositiveInfinity;
                    int index = 0;
                    for (int i = 0; i < newClusters.Count; i++)
                    {
                        double distNew = Distance(item, newClusters[i]);
                        if (dist > distNew)
                        {
                            dist = distNew;
                            index = i;
                        }
                    }
                    
                    returner[index].Add(item);
                }

                if (IsEqual(cluster,newClusters))
                {
                    converged = true;
                    cluster = newClusters;
                }
                else
                {
                    cluster = new List<Filiale>();
                    for (int i = 0; i < newClusters.Count; i++)
                    {
                        cluster.Add(new Filiale
                        {
                            lat = newClusters[i].lat,
                            lon = newClusters[i].lon
                        });
                    }
                    //returner.Clear();
                    //newClusters.Clear();
                }
                
            }


            return returner;
        }

        private double Distance(Filiale fil1, Filiale fil2)
        {
            return Math.Abs(Math.Sqrt(Math.Pow(fil2.lon - fil1.lon,2) + Math.Pow(fil2.lat-fil1.lat,2)));
        }

        private bool IsEqual(List<Filiale> other, List<Filiale> one)
        {
            //bool gleich = true;
            for (int i = 0; i < other.Count; i++)
            {
                if (other[i].lat != one[i].lat || other[i].lon != one[i].lon)
                {
                    return false;
                }
            }
            return true;
        }
    }
}