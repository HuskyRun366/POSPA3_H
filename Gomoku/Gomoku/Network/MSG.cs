using System.Xml.Serialization;

namespace Gomoku.Network
{
    // Nachricht für die Netzwerkkommunikation (wird als XML serialisiert)
    [XmlRoot("MSG")]
    public class MSG
    {
        // Art der Nachricht: "SETTINGS", "MOVE", "GAMEOVER"
        public string Type { get; set; } = "";
        public int Row { get; set; }
        public int Col { get; set; }
        public int BoardSize { get; set; }
    }
}
