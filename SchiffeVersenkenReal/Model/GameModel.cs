using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;
using System.Windows;

namespace SchiffeVersenkenReal.Model
{
    public enum GAMESTATE
    {
        PLACE,
        PLAY,
        END
    }
    public class GameModel
    {
        public Brett ownBrett = new();
        public Brett enemyBrett = new();
        public GAMESTATE currentPhase { get; set; } = GAMESTATE.PLACE;
        public bool isMyTurn {  get; set; } = true;

        public GameModel() { }

        public void PlaceShips(List<Vector2> points)
        {
                var schiff = new Schiff();
                ownBrett.placeShip(schiff, points);

                if(ownBrett.Schiffe.Count == 10) { currentPhase = GAMESTATE.PLAY; }
        }

        public bool Shoot(int x, int y)
        {
            var hit = enemyBrett.attack(x, y);
            isMyTurn = false;
            if(enemyBrett.AllShipsSunk()) { currentPhase= GAMESTATE.END; }
            return hit;
        }

        public bool ReceiveShoot(int x, int y)
        {
            var hit = ownBrett.attack(x, y);
            isMyTurn = false;
            if (ownBrett.AllShipsSunk()) { currentPhase = GAMESTATE.END; }
            return hit;
        }
    }
}
