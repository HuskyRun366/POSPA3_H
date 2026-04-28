using GraphControl;
using LinqToDB;
using LinqToDB.Data;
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
using static System.Net.Mime.MediaTypeNames;
using LinqToDB;
using DataModel;
using System.Diagnostics;

namespace IPGraph
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public static CUsersClemensSourceReposIpGraphRoutingDbDb db = new CUsersClemensSourceReposIpGraphRoutingDbDb(
            new DataOptions<CUsersClemensSourceReposIpGraphRoutingDbDb>(
           new DataOptions()
            .UseConnectionString("SQLite.MS", "Data Source=Routing.db;")));

        public MainWindow()
        {

            InitializeComponent();


            /*Node a = new Node();
            a.Colors.Add(Colors.Blue);
            a.Colors.Add(Colors.Green);
            a.Text = "A";
            test.Nodes.Add(a);
            Node b = new Node();
            b.Colors.Add(Colors.Red);
            b.Colors.Add(Colors.Green);
            b.Colors.Add(Colors.Yellow);
            b.Colors.Add(Colors.Gainsboro);
            b.Text = "123.111.123.111";
            test.Nodes.Add(b);
            Node c = new Node();
            c.Colors.Add(Colors.Blue);
            test.Nodes.Add(c);
            c.Text = "C";
            Node d = new Node();
            test.Nodes.Add(d);
            Node e = new Node();
            e.Colors.Add(Colors.Blue);
            e.Colors.Add(Colors.Green);
            test.Nodes.Add(e);
            Edge e1 = new Edge();
            e1.First = a;
            e1.Second = b;
            e1.Text = "ABC";
            test.Edges.Add(e1);
            Edge e2 = new Edge();
            e2.First = a;
            e2.Second = e;
            e2.Text = "123";
            test.Edges.Add(e2);
            Edge e3 = new Edge();
            e3.First = c;
            e3.Second = e;
            e3.Text = "111";
            test.Edges.Add(e3);*/


            var curry = db.Routers;

            var curry2 = db.Connections;
            Dictionary<long?, Node> dic = new Dictionary<long?, Node>();
            foreach (var rout in curry)
            {
                Node x = new Node();
                x.Text = (rout as Router).City.ToString();
                x.Colors.Add(Colors.Blue);
                test.Nodes.Add(x);
                dic.Add((rout as Router).Id, x);

            }
            ;

            foreach (var con in curry2)
            {
                Edge o = new Edge();
                var curr1 = dic[(con as Connection).Endpoint1];
                var curr2 = dic[(con as Connection).Endpoint2];
                o.First = curr1;
                o.Second = curr2;
                o.Text = (con as Connection).TransmissionTime.ToString();
                test.Edges.Add(o);

            }
        }

        private void test_StartChanged(object sender, RoutedEventArgs e)
        {

            Node neu = (sender as Graph).Start;
            Graph g = (Graph)sender;
            //if (g == null) return;
            foreach (var item in g.Nodes)
            {
                if (item != g.Start || item != g.End)
                    item.Colors.Add(Colors.Blue);
            }
            neu.Colors.Clear();
            neu.Colors.Add(Colors.Red);

        }
        private void test_EndChanged(object sender, RoutedEventArgs e)
        { 
            Graph g = (Graph)sender;
            Node neu = g.End;

            foreach (var item in g.Nodes)
            {
                if (item != g.Start || item != g.End)
                    item.Colors.Add(Colors.Blue);
            }
            neu.Colors.Clear();
            neu.Colors.Add(Colors.Red);
            /*1  function Dijkstra(Graph, source):
 2
 3      for each vertex v in Graph.Vertices:
 4          dist[v] ← INFINITY
 5          prev[v] ← UNDEFINED
 6          add v to Q
 7      dist[source] ← 0
 8
 9      while Q is not empty:
10          u ← vertex in Q with minimum dist[u]
11          Q.remove(u)
12
13          for each edge (u, v) in Graph:
14              alt ← dist[u] + Graph.Distance(u, v)
15              if alt < dist[v]:
16                  dist[v] ← alt
17                  prev[v] ← u
18
19      return dist[], prev[]*/
            Dictionary<Node, Dictionary<Node, double>> graphs = new();

            // alle Knoten anlegen
            foreach (var node in g.Nodes)
            {
                graphs[node] = new Dictionary<Node, double>();
            }

            // Kanten eintragen
            foreach (Edge edge in g.Edges)
            {
                if (!double.TryParse(edge.Text, out var weight))
                    continue; // oder Exception werfen

                graphs[edge.First][edge.Second] = weight;

                // Falls ungerichtet:
                graphs[edge.Second][edge.First] = weight;
            }

            Dictionary<Node,double> dist = new();
            Dictionary<Node,Node?> prev = new();
            List<Node> all = new();
            PriorityQueue<Node, double> prio = new();
            // ab da dijkstra
            prio.Enqueue(g.Start, 0);

            foreach (var item in graphs.Keys)
            {
                //dist
                dist[item] = double.PositiveInfinity;
                prev[item] = null;
                //prio.Enqueue(item, dist[item]);
            }
            dist[g.Start] = 0;
            


            while (prio.Count > 0) 
            { 
                //var u = dist.OrderBy((s) => s.Value).First();
                var u = prio.Dequeue();

                foreach (var item in graphs[u])
                {
                        var alternativ = dist[u] + item.Value;
                        if(alternativ < dist[item.Key])
                        {
                            dist[item.Key] = alternativ;
                            prev[item.Key] = u;
                            prio.Enqueue(item.Key, alternativ);
                        }
                    
                }
            }

            if (double.IsPositiveInfinity(dist[g.End]))
            {
                MessageBox.Show("Kein Pfad gefunden.");
                return;
            }

            Stack<Node> weg = new();
            for (Node? n = g.End; n is not null; n = prev[n])
            {
                weg.Push(n);
            }

            foreach (var item in g.Edges)
            {
                if(weg.Contains(item.First))
                {
                    item.First.Colors.Add(Colors.Pink);
                }
                if (weg.Contains(item.Second))
                {
                    item.Second.Colors.Add(Colors.Pink);
                }
            }

        }
    }
}
