using NetworkLib;
using System.Net.Sockets;
using System.Windows;

namespace PA3N_Server;

public partial class MainWindow : Window, Receiver
{
    TcpListener server = new TcpListener(System.Net.IPAddress.Any, 12345);
    List<Transfer> clients = new List<Transfer>();
    Dictionary<Transfer, int[,]> games = new Dictionary<Transfer, int[,]>();
    int gameCounter = 0;

    public MainWindow()
    {
        InitializeComponent();
        server.Start();

        ThreadPool.QueueUserWorkItem(o =>
        {
            while (true)
            {
                try
                {
                    TcpClient client = server.AcceptTcpClient();
                    Transfer t = new Transfer(client, this);
                    lock (clients) { clients.Add(t); }
                    t.Start();
                }
                catch { }
            }
        });
    }

    public void ReceiveMessage(MSG m, Transfer t)
    {
        if (m.type == MSG.Type.NEW)
        {
            int size = m.size;
            int mineCount = m.mines;
            int[,] field = new int[size, size];

            Random rng = new Random();
            int placed = 0;
            while (placed < mineCount)
            {
                int rx = rng.Next(size);
                int ry = rng.Next(size);
                if (field[rx, ry] != -1)
                {
                    field[rx, ry] = -1;
                    placed++;
                }
            }

            // Nachbarzahlen berechnen
            for (int x = 0; x < size; x++)
            {
                for (int y = 0; y < size; y++)
                {
                    if (field[x, y] == -1) continue;
                    int count = 0;
                    for (int dx = -1; dx <= 1; dx++)
                        for (int dy = -1; dy <= 1; dy++)
                        {
                            int nx = x + dx, ny = y + dy;
                            if (nx >= 0 && nx < size && ny >= 0 && ny < size && field[nx, ny] == -1)
                                count++;
                        }
                    field[x, y] = count;
                }
            }

            lock (games) { games[t] = field; }
            gameCounter++;
            t.Send(new MSG { type = MSG.Type.NEW, gameNumber = gameCounter });
        }
        else if (m.type == MSG.Type.PICK)
        {
            int[,]? field;
            lock (games)
            {
                if (!games.ContainsKey(t)) return;
                field = games[t];
            }

            int val = field[m.x, m.y];
            if (val == -1)
            {
                t.Send(new MSG { type = MSG.Type.EXPLODE, x = m.x, y = m.y });
            }
            else
            {
                t.Send(new MSG { type = MSG.Type.SAVE, x = m.x, y = m.y, value = val });
            }
        }
    }

    public void TransferDisconnected(Transfer t)
    {
        lock (clients) { clients.Remove(t); }
        lock (games) { games.Remove(t); }
    }

    public void AddDebugInfo(Transfer t, string m, bool sent) { }

    private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
    {
        server.Stop();
    }
}
