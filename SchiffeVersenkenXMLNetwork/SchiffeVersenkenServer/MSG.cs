using System.Xml.Serialization;

namespace SchiffeVersenkenServer
{
    /// <summary>
    /// Nachricht die zwischen Client und Server per XML uebertragen wird.
    /// Gleiche Klasse wie beim Client - muss identisch sein fuer die Serialisierung.
    /// </summary>
    [XmlRoot("MSG")]
    public class MSG
    {
        // Art der Nachricht: "SHOOT", "RESULT", "READY", "START"
        public string Type { get; set; } = "";

        // X-Koordinate (Spalte)
        public int X { get; set; }

        // Y-Koordinate (Zeile)
        public int Y { get; set; }

        // Zusaetzliche Daten
        public string Data { get; set; } = "";
    }
}
