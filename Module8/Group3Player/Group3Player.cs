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
// ============================================================================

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
            placer.PlaceShips(ships, knowledge);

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
