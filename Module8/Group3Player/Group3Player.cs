// ============================================================================
// Program:     Multiplayer Battleship Game with AI -- Group 3 Player
// File:        Group3Player.cs
// Author:      Ahmed Lotfey
// Group:       Group 3 (Arnaldo Cruz-Sosa, Caleb Kequom, Ahmed Lotfey)
// Instructor:  Dr. Jessica Schwartz
// Course:      CS3110 - C# Programming, Baker College
// Assignment:  Group Programming Assignment - Group Final Game
// Date:        December 13, 2026
// Description: The Group 3 AI player. It is the only class that the test rig
//              sees. It implements the IPlayer interface and passes each
//              call to the class that owns that job: ShipPlacer places the
//              ships, AttackSelector chooses the target, and GameKnowledge
//              remembers what has happened in the game.
//
//              Safety net: the test rig removes a player that crashes or
//              returns an invalid placement. If ShipPlacer fails for any
//              reason, this class places the ships in order, which is the
//              fallback placement from the group design document.
// ============================================================================

using System;
using System.Collections.Generic;
using Module8;

namespace CS3110_Module_8_Group3
{
    /// <summary>
    /// The Group 3 player for the multiplayer Battleship test rig.
    /// </summary>
    internal class Group3Player : IPlayer
    {
        private const string DefaultName = "Group 3";

        private readonly GameKnowledge knowledge = new GameKnowledge();
        private readonly ShipPlacer placer = new ShipPlacer();
        private readonly AttackSelector selector = new AttackSelector();

        /// <summary>
        /// Creates the player with the default name.
        /// </summary>
        public Group3Player() : this(DefaultName)
        {
        }

        /// <summary>
        /// Creates the player with the given name.
        /// </summary>
        /// <param name="name">The name displayed by the test rig.</param>
        public Group3Player(string name)
        {
            Name = string.IsNullOrWhiteSpace(name) ? DefaultName : name;
        }

        /// <summary>The name of this player, displayed by the test rig.</summary>
        public string Name { get; }

        /// <summary>The index passed into StartNewGame.</summary>
        public int Index => knowledge.MyIndex;

        /// <summary>
        /// Resets all data from the previous game and places every ship.
        /// The test rig calls this once at the start of each game.
        /// </summary>
        /// <param name="playerIndex">Index of this player for this game.</param>
        /// <param name="gridSize">Size of the square grid for this game.</param>
        /// <param name="ships">The ships to place for this game.</param>
        public void StartNewGame(int playerIndex, int gridSize, Ships ships)
        {
            knowledge.Reset(playerIndex, gridSize, ships);

            try
            {
                placer.PlaceShips(ships, knowledge);
            }
            catch (Exception)
            {
                // A crash would remove our player from the game, so the
                // ordered placement below takes over.
            }

            if (!IsPlacementValid(ships, gridSize))
            {
                PlaceShipsInOrder(ships, gridSize);
            }

            // Read the final positions back from the ships, so the knowledge
            // knows exactly where our battleship is.
            knowledge.RecordOwnShips(ships);
        }

        /// <summary>
        /// Chooses the position that this player attacks on its turn.
        /// </summary>
        /// <returns>A position with an x, y coordinate.</returns>
        public Position GetAttackPosition()
        {
            Position target = selector.ChooseTarget(knowledge);

            // The selector always returns a position. This check only makes
            // sure that the test rig never receives null.
            return target ?? new Position(0, 0);
        }

        /// <summary>
        /// Checks the placement the same way the test rig does: every ship
        /// has positions, every position is inside the grid, and no two
        /// ships share a position.
        /// </summary>
        private static bool IsPlacementValid(Ships ships, int gridSize)
        {
            if (ships == null)
            {
                return true;
            }

            HashSet<string> used = new HashSet<string>();

            foreach (Ship ship in ships._ships)
            {
                Position[] positions = ship.Positions;
                if (positions == null || positions.Length != ship.Length)
                {
                    return false;
                }

                foreach (Position position in positions)
                {
                    bool insideGrid = position.X >= 0 && position.X < gridSize
                        && position.Y >= 0 && position.Y < gridSize;

                    // Add returns false when another ship already uses the position.
                    if (!insideGrid || !used.Add(GameKnowledge.ToKey(position.X, position.Y)))
                    {
                        return false;
                    }
                }
            }

            return true;
        }

        /// <summary>
        /// The fallback placement from the group design document. It places
        /// the ships from longest to shortest, each at the first position
        /// where it fits, scanning from the bottom row upward.
        /// </summary>
        private static void PlaceShipsInOrder(Ships ships, int gridSize)
        {
            if (ships == null)
            {
                return;
            }

            List<Ship> ordered = new List<Ship>(ships._ships);
            ordered.Sort((first, second) => second.Length.CompareTo(first.Length));

            HashSet<string> used = new HashSet<string>();

            foreach (Ship ship in ordered)
            {
                ship.Reset();
                PlaceAtFirstFit(ship, gridSize, used);
            }
        }

        /// <summary>
        /// Places one ship at the first position and direction where it fits
        /// and marks its positions as used.
        /// </summary>
        private static void PlaceAtFirstFit(Ship ship, int gridSize, HashSet<string> used)
        {
            Direction[] directions = { Direction.Horizontal, Direction.Vertical };

            for (int y = gridSize - 1; y >= 0; y--)
            {
                for (int x = 0; x < gridSize; x++)
                {
                    foreach (Direction direction in directions)
                    {
                        if (!Fits(ship, x, y, direction, gridSize, used))
                        {
                            continue;
                        }

                        // Ship.Place changes the Position it receives, so it gets its own copy.
                        ship.Place(new Position(x, y), direction);

                        foreach (Position position in ship.Positions)
                        {
                            used.Add(GameKnowledge.ToKey(position.X, position.Y));
                        }
                        return;
                    }
                }
            }
        }

        /// <summary>
        /// Returns true when the whole ship is inside the grid and does not
        /// touch a position that another ship already uses.
        /// </summary>
        private static bool Fits(Ship ship, int startX, int startY, Direction direction,
            int gridSize, HashSet<string> used)
        {
            for (int i = 0; i < ship.Length; i++)
            {
                int x = (direction == Direction.Horizontal) ? startX + i : startX;
                int y = (direction == Direction.Vertical) ? startY + i : startY;

                bool insideGrid = x >= 0 && x < gridSize && y >= 0 && y < gridSize;
                if (!insideGrid || used.Contains(GameKnowledge.ToKey(x, y)))
                {
                    return false;
                }
            }

            return true;
        }

        /// <summary>
        /// Records the results of the latest shot. The test rig calls this
        /// after every shot from any player.
        /// </summary>
        /// <param name="results">One result for each player still in the game.</param>
        public void SetAttackResults(List<AttackResult> results)
        {
            knowledge.RecordResults(results);
        }
    }
}
