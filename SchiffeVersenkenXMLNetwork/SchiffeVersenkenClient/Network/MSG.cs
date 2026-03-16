using System.Xml.Serialization;

namespace SchiffeVersenkenClient.Network
{
    /// <summary>
    /// Nachricht die zwischen Client und Server per XML uebertragen wird.
    /// Type bestimmt was fuer eine Nachricht es ist (z.B. "SHOOT", "RESULT", "READY").
    /// X und Y sind Koordinaten (nur bei SHOOT relevant).
    /// Data enthaelt zusaetzliche Infos (z.B. "HIT", "MISS", "GAMEOVER").
    /// </summary>
    [XmlRoot("MSG")]
    public class MSG
    {
        // Art der Nachricht: "SHOOT", "RESULT", "READY"
        public string Type { get; set; } = "";

        // X-Koordinate (Spalte) fuer Schuesse
        public int X { get; set; }

        // Y-Koordinate (Zeile) fuer Schuesse
        public int Y { get; set; }

        // Zusaetzliche Daten, z.B. "HIT", "MISS", "HIT:GAMEOVER"
        public string Data { get; set; } = "";
    }
}
