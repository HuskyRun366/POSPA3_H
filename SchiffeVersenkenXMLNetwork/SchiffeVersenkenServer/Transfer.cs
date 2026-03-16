using System.Net.Sockets;
using System.Xml.Serialization;

namespace SchiffeVersenkenServer
{
    /// <summary>
    /// Verwaltet eine TCP-Verbindung zu einem Client.
    /// Sendet und empfaengt MSG-Objekte als XML.
    /// Gleiche Logik wie beim Client.
    /// </summary>
    public class Transfer
    {
        private TcpClient client;
        private Receiver receiver;
        private NetworkStream stream;
        private StreamReader reader;
        private StreamWriter writer;
        private XmlSerializer xml = new XmlSerializer(typeof(MSG));
        private bool running = true;
        private Thread? t;

        public Transfer(TcpClient c, Receiver r)
        {
            client = c;
            receiver = r;
            stream = client.GetStream();
            reader = new StreamReader(stream);
            writer = new StreamWriter(stream);
        }

        public string? GetIP()
        {
            if (client.Connected)
                return client.Client.RemoteEndPoint?.ToString();
            return null;
        }

        // Startet den Empfangs-Thread
        public void Start()
        {
            t = new Thread(Run);
            t.IsBackground = true;
            t.Start();
        }

        // Stoppt die Verbindung
        public void Stop()
        {
            running = false;
            try
            {
                reader.Close();
                writer.Close();
                stream.Close();
                client.Close();
            }
            catch (Exception) { }
        }

        // Empfangsschleife
        private void Run()
        {
            string msg = "";
            while (running && client.Connected)
            {
                try
                {
                    string? line = reader.ReadLine();
                    if (line == null) break;

                    if (line.Length > 0)
                    {
                        msg += line + "\n";

                        // Komplette XML-Nachricht empfangen?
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
                    break;
                }
            }

            receiver.TransferDisconnected(this);
            try
            {
                stream.Close();
                client.Close();
                reader.Close();
                writer.Close();
            }
            catch (Exception) { }
        }

        // Sendet eine MSG als XML
        public void Send(MSG m)
        {
            StringWriter sw = new StringWriter();
            xml.Serialize(sw, m);
            string msg = sw.ToString();
            receiver.AddDebugInfo(this, msg, true);
            writer.WriteLine(msg);
            writer.Flush();
        }
    }
}
