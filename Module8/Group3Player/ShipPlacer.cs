// ============================================================================
// Program:     Multiplayer Battleship Game with AI -- Group 3 Player
// File:        ShipPlacer.cs
// Author:      Ahmed Lotfey (baseline version)
// Group:       Group 3 (Arnaldo Cruz-Sosa, Caleb Kequom, Ahmed Lotfey)
// Instructor:  Dr. Jessica Schwartz
// Course:      CS3110 - C# Programming, Baker College
// Assignment:  Group Programming Assignment - Group Preliminary Game
// Date:        December 6, 2026
// Description: Places the ships of the Group 3 player. This baseline version
//              uses the ordered placement from the group design document: it
//              places each ship at the first position where it fits. It is
//              always valid, so the player runs in the test rig. Arnaldo
//              replaces the body of PlaceShips with the random placement
//              that gives the battleship priority.
// ============================================================================

using Module8;

namespace CS3110_Module_8_Group3
{
    /// <summary>
    /// Chooses a valid position and direction for every ship and records our
    /// own ship positions in GameKnowledge.
    /// </summary>
    internal class ShipPlacer
    {
        /// <summary>
        /// Places every ship in the collection inside the grid without
        /// overlapping, and records each position in the knowledge.
        /// </summary>
        /// <param name="ships">The ships to place.</param>
        /// <param name="knowledge">The shared game knowledge.</param>
        public void PlaceShips(Ships ships, GameKnowledge knowledge)
        {
            if (ships == null || knowledge == null)
            {
                return;
            }

            knowledge.ClearOwnShipPositions();

            foreach (Ship ship in ships._ships)
            {
                PlaceAtFirstFit(ship, knowledge);
            }
        }

        /// <summary>
        /// Scans the grid from the bottom row upward and places the ship at
        /// the first position and direction where it fits.
        /// </summary>
        private static void PlaceAtFirstFit(Ship ship, GameKnowledge knowledge)
        {
            for (int y = knowledge.GridSize - 1; y >= 0; y--)
            {
                for (int x = 0; x < knowledge.GridSize; x++)
                {
                    if (Fits(ship, x, y, Direction.Horizontal, knowledge))
                    {
                        Place(ship, x, y, Direction.Horizontal, knowledge);
                        return;
                    }

                    if (Fits(ship, x, y, Direction.Vertical, knowledge))
                    {
                        Place(ship, x, y, Direction.Vertical, knowledge);
                        return;
                    }
                }
            }
        }

        /// <summary>
        /// Returns true when every position of the ship is inside the grid
        /// and none of them is already used by another of our ships.
        /// </summary>
        private static bool Fits(Ship ship, int startX, int startY, Direction direction,
            GameKnowledge knowledge)
        {
            for (int i = 0; i < ship.Length; i++)
            {
                int x = (direction == Direction.Horizontal) ? startX + i : startX;
                int y = (direction == Direction.Vertical) ? startY + i : startY;

                if (!knowledge.IsInsideGrid(x, y) || knowledge.IsOwnShip(x, y))
                {
                    return false;
                }
            }

            return true;
        }

        /// <summary>
        /// Places the ship and records each of its positions.
        /// </summary>
        private static void Place(Ship ship, int startX, int startY, Direction direction,
            GameKnowledge knowledge)
        {
            // Ship.Place changes the Position it receives, so it gets its own copy.
            ship.Place(new Position(startX, startY), direction);

            for (int i = 0; i < ship.Length; i++)
            {
                int x = (direction == Direction.Horizontal) ? startX + i : startX;
                int y = (direction == Direction.Vertical) ? startY + i : startY;
                knowledge.AddOwnShipPosition(x, y);
            }
        }
    }
}
