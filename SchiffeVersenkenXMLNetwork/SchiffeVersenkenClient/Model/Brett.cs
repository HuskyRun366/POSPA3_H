using System.Collections.ObjectModel;
using System.Numerics;

namespace SchiffeVersenkenClient.Model
{
    /// <summary>
    /// Ein 10x10 Spielbrett mit Zellen und Schiffen.
    /// </summary>
    public class Brett
    {
        // Alle 100 Zellen des Bretts
        public ObservableCollection<Cell> CellList = [];

        // Alle platzierten Schiffe
        public ObservableCollection<Schiff> Schiffe = [];

        // Prueft ob alle Schiffe versenkt sind
        public bool AllShipsSunk() => Schiffe.All(s => s.isSunken());

        // Erstellt ein 10x10 Brett mit leeren Zellen
        public Brett()
        {
            for (int i = 0; i < 10; i++)
            {
                for (int j = 0; j < 10; j++)
                {
                    CellList.Add(new Cell(i, j));
                }
            }
        }

        // Platziert ein Schiff auf den angegebenen Positionen
        public void placeShip(Schiff schiff, List<Vector2> points)
        {
            foreach (var item in points)
            {
                var cell = GetCell((int)item.X, (int)item.Y);
                cell.state = CELLSTATE.SHIP;
                schiff.Points.Add(cell);
            }
            Schiffe.Add(schiff);
        }

        // Fuehrt einen Angriff auf eine Zelle aus, gibt true bei Treffer zurueck
        public bool attack(int x, int y)
        {
            var cell = GetCell(x, y);
            cell.state = cell.HasShip ? CELLSTATE.HIT : CELLSTATE.MISS;
            return cell.state == CELLSTATE.HIT;
        }

        // Sucht eine Zelle anhand von Spalte (x) und Zeile (y)
        public Cell GetCell(int x, int y)
        {
            return CellList.FirstOrDefault(c => c.Row == y && c.Column == x)!;
        }
    }
}
