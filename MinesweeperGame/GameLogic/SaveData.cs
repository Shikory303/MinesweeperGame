using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MinesweeperGame.GameLogic
{
    internal class SaveData
    {
        public int Time { get; set; }
        public int Level { get; set; }
        public int BombCount { get; set; }
        public HexCell[,] savedCells { get; set; }
        public SaveData(int time, int level, int bomb_count, HexCell[,] savedCells)
        {
            Time = time;
            Level = level;
            BombCount = bomb_count;
            this.savedCells = savedCells;
        }
    }
}
