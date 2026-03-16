using System.Net;
using System.Net.Sockets;

namespace SchiffeVersenkenServer
{
    /// <summary>
    /// Der Server wartet auf genau 2 Clients.
    /// Er leitet Nachrichten zwischen den Clients weiter.
    /// Wenn beide READY sind, schickt er das START-Signal.
    /// </summary>
    class GameServer : Receiver
    {
        // Die beiden Client-Verbindungen
        private Transfer? spieler1;
        private Transfer? spieler2;

        // Merkt sich ob ein Spieler bereit ist (alle Schiffe platziert)
        private bool spieler1Ready = false;
        private bool spieler2Ready = false;

        /// <summary>
        /// Startet den Server auf dem angegebenen Port.
        /// Wartet auf 2 Clients und startet deren Empfangs-Threads.
        /// </summary>
        public void Start(int port)
        {
            // TCP-Listener auf dem Port starten
            TcpListener listener = new TcpListener(IPAddress.Any, port);
            listener.Start();
            Console.WriteLine($"Server gestartet auf Port {port}.");
            Console.WriteLine("Warte auf Spieler 1...");

            // Spieler 1 verbinden
            TcpClient client1 = listener.AcceptTcpClient();
            spieler1 = new Transfer(client1, this);
            spieler1.Start();
            Console.WriteLine($"Spieler 1 verbunden: {spieler1.GetIP()}");
            Console.WriteLine("Warte auf Spieler 2...");

            // Spieler 2 verbinden
            TcpClient client2 = listener.AcceptTcpClient();
            spieler2 = new Transfer(client2, this);
            spieler2.Start();
            Console.WriteLine($"Spieler 2 verbunden: {spieler2.GetIP()}");
            Console.WriteLine("Beide Spieler verbunden! Warte auf Schiffsplatzierung...");
        }

        /// <summary>
        /// Nachricht von einem Client empfangen.
        /// Je nach Typ wird die Nachricht an den anderen Client weitergeleitet.
        /// </summary>
        public void ReceiveMessage(MSG m, Transfer t)
        {
            // Den anderen Spieler bestimmen
            Transfer? anderer = (t == spieler1) ? spieler2 : spieler1;

            switch (m.Type)
            {
                case "SHOOT":
                    // Schuss an den Gegner weiterleiten
                    Console.WriteLine($"Schuss von {t.GetIP()} auf ({m.X},{m.Y})");
                    anderer?.Send(m);
                    break;

                case "RESULT":
                    // Ergebnis an den Schuetzen zurueckleiten
                    Console.WriteLine($"Ergebnis von {t.GetIP()}: {m.Data}");
                    anderer?.Send(m);
                    break;

                case "READY":
                    // Spieler hat alle Schiffe platziert
                    if (t == spieler1)
                    {
                        spieler1Ready = true;
                        Console.WriteLine("Spieler 1 ist bereit!");
                    }
                    else
                    {
                        spieler2Ready = true;
                        Console.WriteLine("Spieler 2 ist bereit!");
                    }

                    // Dem anderen Spieler mitteilen dass der Gegner bereit ist
                    anderer?.Send(m);

                    // Wenn beide bereit sind: Startsignal senden
                    if (spieler1Ready && spieler2Ready)
                    {
                        Console.WriteLine("Beide Spieler bereit! Spiel startet!");

                        // Spieler 1 faengt an
                        spieler1?.Send(new MSG { Type = "START", Data = "YOUR_TURN" });
                        spieler2?.Send(new MSG { Type = "START", Data = "ENEMY_TURN" });
                    }
                    break;
            }
        }

        /// <summary>
        /// Ein Client hat die Verbindung getrennt.
        /// </summary>
        public void TransferDisconnected(Transfer t)
        {
            string name = (t == spieler1) ? "Spieler 1" : "Spieler 2";
            Console.WriteLine($"{name} hat die Verbindung getrennt.");
        }

        /// <summary>
        /// Debug-Ausgabe fuer gesendete/empfangene Nachrichten.
        /// </summary>
        public void AddDebugInfo(Transfer t, string m, bool sent)
        {
            // Nur den Typ ausgeben, nicht das ganze XML
            string richtung = sent ? ">>>" : "<<<";
            Console.WriteLine($"  {richtung} {t.GetIP()}: {m.Substring(0, Math.Min(m.Length, 80))}...");
        }
    }

    /// <summary>
    /// Einstiegspunkt: Startet den Server und wartet.
    /// </summary>
    class Program
    {
        static void Main(string[] args)
        {
            // Port aus Argument lesen, sonst Standard 5000
            int port = 5000;
            if (args.Length > 0)
            {
                int.TryParse(args[0], out port);
            }

            Console.WriteLine("=== Schiffe Versenken Server ===");

            // Server erstellen und starten
            GameServer server = new GameServer();
            server.Start(port);

            // Server laeuft bis Enter gedrueckt wird
            Console.WriteLine("\nDruecke Enter zum Beenden...");
            Console.ReadLine();
        }
    }
}
