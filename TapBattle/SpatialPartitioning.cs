using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;

namespace TapBattle
{
    public class SpatialPartitioning
    {
        private int cellSize;
        private Dictionary<Point, List<Soldier>> grid;

        public SpatialPartitioning(int cellSize)
        {
            this.cellSize = cellSize;
            this.grid = new Dictionary<Point, List<Soldier>>();
        }

        public Point GetCell(Vector2 position)
        {
            return new Point((int)(position.X / cellSize), (int)(position.Y / cellSize));
        }

        public void Clear()
        {
            grid.Clear();
        }

        public void AddSoldier(Soldier soldier)
        {
            var cell = GetCell(soldier.Position);
            if (!grid.ContainsKey(cell))
            {
                grid[cell] = new List<Soldier>();
            }
            grid[cell].Add(soldier);
        }

        public List<Soldier> GetNearbySoldiers(Soldier soldier, int range)
        {
            List<Soldier> nearbySoldiers = new List<Soldier>();
            var cell = GetCell(soldier.Position);
            for (int x = cell.X - range; x <= cell.X + range; x++)
            {
                for (int y = cell.Y - range; y <= cell.Y + range; y++)
                {
                    var nearbyCell = new Point(x, y);
                    if (grid.ContainsKey(nearbyCell))
                    {
                        nearbySoldiers.AddRange(grid[nearbyCell]);
                    }
                }
            }
            return nearbySoldiers;
        }

        public bool AreEnemySoldiersPresent(Point cell, Soldier currentSoldier)
        {
            if (grid.ContainsKey(cell))
            {
                var soldiers = grid[cell];
                foreach (var soldier in soldiers)
                {
                    if (soldier != currentSoldier && soldier.IsAlive && soldier.playerName != currentSoldier.playerName)
                    {
                        return true; // Enemy soldier is present
                    }
                }
            }
            return false; // No enemy soldiers
        }
    }
}
