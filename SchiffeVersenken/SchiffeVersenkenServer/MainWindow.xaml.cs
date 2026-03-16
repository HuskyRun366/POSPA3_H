using NetworkLib;
using System.Net.Sockets;
using System.Windows;


namespace SchiffeVersenkenServer  
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window, Receiver
    {
        List<Transfer> clientList = new List<Transfer>();
        TcpListener server = new TcpListener(System.Net.IPAddress.Any, 12345);
        int currentPlayer = -1;
        int ready = 0;
        public MainWindow()
        {
            InitializeComponent();
            server.Start();


            ThreadPool.QueueUserWorkItem(o =>
            {
                while (true)
                {
                    TcpClient client = null;

                    try
                    {
                        client = server.AcceptTcpClient();
                        Transfer t = new Transfer(client, this);
                        clientList.Add(t);
                        //    Dispatcher.Invoke(() => { protocolBox.Items.Add(((IPEndPoint)client.Client.RemoteEndPoint).Address + " connected"); });
                        t.Start();

                        lock (clientList)
                        {
                            if (clientList.Count == 2)
                            {
                                foreach (Transfer c in clientList)
                                {
                                    c.Send(new MSG { type = MSG.Type.AlleDa });
                                }
                            }
                        }
                    }

                    catch (Exception ex)
                    {

                    }
                }
            });
        }

        public void AddDebugInfo(Transfer t, string m, bool sent)
        {
            return;
        }

        public void ReceiveMessage(MSG m, Transfer t)
        {
            if (m.type == MSG.Type.Bereit)
            {
                ready++;
                if (ready == 2)
                {
                    currentPlayer = new Random().Next(0, 2);
                    clientList[currentPlayer].Send(new MSG { type = MSG.Type.Spielerwahl, duBistStart = true });
                    clientList[currentPlayer == 0 ? 1 : 0].Send(new MSG { type = MSG.Type.Spielerwahl, duBistStart = false });
                }
            }
            else if (m.type == MSG.Type.Zug)
            {
                clientList[currentPlayer == 0 ? 1 : 0].Send(m);
            }
            else if (m.type == MSG.Type.Antwort)
            {
                clientList[currentPlayer].Send(m);
                currentPlayer = currentPlayer == 0 ? 1 : 0;
            }
        }

        public void TransferDisconnected(Transfer t)
        {
            ready--;
        }

        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            server.Stop();
        }
    }
}