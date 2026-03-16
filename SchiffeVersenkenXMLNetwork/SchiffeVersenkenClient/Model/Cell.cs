namespace SchiffeVersenkenClient.Model
{
    // Moegliche Zustaende einer Zelle auf dem Spielfeld
    public enum CELLSTATE
    {
        HIT,    // Schiff wurde getroffen
        SHIP,   // Hier steht ein Schiff (nur eigenes Brett sichtbar)
        MISS,   // Daneben geschossen
        EMPTY   // Leere Zelle
    }

    /// <summary>
    /// Eine einzelne Zelle auf dem 10x10 Spielfeld.
    /// </summary>
    public class Cell
    {
        // Aktueller Zustand der Zelle
        public CELLSTATE state { get; set; } = CELLSTATE.EMPTY;

        // Zeile (0-9)
        public int Row { get; set; }

        // Spalte (0-9)
        public int Column { get; set; }

        // Ist wahr wenn ein Schiff auf dieser Zelle steht (auch wenn getroffen)
        public bool HasShip => state == CELLSTATE.SHIP || state == CELLSTATE.HIT;

        public Cell(int row, int column)
        {
            this.Row = row;
            this.Column = column;
        }
    }
}
