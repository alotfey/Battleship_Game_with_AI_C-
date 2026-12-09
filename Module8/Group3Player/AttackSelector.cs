// ============================================================================
// Program:     Multiplayer Battleship Game with AI -- Group 3 Player
// File:        AttackSelector.cs
// Author:      Ahmed Lotfey (baseline version)
// Group:       Group 3 (Arnaldo Cruz-Sosa, Caleb Kequom, Ahmed Lotfey)
// Instructor:  Dr. Jessica Schwartz
// Course:      CS3110 - C# Programming, Baker College
// Assignment:  Group Programming Assignment - Group Preliminary Game
// Date:        December 6, 2026
// Description: Chooses the position that the Group 3 player attacks. This
//              baseline version selects a random position that has not been
//              attacked and does not contain one of our own ships. It never
//              repeats a shot, so the player runs in the test rig. Caleb
//              replaces the body of ChooseTarget with the Hunt and Target
//              algorithm from the group design document.
// ============================================================================

using System;
using System.Collections.Generic;
using Module8;

namespace CS3110_Module_8_Group3
{
    /// <summary>
    /// Reads GameKnowledge and returns the next position to attack.
    /// </summary>
    internal class AttackSelector
    {
        private static readonly Random Random = new Random();

        /// <summary>
        /// Chooses the next position to attack. It always returns a position.
        /// </summary>
        /// <param name="knowledge">The shared game knowledge.</param>
        /// <returns>The position to attack.</returns>
        public Position ChooseTarget(GameKnowledge knowledge)
        {
            if (knowledge == null)
            {
                return new Position(0, 0);
            }

            // Target Mode:
            foreach (KeyValuePair<int, List<Position>> opponentHits in knowledge.PreviousHits)
            {
                if (TryConnectedHit(opponentHits.Value, knowledge, out Position target))
                {
                    return target;
                }

                foreach (Position hit in opponentHits.Value)
                {
                    // Check above, below, left, and right.
                    int[,] directions =
                    {
                        {0, -1},
                        {0, 1},
                        {-1, 0},
                        {1, 0}
                    };

                    for (int i = 0; i < directions.GetLength(0); i++)
                    {
                        int x = hit.X + directions[i, 0];
                        int y = hit.Y + directions[i, 1];

                        // Only attack a valid, untried position.
                        if (knowledge.IsAvailable(x, y))
                        {
                            return new Position(x, y);
                        }
                    }
                }
            }

            List<Position> available = new List<Position>();
            Position fallback = null;

            for (int x = 0; x < knowledge.GridSize; x++)
            {
                for (int y = 0; y < knowledge.GridSize; y++)
                {
                    if (knowledge.IsAvailable(x, y))
                    {
                        available.Add(new Position(x, y));
                    }
                    else if (fallback == null && !knowledge.IsOwnShip(x, y))
                    {
                        // An attacked position that is not our own ship.
                        fallback = new Position(x, y);
                    }
                }
            }

            if (available.Count > 0)
            {
                return available[Random.Next(available.Count)];
            }

            // No new position is left. Repeating an old shot changes nothing
            // and keeps us from firing at our own ships.
            return fallback ?? new Position(0, 0);
        }

        private bool TryConnectedHit(List<Position> hits, GameKnowledge knowledge, out Position target)
        {
            target = null;

            // Keeps track of hits we have already examined.
            List<Position> checkedHits = new List<Position>();

            foreach (Position hit in hits)
            {
                if (ContainsPosition(checkedHits, hit.X, hit.Y))
                {
                    continue;
                }

                List<Position> connectedHits = new List<Position>();
                connectedHits.Add(hit);
                checkedHits.Add(hit);

                // Find all hits connected horizontally or vertically.
                for (int i = 0; i < connectedHits.Count; i++)
                {
                    Position current = connectedHits[i];

                    int[,] directions =
                    {
                        {0, -1},
                        {0, 1},
                        {-1, 0},
                        {1, 0}
                    };

                    for (int d = 0; d < directions.GetLength(0); d++)
                    {
                        int x = current.X + directions[d, 0];
                        int y = current.Y + directions[d, 1];

                        if (ContainsPosition(hits, x, y) && !ContainsPosition(checkedHits, x, y))
                        {
                            Position connected = new Position(x, y);

                            connectedHits.Add(connected);
                            checkedHits.Add(connected);
                        }
                    }
                }

                // At least two connected hits are needed.
                if (connectedHits.Count < 2)
                {
                    continue;
                }

                // Check whether all hits share the same row.
                bool horizontal = true;

                foreach (Position connected in connectedHits)
                {
                    if (connected.Y != connectedHits[0].Y)
                    {
                        horizontal = false;
                        break;
                    }
                }

                // Check whether all hits share the same column.
                bool vertical = true;

                foreach (Position connected in connectedHits)
                {
                    if (connected.X != connectedHits[0].X)
                    {
                        vertical = false;
                        break;
                    }
                }

                // Target the ends of a horizontal group.
                if (horizontal)
                {
                    int left = connectedHits[0].X;
                    int right = connectedHits[0].X;
                    int y = connectedHits[0].Y;

                    foreach (Position connected in connectedHits)
                    {
                        left = Math.Min(left, connected.X);
                        right = Math.Max(right, connected.X);
                    }

                    if (knowledge.IsAvailable(left - 1, y))
                    {
                        target = new Position(left - 1, y);
                        return true;
                    }

                    if (knowledge.IsAvailable(right + 1, y))
                    {
                        target = new Position(right + 1, y);
                        return true;
                    }
                }

                // Target the ends of a vertical group.
                if (vertical)
                {
                    int top = connectedHits[0].Y;
                    int bottom = connectedHits[0].Y;
                    int x = connectedHits[0].X;

                    foreach (Position connected in connectedHits)
                    {
                        top = Math.Min(top, connected.Y);
                        bottom = Math.Max(bottom, connected.Y);
                    }

                    if (knowledge.IsAvailable(x, top - 1))
                    {
                        target = new Position(x, top - 1);
                        return true;
                    }

                    if (knowledge.IsAvailable(x, bottom + 1))
                    {
                        target = new Position(x, bottom + 1);
                        return true;
                    }
                }
            }

            return false;
        }

        private bool ContainsPosition(List<Position> positions, int x, int y)
        {
            foreach (Position position in positions)
            {
                if (position.X == x && position.Y == y)
                {
                    return true;
                }
            }

            return false;
        }
    }
}
