using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MinesweeperGame.GameLogic
{
    internal class HexCell
    {
        public bool IsMine { get; set; } //поле c миной или нет
        public bool IsOpen { get; set; } //Открыто поле или нет
        public bool IsFlagged { get; set; } //Помечено поле или нет
        public int NeighborMines { get; set; } //количество соседних мин

        public HexCell(bool IsMine)
        {
            this.IsMine = IsMine;
            IsOpen = false;
            IsFlagged = false;
            NeighborMines = 0;
        }

    }
}
