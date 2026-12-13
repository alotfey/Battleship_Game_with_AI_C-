// ============================================================================
// Program:     Multiplayer Battleship Game with AI -- Group 3 Player
// File:        ShipPlacer.cs
// Author:      Arnaldo Cruz-Sosa (Ahmed Lotfey - baseline version)
// Group:       Group 3 (Arnaldo Cruz-Sosa, Caleb Kequom, Ahmed Lotfey)
// Instructor:  Dr. Jessica Schwartz
// Course:      CS3110 - C# Programming, Baker College
// Assignment:  Group Programming Assignment - Group Final Game
// Date:        December 12, 2026
// Description: Randomly places ships within the grid without overlapping.
//              Places the battleship first with a preference for the left,
//              right, and bottom edges, away from the top two rows.
//              Retries unsuccessful placements and falls back to unrestricted
//              random placement when necessary.
// ============================================================================


using System;
using System.Collections.Generic;
using Module8;

namespace CS3110_Module_8_Group3
{
    internal class ShipPlacer
    {
        private readonly Random random = new Random();
        private const int MaxAttempts = 100;

        // Sequential players attack the top rows first, so the battleship
        // is kept out of this many rows at the top of the grid.
        private const int TopRowsToAvoid = 2;

        // Places the battleship first, followed by the remaining ships.
        public void PlaceShips(Ships ships, GameKnowledge knowledge)
        {
            if (ships == null || knowledge == null)
            {
                return;
            }

            List<Ship> orderedShips = new List<Ship>();

            foreach (Ship ship in ships._ships)
            {
                if (ship.ShipType == ShipTypes.Battleship)
                {
                    orderedShips.Insert(0, ship);
                }
                else
                {
                    orderedShips.Add(ship);
                }
            }

            for (int attempt = 0; attempt < MaxAttempts; attempt++)
            {
                knowledge.ClearOwnShipPositions();

                bool success = true;
                bool preferEdges = attempt < MaxAttempts / 2;

                foreach (Ship ship in orderedShips)
                {
                    bool useEdges = preferEdges &&
                        ship.ShipType == ShipTypes.Battleship;

                    if (!PlaceRandomly(ship, knowledge, useEdges))
                    {
                        success = false;
                        break;
                    }
                }

                if (success)
                {
                    return;
                }
            }

            knowledge.ClearOwnShipPositions();

            throw new InvalidOperationException(
                "Unable to place all ships on the grid.");
        }

        // Finds valid placements and randomly selects one.
        private bool PlaceRandomly(Ship ship, GameKnowledge knowledge,
            bool preferEdges)
        {
            List<(int X, int Y, Direction Orientation)> validPositions =
                new List<(int, int, Direction)>();

            for (int y = 0; y < knowledge.GridSize; y++)
            {
                for (int x = 0; x < knowledge.GridSize; x++)
                {
                    foreach (Direction direction in new[]
                    {
                        Direction.Horizontal,
                        Direction.Vertical
                    })
                    {
                        if (preferEdges &&
                            !IsEdgePlacement(x, y, direction, knowledge.GridSize))
                        {
                            continue;
                        }

                        if (Fits(ship, x, y, direction, knowledge))
                        {
                            validPositions.Add((x, y, direction));
                        }
                    }
                }
            }

            if (validPositions.Count == 0)
            {
                return false;
            }

            var selected = validPositions[random.Next(validPositions.Count)];

            Place(ship, selected.X, selected.Y,
                selected.Orientation, knowledge);

            return true;
        }

        // Checks whether a ship runs along the left, right, or bottom edge
        // and stays out of the top rows. The top edge is not used.
        private static bool IsEdgePlacement(int x, int y,
            Direction direction, int gridSize)
        {
            if (direction == Direction.Horizontal)
            {
                return y == gridSize - 1;
            }

            // A vertical ship starts at y and runs downward.
            return (x == 0 || x == gridSize - 1) && y >= TopRowsToAvoid;
        }

        // Checks grid boundaries and prevents overlapping ships.
        private static bool Fits(Ship ship, int startX, int startY,
            Direction direction, GameKnowledge knowledge)
        {
            for (int i = 0; i < ship.Length; i++)
            {
                int x = direction == Direction.Horizontal
                    ? startX + i : startX;

                int y = direction == Direction.Vertical
                    ? startY + i : startY;

                if (!knowledge.IsInsideGrid(x, y) ||
                    knowledge.IsOwnShip(x, y))
                {
                    return false;
                }
            }

            return true;
        }

        // Places the ship and records its occupied coordinates.
        private static void Place(Ship ship, int startX, int startY,
            Direction direction, GameKnowledge knowledge)
        {
            ship.Place(new Position(startX, startY), direction);

            for (int i = 0; i < ship.Length; i++)
            {
                int x = direction == Direction.Horizontal
                    ? startX + i : startX;

                int y = direction == Direction.Vertical
                    ? startY + i : startY;

                knowledge.AddOwnShipPosition(x, y);
            }
        }
    }
}

