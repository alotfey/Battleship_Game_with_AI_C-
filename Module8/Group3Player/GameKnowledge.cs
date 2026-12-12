// ============================================================================
// Program:     Multiplayer Battleship Game with AI -- Group 3 Player
// File:        GameKnowledge.cs
// Author:      Ahmed Lotfey
// Group:       Group 3 (Arnaldo Cruz-Sosa, Caleb Kequom, Ahmed Lotfey)
// Instructor:  Dr. Jessica Schwartz
// Course:      CS3110 - C# Programming, Baker College
// Assignment:  Group Programming Assignment - Group Final Game
// Date:        December 13, 2026
// Description: The shared memory of the Group 3 player. It stores where our
//              own ships are, where our own battleship is, every position
//              that has been attacked, the open hits on each opponent, the
//              players still in the game, and the length of each ship type.
//              StartNewGame resets it and SetAttackResults updates it after
//              every shot.
//
//              Change from the preliminary game: a position is now available
//              as a target unless it holds our own battleship. Only the
//              battleship decides elimination, and an opponent's ship can
//              share a position with one of our smaller ships, so avoiding
//              all of our own ships left those opponent ships unreachable.
//
//              Last resort rule: when every other position on the grid has
//              been attacked, the positions of our own battleship become
//              available too. Without this rule a game could go on forever,
//              because an opponent's battleship can lie under our own.
// ============================================================================

using System.Collections.Generic;
using Module8;

namespace CS3110_Module_8_Group3
{
    /// <summary>
    /// Holds everything the Group 3 player remembers during one game.
    /// ShipPlacer writes our own ship positions into it, and AttackSelector
    /// reads it to choose the next target.
    /// </summary>
    internal class GameKnowledge
    {
        /// <summary>Size of the square grid for the current game.</summary>
        public int GridSize { get; private set; }

        /// <summary>Index of our player for the current game.</summary>
        public int MyIndex { get; private set; }

        /// <summary>Keys of the positions occupied by our own ships.</summary>
        public HashSet<string> OwnShipPositions { get; } = new HashSet<string>();

        /// <summary>
        /// Keys of the positions occupied by our own battleship. These are
        /// the only positions that our player must never attack.
        /// </summary>
        public HashSet<string> OwnBattleshipPositions { get; } = new HashSet<string>();

        /// <summary>
        /// Keys of every position that any player has fired at. One set is
        /// enough for all opponents because each shot lands on every grid.
        /// </summary>
        public HashSet<string> AttackedPositions { get; } = new HashSet<string>();

        /// <summary>
        /// Hits that still need to be followed up, grouped by the index of the
        /// opponent who was hit.
        /// </summary>
        public Dictionary<int, List<Position>> PreviousHits { get; } =
            new Dictionary<int, List<Position>>();

        /// <summary>Indexes of the players that are still in the game.</summary>
        public HashSet<int> ActivePlayers { get; } = new HashSet<int>();

        /// <summary>Length of each ship type in the current game.</summary>
        public Dictionary<ShipTypes, int> ShipLengths { get; } =
            new Dictionary<ShipTypes, int>();

        /// <summary>
        /// Clears all data from the previous game and saves the settings of
        /// the new game. Called once at the start of every game.
        /// </summary>
        /// <param name="playerIndex">Index of our player for this game.</param>
        /// <param name="gridSize">Size of the square grid for this game.</param>
        /// <param name="ships">The ships we were given for this game.</param>
        public void Reset(int playerIndex, int gridSize, Ships ships)
        {
            MyIndex = playerIndex;
            GridSize = gridSize;

            OwnShipPositions.Clear();
            OwnBattleshipPositions.Clear();
            AttackedPositions.Clear();
            PreviousHits.Clear();
            ActivePlayers.Clear();
            ShipLengths.Clear();

            if (ships == null)
            {
                return;
            }

            // Every player receives the same ship collection, so the lengths
            // of our ships are also the lengths of the opponents' ships.
            foreach (Ship ship in ships._ships)
            {
                ShipLengths[ship.ShipType] = ship.Length;
            }
        }

        /// <summary>
        /// Builds the key used by both HashSet collections. Every class must
        /// call this method so that the key format is always the same.
        /// </summary>
        public static string ToKey(int x, int y)
        {
            return x + "," + y;
        }

        /// <summary>Returns true when the position is inside the grid.</summary>
        public bool IsInsideGrid(int x, int y)
        {
            return x >= 0 && x < GridSize && y >= 0 && y < GridSize;
        }

        /// <summary>Returns true when any player has fired at the position.</summary>
        public bool IsAttacked(int x, int y)
        {
            return AttackedPositions.Contains(ToKey(x, y));
        }

        /// <summary>Returns true when one of our own ships is on the position.</summary>
        public bool IsOwnShip(int x, int y)
        {
            return OwnShipPositions.Contains(ToKey(x, y));
        }

        /// <summary>Returns true when our own battleship is on the position.</summary>
        public bool IsOwnBattleship(int x, int y)
        {
            return OwnBattleshipPositions.Contains(ToKey(x, y));
        }

        /// <summary>
        /// Returns true when the position is a legal new target: inside the
        /// grid, not attacked before, and not part of our own battleship.
        /// Our smaller ships are allowed as targets, because losing them does
        /// not eliminate us and an opponent's ship can be on the same position.
        /// As a last resort, when no other position is left on the grid, the
        /// positions of our own battleship are allowed as well, so that the
        /// game can always come to an end.
        /// </summary>
        public bool IsAvailable(int x, int y)
        {
            if (!IsInsideGrid(x, y) || IsAttacked(x, y))
            {
                return false;
            }

            if (!IsOwnBattleship(x, y))
            {
                return true;
            }

            return !HasSafeTarget();
        }

        /// <summary>
        /// Returns true while at least one position is left that has not been
        /// attacked and is not part of our own battleship.
        /// </summary>
        public bool HasSafeTarget()
        {
            // Count the positions of our battleship that are still untouched.
            int untouchedBattleship = 0;
            foreach (string key in OwnBattleshipPositions)
            {
                if (!AttackedPositions.Contains(key))
                {
                    untouchedBattleship++;
                }
            }

            int totalPositions = GridSize * GridSize;
            int safeTargets = totalPositions - AttackedPositions.Count - untouchedBattleship;
            return safeTargets > 0;
        }

        /// <summary>Records one position of our own ships.</summary>
        public void AddOwnShipPosition(int x, int y)
        {
            OwnShipPositions.Add(ToKey(x, y));
        }

        /// <summary>
        /// Forgets all of our own ship positions. ShipPlacer calls this when
        /// it has to restart the placement.
        /// </summary>
        public void ClearOwnShipPositions()
        {
            OwnShipPositions.Clear();
            OwnBattleshipPositions.Clear();
        }

        /// <summary>
        /// Reads the final positions of our ships after they are placed. It
        /// rebuilds our own ship positions from the ships themselves, so the
        /// knowledge always matches what the test rig sees, and it records
        /// which of those positions belong to our battleship.
        /// </summary>
        /// <param name="ships">Our ships after ShipPlacer has placed them.</param>
        public void RecordOwnShips(Ships ships)
        {
            if (ships == null)
            {
                return;
            }

            OwnShipPositions.Clear();
            OwnBattleshipPositions.Clear();

            foreach (Ship ship in ships._ships)
            {
                Position[] positions = ship.Positions;
                if (positions == null)
                {
                    continue;
                }

                foreach (Position position in positions)
                {
                    string key = ToKey(position.X, position.Y);
                    OwnShipPositions.Add(key);

                    // The test rig eliminates a player when its Battleship
                    // object is sunk, so the same test is used here.
                    if (ship is Battleship)
                    {
                        OwnBattleshipPositions.Add(key);
                    }
                }
            }
        }

        /// <summary>
        /// Updates the knowledge with the results of one shot. The list holds
        /// one result for each player that is still in the game, and every
        /// result has the same position.
        /// </summary>
        /// <param name="results">The results passed to SetAttackResults.</param>
        public void RecordResults(List<AttackResult> results)
        {
            if (results == null || results.Count == 0)
            {
                return;
            }

            Position attacked = results[0].Position;
            if (attacked == null)
            {
                return;
            }

            // Add returns false when the position was attacked before. A
            // repeated shot gives no new information about hits, so only the
            // list of players is updated for it.
            bool isNewShot = AttackedPositions.Add(ToKey(attacked.X, attacked.Y));

            HashSet<int> playersSeen = new HashSet<int>();

            foreach (AttackResult result in results)
            {
                playersSeen.Add(result.PlayerIndex);

                // Skip our own grid so that we never hunt our own ships.
                if (result.PlayerIndex == MyIndex)
                {
                    continue;
                }

                if (result.ResultType == AttackResultType.Sank
                    && result.SunkShip == ShipTypes.Battleship)
                {
                    // A player without a battleship is out of the game.
                    PreviousHits.Remove(result.PlayerIndex);
                    playersSeen.Remove(result.PlayerIndex);
                }
                else if (!isNewShot)
                {
                    continue;
                }
                else if (result.ResultType == AttackResultType.Hit)
                {
                    AddHit(result.PlayerIndex, attacked);
                }
                else if (result.ResultType == AttackResultType.Sank)
                {
                    RemoveSunkShipHits(result.PlayerIndex, attacked, result.SunkShip);
                }
            }

            // A player that is missing from the results was eliminated.
            List<int> eliminated = new List<int>();
            foreach (int playerIndex in PreviousHits.Keys)
            {
                if (!playersSeen.Contains(playerIndex))
                {
                    eliminated.Add(playerIndex);
                }
            }
            foreach (int playerIndex in eliminated)
            {
                PreviousHits.Remove(playerIndex);
            }

            ActivePlayers.Clear();
            ActivePlayers.UnionWith(playersSeen);
        }

        /// <summary>
        /// Stores an open hit for one opponent. A copy of the position is
        /// stored so that later changes by the test rig do not affect it.
        /// </summary>
        private void AddHit(int playerIndex, Position position)
        {
            List<Position> hits;
            if (!PreviousHits.TryGetValue(playerIndex, out hits))
            {
                hits = new List<Position>();
                PreviousHits[playerIndex] = hits;
            }

            if (!ContainsHit(hits, position.X, position.Y))
            {
                hits.Add(new Position(position.X, position.Y));
            }
        }

        /// <summary>
        /// Removes the hits that belonged to a ship that was just sunk. The
        /// Sank result does not list the positions of the ship, but the ship
        /// type gives its length. The ship must be a straight line of that
        /// length through the sinking position. The hits are removed only
        /// when exactly one such line exists. Otherwise they are kept,
        /// because checking a position again is safer than hiding a ship.
        /// </summary>
        private void RemoveSunkShipHits(int playerIndex, Position sinking, ShipTypes shipType)
        {
            int length;
            List<Position> hits;
            if (!ShipLengths.TryGetValue(shipType, out length)
                || !PreviousHits.TryGetValue(playerIndex, out hits))
            {
                return;
            }

            List<Position> match = null;
            int matchCount = 0;

            // stepX = 1 checks horizontal lines and stepY = 1 checks vertical lines.
            for (int direction = 0; direction < 2; direction++)
            {
                int stepX = (direction == 0) ? 1 : 0;
                int stepY = (direction == 0) ? 0 : 1;

                // The sinking position can be any segment of the ship.
                for (int offset = 0; offset < length; offset++)
                {
                    int startX = sinking.X - (offset * stepX);
                    int startY = sinking.Y - (offset * stepY);
                    List<Position> line = FindHitLine(hits, sinking, startX, startY, stepX, stepY, length);

                    if (line != null)
                    {
                        match = line;
                        matchCount++;
                    }
                }
            }

            if (matchCount != 1)
            {
                return;
            }

            foreach (Position position in match)
            {
                hits.Remove(position);
            }

            if (hits.Count == 0)
            {
                PreviousHits.Remove(playerIndex);
            }
        }

        /// <summary>
        /// Checks one possible line for a sunk ship. Returns the stored hits
        /// on that line when every segment except the sinking position is an
        /// open hit, or null when the line is not possible.
        /// </summary>
        private static List<Position> FindHitLine(List<Position> hits, Position sinking,
            int startX, int startY, int stepX, int stepY, int length)
        {
            List<Position> line = new List<Position>();

            for (int i = 0; i < length; i++)
            {
                int x = startX + (i * stepX);
                int y = startY + (i * stepY);

                if (x == sinking.X && y == sinking.Y)
                {
                    continue;
                }

                Position hit = FindHit(hits, x, y);
                if (hit == null)
                {
                    return null;
                }
                line.Add(hit);
            }

            return line;
        }

        /// <summary>Returns the stored hit at the position, or null.</summary>
        private static Position FindHit(List<Position> hits, int x, int y)
        {
            foreach (Position hit in hits)
            {
                if (hit.X == x && hit.Y == y)
                {
                    return hit;
                }
            }
            return null;
        }

        /// <summary>Returns true when the list already holds the position.</summary>
        private static bool ContainsHit(List<Position> hits, int x, int y)
        {
            return FindHit(hits, x, y) != null;
        }
    }
}
