using System.Numerics;

namespace SchiffeVersenkenClient.Model
{
    // Die drei Spielphasen
    public enum GAMESTATE
    {
        PLACE,  // Schiffe platzieren
        PLAY,   // Spielen (schiessen)
        END     // Spiel vorbei
    }

    /// <summary>
    /// Das Spielmodell verwaltet beide Bretter und den Spielzustand.
    /// </summary>
    public class GameModel
    {
        // Eigenes Brett (hier stehen unsere Schiffe)
        public Brett ownBrett = new();

        // Gegner-Brett (hier schiessen wir hin)
        public Brett enemyBrett = new();

        // Aktuelle Spielphase
        public GAMESTATE currentPhase { get; set; } = GAMESTATE.PLACE;

        // Sind wir gerade dran?
        public bool isMyTurn { get; set; } = true;

        public GameModel() { }

        // Platziert ein Schiff auf dem eigenen Brett
        // Wechselt zu PLAY wenn alle 10 Schiffe platziert sind
        public void PlaceShips(List<Vector2> points)
        {
            var schiff = new Schiff();
            ownBrett.placeShip(schiff, points);

            if (ownBrett.Schiffe.Count == 10) { currentPhase = GAMESTATE.PLAY; }
        }

        // Schiesst auf das Gegner-Brett (wir greifen an)
        public bool Shoot(int x, int y)
        {
            var hit = enemyBrett.attack(x, y);
            isMyTurn = false;
            if (enemyBrett.AllShipsSunk()) { currentPhase = GAMESTATE.END; }
            return hit;
        }

        // Empfaengt einen Schuss vom Gegner auf unser Brett
        public bool ReceiveShoot(int x, int y)
        {
            var hit = ownBrett.attack(x, y);
            isMyTurn = false;
            if (ownBrett.AllShipsSunk()) { currentPhase = GAMESTATE.END; }
            return hit;
        }
    }
}
