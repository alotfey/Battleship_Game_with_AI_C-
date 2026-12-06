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


using System;
using System.Collections.Generic;
using Module8;

namespace CS3110_Module_8_Group3
{
    internal class ShipPlacer
    {
        private readonly Random random = new Random();
        private const int MaxAttempts = 100;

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

        // Checks whether a ship runs along an outside edge.
        private static bool IsEdgePlacement(int x, int y,
            Direction direction, int gridSize)
        {
            if (direction == Direction.Horizontal)
            {
                return y == 0 || y == gridSize - 1;
            }

            return x == 0 || x == gridSize - 1;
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

