using Gomoku.Model;

namespace Gomoku.Controller
{
    // Austauschbares Controller-Interface (MVC-Pattern)
    // Jeder Spielmodus implementiert dieses Interface
    public interface IGameController
    {
        // Wird aufgerufen wenn ein Spieler auf eine Zelle klickt
        void CellClicked(int row, int col);

        // Spiel starten mit dem gegebenen Board
        void StartGame(Board board);

        // Aufräumen (z.B. Netzwerkverbindungen schließen)
        void Stop();
    }
}
