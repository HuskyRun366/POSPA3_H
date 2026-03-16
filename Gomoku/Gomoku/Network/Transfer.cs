using System.IO;
using System.Net.Sockets;
using System.Xml.Serialization;

namespace Gomoku.Network
{
    // Verwaltet eine TCP-Verbindung und sendet/empfängt MSG-Objekte als XML
    public class Transfer
    {
        private TcpClient client;
        private Receiver receiver;
        private NetworkStream stream;
        private StreamReader reader;
        private StreamWriter writer;
        private XmlSerializer xml = new XmlSerializer(typeof(MSG));
        private bool running = true;

        public Transfer(TcpClient c, Receiver r)
        {
            client = c;
            receiver = r;
            stream = client.GetStream();
            reader = new StreamReader(stream);
            writer = new StreamWriter(stream);
        }

        private Thread? t;

        public String? getIP()
        {
            if (client.Connected)
                return client.Client.RemoteEndPoint?.ToString();
            return null;
        }

        // Startet den Empfangs-Thread im Hintergrund
        public void Start()
        {
            t = new Thread(Run);
            t.IsBackground = true;
            t.Start();
        }

        public void Stop()
        {
            running = false;
            reader.Close();
            writer.Close();
            stream.Close();
            client.Close();
        }

        // Empfangsschleife - liest XML-Nachrichten zeilenweise
        private void Run()
        {
            String msg = "";
            while (running && client.Connected)
            {
                try
                {
                    String? line = reader.ReadLine();
                    if (line == null)
                        break;
                    if (line.Length > 0)
                    {
                        msg += line + "\n";
                        // Sobald eine vollständige MSG empfangen wurde
                        if (msg.Contains("</MSG>"))
                        {
                            StringReader sr = new StringReader(msg);
                            MSG m = (MSG)xml.Deserialize(sr)!;
                            receiver.ReceiveMessage(m, this);
                            receiver.AddDebugInfo(this, msg, false);
                            msg = "";
                        }
                    }
                }
                catch (Exception)
                {
                }
            }
            receiver.TransferDisconnected(this);
            stream.Close();
            client.Close();
            reader.Close();
            writer.Close();
        }

        // Sendet eine MSG als XML über die Verbindung
        public void Send(MSG m)
        {
            StringWriter sw = new StringWriter();
            xml.Serialize(sw, m);
            String msg = sw.ToString();
            receiver.AddDebugInfo(this, msg, true);
            writer.WriteLine(msg);
            writer.Flush();
        }
    }
}
