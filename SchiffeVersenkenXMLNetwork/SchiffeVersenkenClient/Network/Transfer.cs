using System.IO;
using System.Net.Sockets;
using System.Xml.Serialization;

namespace SchiffeVersenkenClient.Network
{
    /// <summary>
    /// Verwaltet eine TCP-Verbindung und sendet/empfaengt MSG-Objekte als XML.
    /// Laeuft in einem eigenen Hintergrund-Thread fuer das Empfangen.
    /// </summary>
    public class Transfer
    {
        private TcpClient client;           // Die TCP-Verbindung
        private Receiver receiver;          // Wer die Nachrichten bekommt
        private NetworkStream stream;       // Der Netzwerk-Stream
        private StreamReader reader;        // Zum Lesen von Text
        private StreamWriter writer;        // Zum Schreiben von Text
        private XmlSerializer xml = new XmlSerializer(typeof(MSG)); // Serialisiert MSG zu XML
        private bool running = true;        // Steuert die Empfangsschleife
        private Thread? t;                  // Der Empfangs-Thread

        /// <summary>
        /// Erstellt einen neuen Transfer mit einer bestehenden TCP-Verbindung.
        /// </summary>
        public Transfer(TcpClient c, Receiver r)
        {
            client = c;
            receiver = r;
            stream = client.GetStream();
            reader = new StreamReader(stream);
            writer = new StreamWriter(stream);
        }

        /// <summary>
        /// Gibt die IP-Adresse des verbundenen Partners zurueck.
        /// </summary>
        public string? GetIP()
        {
            if (client.Connected)
                return client.Client.RemoteEndPoint?.ToString();
            return null;
        }

        /// <summary>
        /// Startet den Empfangs-Thread im Hintergrund.
        /// </summary>
        public void Start()
        {
            t = new Thread(Run);
            t.IsBackground = true;
            t.Start();
        }

        /// <summary>
        /// Stoppt die Verbindung und schliesst alle Streams.
        /// </summary>
        public void Stop()
        {
            running = false;
            reader.Close();
            writer.Close();
            stream.Close();
            client.Close();
        }

        /// <summary>
        /// Empfangsschleife: Liest Zeilen bis ein komplettes MSG-XML empfangen wurde.
        /// </summary>
        private void Run()
        {
            string msg = "";
            while (running && client.Connected)
            {
                try
                {
                    // Zeile fuer Zeile lesen
                    string? line = reader.ReadLine();
                    if (line == null)
                        break;

                    if (line.Length > 0)
                    {
                        // Zeile anhaengen (\n wird durch ReadLine entfernt)
                        msg += line + "\n";

                        // Pruefen ob die XML-Nachricht vollstaendig ist
                        if (msg.Contains("</MSG>"))
                        {
                            // XML in MSG-Objekt umwandeln
                            StringReader sr = new StringReader(msg);
                            MSG m = (MSG)xml.Deserialize(sr)!;

                            // Nachricht an den Receiver weiterleiten
                            receiver.ReceiveMessage(m, this);
                            receiver.AddDebugInfo(this, msg, false);
                            msg = "";
                        }
                    }
                }
                catch (Exception)
                {
                    // Fehler beim Lesen -> Schleife beenden
                    break;
                }
            }

            // Verbindung wurde getrennt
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

        /// <summary>
        /// Sendet eine MSG als XML ueber die Verbindung.
        /// </summary>
        public void Send(MSG m)
        {
            // MSG zu XML-String serialisieren
            StringWriter sw = new StringWriter();
            xml.Serialize(sw, m);
            string msg = sw.ToString();

            // Debug-Info und dann senden
            receiver.AddDebugInfo(this, msg, true);
            writer.WriteLine(msg);
            writer.Flush();
        }
    }
}
