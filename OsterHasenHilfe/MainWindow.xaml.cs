using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using LinqToDB;
using OsterHasenHilfe.Data;
using OsterHasenHilfe.Models;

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
        private int[]? clusterAssignment;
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

            // K-Means ausführen (siehe Kommentare in der Methode)
            clusterAssignment = KMeans(currentPersons, k);

            // Karte neu zeichnen - jeder Helfer bekommt eine eigene Farbe
            MapCanvas.Children.Clear();
            helperStartPoints.Clear();

            for (int i = 0; i < currentPersons.Count; i++)
            {
                int cluster = clusterAssignment[i];
                Brush color = HelperColors[cluster % HelperColors.Length];
                DrawPerson(currentPersons[i], color);
            }

            TbStatus.Text = $"Aufgeteilt auf {k} Helfer.";
        }

        /// <summary>
        /// K-Means Clustering Algorithmus
        ///
        /// Idee: Teile n Punkte in k Gruppen auf, sodass die Punkte innerhalb
        ///       einer Gruppe möglichst nahe beieinander liegen.
        ///
        /// Ablauf:
        ///   1. Wähle k zufällige Personen als Start-Mittelpunkte (Zentren)
        ///   2. Wiederhole:
        ///      a) Weise jede Person dem nächsten Zentrum zu (→ Cluster)
        ///      b) Berechne die Zentren neu als Durchschnitt aller Personen im Cluster
        ///      c) Wenn sich nichts mehr ändert → fertig (konvergiert)
        ///
        /// Ergebnis: Array wo für jede Person steht, zu welchem Cluster (0 bis k-1) sie gehört
        /// </summary>
        private int[] KMeans(List<Person> persons, int k)
        {
            int n = persons.Count;
            int[] assignment = new int[n]; // Cluster-Zuordnung pro Person
            Random rnd = new();

            // --- Schritt 1: Zufällige Startpunkte wählen ---
            // Wir nehmen k zufällige Personen als initiale Cluster-Zentren
            double[] cx = new double[k]; // Zentrum-Longitude pro Cluster
            double[] cy = new double[k]; // Zentrum-Latitude pro Cluster

            var indices = Enumerable.Range(0, n).OrderBy(_ => rnd.Next()).Take(k).ToList();
            for (int i = 0; i < k; i++)
            {
                cx[i] = persons[indices[i]].Longitude;
                cy[i] = persons[indices[i]].Latitude;
            }

            // --- Schritt 2: Iterieren bis sich nichts mehr ändert ---
            for (int iter = 0; iter < 100; iter++)
            {
                bool changed = false;

                // Schritt 2a: Jede Person dem nächstgelegenen Zentrum zuweisen
                // Wir berechnen die Distanz zu jedem Zentrum und wählen das nächste
                for (int i = 0; i < n; i++)
                {
                    double bestDist = double.MaxValue;
                    int bestCluster = 0;

                    for (int c = 0; c < k; c++)
                    {
                        // Euklidische Distanz (quadriert reicht zum Vergleichen)
                        double dx = persons[i].Longitude - cx[c];
                        double dy = persons[i].Latitude - cy[c];
                        double dist = dx * dx + dy * dy;

                        if (dist < bestDist)
                        {
                            bestDist = dist;
                            bestCluster = c;
                        }
                    }

                    if (assignment[i] != bestCluster)
                    {
                        assignment[i] = bestCluster;
                        changed = true;
                    }
                }

                // Wenn keine Person das Cluster gewechselt hat → Algorithmus ist fertig
                if (!changed) break;

                // Schritt 2b: Zentren neu berechnen
                // Neues Zentrum = Durchschnitt (Mittelwert) aller Lon/Lat im Cluster
                for (int c = 0; c < k; c++)
                {
                    double sumX = 0, sumY = 0;
                    int count = 0;

                    for (int i = 0; i < n; i++)
                    {
                        if (assignment[i] == c)
                        {
                            sumX += persons[i].Longitude;
                            sumY += persons[i].Latitude;
                            count++;
                        }
                    }

                    if (count > 0)
                    {
                        cx[c] = sumX / count;
                        cy[c] = sumY / count;
                    }
                }
            }

            return assignment;
        }

        // ===== Aufgabe 4: Routenplanung =====

        // Klick auf die Karte setzt den Startpunkt für einen Helfer
        private void MapCanvas_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (!int.TryParse(TbRouteHelfer.Text, out int helferNr) || helferNr < 1)
                return;

            int helferIndex = helferNr - 1;
            Point clickPos = e.GetPosition(MapCanvas);

            helperStartPoints[helferIndex] = clickPos;
            Brush color = HelperColors[helferIndex % HelperColors.Length];

            // Kreuz als Startpunkt-Markierung zeichnen
            MapCanvas.Children.Add(new Line
            {
                X1 = clickPos.X - 8, Y1 = clickPos.Y - 8,
                X2 = clickPos.X + 8, Y2 = clickPos.Y + 8,
                Stroke = color, StrokeThickness = 3
            });
            MapCanvas.Children.Add(new Line
            {
                X1 = clickPos.X + 8, Y1 = clickPos.Y - 8,
                X2 = clickPos.X - 8, Y2 = clickPos.Y + 8,
                Stroke = color, StrokeThickness = 3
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

            // Alle Pixel-Positionen der Personen dieses Helfers sammeln
            var points = new List<Point>();
            for (int i = 0; i < currentPersons.Count; i++)
            {
                if (clusterAssignment[i] == helferIndex)
                    points.Add(mapper.GeoToPixel(currentPersons[i].Longitude, currentPersons[i].Latitude));
            }

            if (points.Count == 0)
            {
                TbStatus.Text = "Keine Personen für diesen Helfer.";
                return;
            }

            // Kürzesten Weg berechnen (siehe Kommentare in der Methode)
            var route = NearestNeighborRoute(helperStartPoints[helferIndex], points);

            // Route als Linien in der Helfer-Farbe zeichnen
            Brush color = HelperColors[helferIndex % HelperColors.Length];
            for (int i = 0; i < route.Count - 1; i++)
            {
                MapCanvas.Children.Add(new Line
                {
                    X1 = route[i].X, Y1 = route[i].Y,
                    X2 = route[i + 1].X, Y2 = route[i + 1].Y,
                    Stroke = color, StrokeThickness = 2
                });
            }

            TbStatus.Text = $"Route für Helfer {helferNr} berechnet ({points.Count} Stationen).";
        }

        /// <summary>
        /// Nearest-Neighbor Algorithmus (Greedy-Lösung für das Travelling-Salesman-Problem)
        ///
        /// Idee: Starte beim Startpunkt und gehe immer zum nächstgelegenen Punkt
        ///       der noch nicht besucht wurde. Das ist nicht die perfekte Lösung,
        ///       aber eine gute und schnelle Annäherung.
        ///
        /// Ablauf:
        ///   1. Beginne beim Startpunkt
        ///   2. Finde unter allen noch nicht besuchten Punkten den nächsten
        ///   3. Gehe dorthin und markiere ihn als besucht
        ///   4. Wiederhole ab 2 bis alle Punkte besucht sind
        ///
        /// Ergebnis: Liste von Punkten in der Reihenfolge wie sie besucht werden
        /// </summary>
        private List<Point> NearestNeighborRoute(Point start, List<Point> points)
        {
            var route = new List<Point> { start };
            var remaining = new List<Point>(points);

            Point current = start;
            while (remaining.Count > 0)
            {
                // Den Punkt finden der am nächsten zum aktuellen Punkt liegt
                double bestDist = double.MaxValue;
                int bestIdx = 0;

                for (int i = 0; i < remaining.Count; i++)
                {
                    // Euklidische Distanz (quadriert reicht für den Vergleich)
                    double dx = current.X - remaining[i].X;
                    double dy = current.Y - remaining[i].Y;
                    double dist = dx * dx + dy * dy;

                    if (dist < bestDist)
                    {
                        bestDist = dist;
                        bestIdx = i;
                    }
                }

                // Zum nächsten Punkt gehen und ihn aus der Liste entfernen
                current = remaining[bestIdx];
                route.Add(current);
                remaining.RemoveAt(bestIdx);
            }

            return route;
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
