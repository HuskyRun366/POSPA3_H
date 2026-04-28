using LinqToDB;
using OsterHasenHilfe.Data;
using OsterHasenHilfe.Models;
using System.IO;
using System.Numerics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace OsterHasenHilfe
{
    public partial class MainWindow : Window
    {
        // Kartenausschnitt (Geo-Koordinaten von Wiener Neustadt laut Angabe)
        private const double LonLeft = 16.209652;
        private const double LonRight = 16.281017;
        private const double LatBottom = 47.786898;
        private const double LatTop = 47.846533;

        // GeoMapper für Koordinaten-Umrechnung (wird erstellt sobald Canvas-Größe bekannt)
        private GeoMapper? mapper;

        // Farben für die Helfer-Gruppen
        private static readonly Brush[] HelperColors =
        {
            Brushes.Red, Brushes.Blue, Brushes.Green,
            Brushes.Orange, Brushes.Magenta, Brushes.Cyan,
            Brushes.Brown, Brushes.Purple, Brushes.DarkGreen, Brushes.Gold
        };

        // Ergebnis der K-Means Aufteilung: Index = Person, Wert = Helfer-Nr.
        private List<List<Person>> clusterAssignment;
        private List<Person> currentPersons = new();

        // Startpunkte der Helfer (Pixel-Koordinaten auf der Karte)
        private Dictionary<int, Point> helperStartPoints = new();

        private string DbPath => System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "demo.db");

        public MainWindow()
        {
            InitializeComponent();
            InitDb();
            LoadPersonList();

            // Wenn sich die Canvas-Größe ändert, GeoMapper neu erstellen
            MapCanvas.SizeChanged += (s, e) =>
            {
                mapper = new GeoMapper(LonLeft, LonRight, LatBottom, LatTop,
                                       MapCanvas.ActualWidth, MapCanvas.ActualHeight);
            };
        }

        // Datenbank und Tabelle erstellen falls nötig
        private void InitDb()
        {
            using var db = new OsterDb(DbPath);
            db.EnsureCreated();
        }

        // ===== Aufgabe 1: Person hinzufügen =====
        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            string name = TbName.Text.Trim();
            if (string.IsNullOrEmpty(name))
            {
                TbStatus.Text = "Bitte einen Namen eingeben.";
                return;
            }

            // Longitude und Latitude parsen (Komma und Punkt erlaubt)
            if (!double.TryParse(TbLon.Text.Replace(',', '.'),
                    System.Globalization.NumberStyles.Float,
                    System.Globalization.CultureInfo.InvariantCulture, out double lon) ||
                !double.TryParse(TbLat.Text.Replace(',', '.'),
                    System.Globalization.NumberStyles.Float,
                    System.Globalization.CultureInfo.InvariantCulture, out double lat))
            {
                TbStatus.Text = "Bitte gültige Koordinaten eingeben.";
                return;
            }

            // In DB speichern mittels ORM (linq2db)
            using var db = new OsterDb(DbPath);
            db.InsertWithIdentity(new Person { Name = name, Longitude = lon, Latitude = lat });

            TbStatus.Text = $"{name} wurde registriert.";
            TbName.Clear();
            TbLon.Clear();
            TbLat.Clear();
            LoadPersonList();
        }

        // Personenliste in der ListBox aktualisieren
        private void LoadPersonList()
        {
            using var db = new OsterDb(DbPath);
            var persons = db.Personen.ToList();
            LbPersonen.ItemsSource = persons;
        }

        // ===== Aufgabe 2: Alle Personen auf der Karte anzeigen =====
        private void BtnShowAll_Click(object sender, RoutedEventArgs e)
        {
            MapCanvas.Children.Clear();
            helperStartPoints.Clear();
            clusterAssignment = null;

            using var db = new OsterDb(DbPath);
            currentPersons = db.Personen.ToList();

            // Jede Person als Kreis auf der Karte zeichnen
            foreach (var p in currentPersons)
                DrawPerson(p, Brushes.Red);

            TbStatus.Text = $"{currentPersons.Count} Personen angezeigt.";
        }

        // ===== Aufgabe 3: K-Means Clustering für Helfer-Aufteilung =====
        private void BtnCluster_Click(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(TbHelfer.Text, out int k) || k < 1)
            {
                TbStatus.Text = "Bitte gültige Helfer-Anzahl eingeben.";
                return;
            }

            using var db = new OsterDb(DbPath);
            currentPersons = db.Personen.ToList();

            if (currentPersons.Count == 0)
            {
                TbStatus.Text = "Keine Personen registriert.";
                return;
            }

            if (k > currentPersons.Count) k = currentPersons.Count;

            // TODO: K-Means selbst implementieren
            clusterAssignment = KMeans(currentPersons, k);

            // Karte neu zeichnen - jeder Helfer bekommt eine eigene Farbe
            MapCanvas.Children.Clear();
            helperStartPoints.Clear();

            int count = 0;
            foreach(var p in clusterAssignment)
            {
                int cluster = count;
                Brush color = HelperColors[cluster % HelperColors.Length];
                foreach(var p2 in p)
                {
                    DrawPerson(p2, color);
                }
                count++;
            }
            /*
            for (int i = 0; i < currentPersons.Count; i++)
            {
                int cluster = clusterAssignment[i];
                Brush color = HelperColors[cluster % HelperColors.Length];
                DrawPerson(currentPersons[i], color);
            }
            */
            TbStatus.Text = $"Aufgeteilt auf {k} Helfer.";
        }

        /// <summary>
        /// TODO: K-Means implementieren.
        /// Erwartung: Rückgabe-Array Länge = persons.Count, Wertbereich = 0..k-1.
        /// </summary>
        /// 
        /*function kmeans(k, points) is
    // Initialize centroids
    centroids ← list of k starting centroids
    converged ← false

    while converged == false do
        // Create empty clusters
        clusters ← list of k empty lists

        // Assign each point to the nearest centroid
        for i ← 0 to length(points) - 1 do
            point ← points[i]
            closestIndex ← 0
            minDistance ← distance(point, centroids[0])
            for j ← 1 to k -1 do
                d ← distance(point, centroids[j])
                if d<minDistance THEN
                    minDistance ← d
                    closestIndex ← j
            clusters[closestIndex].append(point)

        // Recalculate centroids as the mean of each cluster
        newCentroids ← empty list
        for i ← 0 to k -1 do
            newCentroid ← calculateCentroid(clusters[i])
            newCentroids.append(newCentroid)

        // Check for convergence
        if newCentroids == centroids THEN
            converged ← true
        else
            centroids ← newCentroids

    return clusters*/
        private List<List<Person>> KMeans(List<Person> persons, int k)
        {
            List<Person> centroids = new();
            List<Person> rem = new(persons);
            bool converged = false;
            List<List<Person>> retCluster = new();
            Random random = new();
            //throw new NotImplementedException("TODO: KMeans implementieren");
            for (int i = 0; i < k; i++)
            {
                
                int tempi = random.Next(0, rem.Count -1);
                var temp = rem[tempi];
                centroids.Add(temp);
                rem.Remove(rem[tempi]);
            }
            
            while(converged == false)
            {
                List<List<Person>> clusters = new();
                for (int i = 0; i < k; i++)
                {
                    clusters.Add(new List<Person>());
                }

                for (int i = 0; i < persons.Count ; i++)
                {
                    var point = persons[i];
                    int closestIndex = 0;
                    var minDistance = Meassure(point, centroids[0]);

                    for (int j = 0; j < k ; j++)
                    {
                        var d = Meassure(point, centroids[j]);
                        if(d < minDistance)
                        {
                            minDistance = d;
                            closestIndex = j;
                        }
                    }
                    clusters[closestIndex].Add(point);
                }
                var newCentroids = new List<Person>();
                for (int i = 0; i < k; i++)
                {
                    var newCentroid = calculateCentroids(clusters[i]);
                    newCentroids.Add(newCentroid);
                }

                if(Vergleich(newCentroids, centroids))
                {
                    converged = true;
                    retCluster = clusters;
                }
                else
                {
                    centroids = newCentroids;
                }
            }
            return retCluster;
        }

        bool Vergleich(List<Person> a, List<Person> b) 
        {
            if(a.Count != b.Count)return false;
            for (int i = 0; i < a.Count; i++) 
            {
                if (b[i].Longitude != a[i].Longitude) return false;
                if (b[i].Latitude != a[i].Latitude) return false;
            }
            return true;
        }

        Person calculateCentroids(List<Person> cluster) 
        {
           if(cluster.Count == 0)
            {
                Person tempi = new Person();
                tempi.Latitude = 0;
                tempi.Longitude = 0;
                return tempi;
            }

            double X = 0;
            double Y = 0;
            foreach (Person person in cluster) 
            {
                X += person.Longitude;
                Y += person.Latitude;
            }
            X /= cluster.Count;
            Y /= cluster.Count;

            Person temp = new Person();
            temp.Longitude = X;
            temp.Latitude = Y;
            return temp;
        }

        double distance(Person p1, List<Person> centorids) 
        {
            double dis = Double.PositiveInfinity;
            foreach (var p in centorids)
            {
                var mes = Meassure(p1, p);
                if(mes < dis) dis = mes;
            }
            return dis;
        }

        double Meassure(Person p1, Person p2)
        {

            var R = 6378.137; // Radius of earth in km

            var dLat = p2.Latitude * Math.PI / 180 - p1.Latitude * Math.PI / 180;

            var dLon = p2.Longitude * Math.PI / 180 - p1.Longitude * Math.PI / 180;

            var a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) + Math.Cos(p1.Latitude * Math.PI / 180) *

                    Math.Cos(p2.Longitude * Math.PI / 180) * Math.Sin(dLon / 2) * Math.Sin(dLon / 2);

            var c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));

            return R * c; // km

        }

        // ===== Aufgabe 4: Routenplanung =====

        // Klick auf die Karte setzt den Startpunkt für einen Helfer
        private void MapCanvas_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (!int.TryParse(TbRouteHelfer.Text, out int helferNr) || helferNr < 1)
                return;

            int helferIndex = helferNr - 1;
            System.Windows.Point clickPos = e.GetPosition(MapCanvas);

            helperStartPoints[helferIndex] = clickPos;
            Brush color = HelperColors[helferIndex % HelperColors.Length];

            // Kreuz als Startpunkt-Markierung zeichnen
            MapCanvas.Children.Add(new Line
            {
                X1 = clickPos.X - 8,
                Y1 = clickPos.Y - 8,
                X2 = clickPos.X + 8,
                Y2 = clickPos.Y + 8,
                Stroke = color,
                StrokeThickness = 3
            });
            MapCanvas.Children.Add(new Line
            {
                X1 = clickPos.X + 8,
                Y1 = clickPos.Y - 8,
                X2 = clickPos.X - 8,
                Y2 = clickPos.Y + 8,
                Stroke = color,
                StrokeThickness = 3
            });

            TbStatus.Text = $"Startpunkt für Helfer {helferNr} gesetzt.";
        }

        // Route für einen Helfer berechnen und zeichnen
        private void BtnRoute_Click(object sender, RoutedEventArgs e)
        {
            if (mapper == null || clusterAssignment == null)
            {
                TbStatus.Text = "Bitte zuerst die Helfer-Aufteilung machen.";
                return;
            }

            if (!int.TryParse(TbRouteHelfer.Text, out int helferNr) || helferNr < 1)
            {
                TbStatus.Text = "Bitte gültige Helfer-Nr. eingeben.";
                return;
            }

            int helferIndex = helferNr - 1;

            if (!helperStartPoints.ContainsKey(helferIndex))
            {
                TbStatus.Text = "Bitte zuerst Startpunkt auf Karte klicken.";
                return;
            }

            if (helferIndex >= clusterAssignment.Count)
            {
                TbStatus.Text = "Keine Personen für diesen Helfer.";
                return;
            }

            // Alle Pixel-Positionen der Personen dieses Helfers sammeln
            var points = new List<Point>();
            foreach (var person in clusterAssignment[helferIndex])
            {
                points.Add(mapper.GeoToPixel(person.Longitude, person.Latitude));
            }

            if (points.Count == 0)
            {
                TbStatus.Text = "Keine Personen für diesen Helfer.";
                return;
            }

            // TODO: Route-Algorithmus selbst implementieren
            var route = NearestNeighborRoute(helperStartPoints[helferIndex], points);

            // Route als Linien in der Helfer-Farbe zeichnen
            Brush color = HelperColors[helferIndex % HelperColors.Length];
            for (int i = 0; i < route.Count - 1; i++)
            {
                MapCanvas.Children.Add(new Line
                {
                    X1 = route[i].X,
                    Y1 = route[i].Y,
                    X2 = route[i + 1].X,
                    Y2 = route[i + 1].Y,
                    Stroke = color,
                    StrokeThickness = 2
                });
            }

            TbStatus.Text = $"Route für Helfer {helferNr} berechnet ({points.Count} Stationen).";
        }

        /// <summary>
        /// TODO: Nearest-Neighbor (oder eigener Route-Algorithmus) implementieren.
        /// Erwartung: Rückgabe-Liste enthält Startpunkt + alle Punkte in Besuchsreihenfolge.
        /// </summary>
        private List<Point> NearestNeighborRoute(Point start, List<Point> points)
        {
            //throw new NotImplementedException("TODO: NearestNeighborRoute implementieren");
            Dictionary<Point, bool> allVertices = new();
            bool abbruch = false;
            Point u = start;
            List<Point> returner = new();
            foreach (var item in points)
            {
                allVertices[item] = false;
            }
            allVertices[start] = true;
            returner.Add(u);
            while (!abbruch)
            {
                double minDistance = double.PositiveInfinity;
                Point shortestPoint;
                foreach (var item in allVertices.Where(s => s.Value == false))
                {
                    if(Math.Abs((item.Key.X - u.X) / (item.Key.Y - u.Y)) < minDistance)
                    {
                        minDistance = Math.Abs((item.Key.X - u.X) / (item.Key.Y - u.Y));
                        shortestPoint = item.Key;
                    }
                }
                //if (shortestPoint == null) break;
                u = shortestPoint;
                allVertices[u] = true;
                returner.Add(shortestPoint);
                if(!allVertices.Any(s => s.Value == false))
                {
                    abbruch = true;
                }
            }
            return returner;


        }

        // ===== Hilfsfunktionen =====

        // Person als Kreis auf der Karte zeichnen
        private void DrawPerson(Person p, Brush color)
        {
            if (mapper == null) return;

            // Geo-Koordinaten in Pixel umrechnen
            Point pos = mapper.GeoToPixel(p.Longitude, p.Latitude);

            var ellipse = new Ellipse
            {
                Width = 10,
                Height = 10,
                Fill = color,
                Stroke = Brushes.Black,
                StrokeThickness = 0.5,
                ToolTip = p.Name
            };

            // Ellipse zentriert auf die Position setzen
            Canvas.SetLeft(ellipse, pos.X - 5);
            Canvas.SetTop(ellipse, pos.Y - 5);
            MapCanvas.Children.Add(ellipse);
        }
    }
}