using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MinesweeperGame.GameLogic
{
    internal class HexField
    {
        public HexCell[,] Cells { get; private set; }
        public int Rows{get; set;}
        public int Cols { get; set; }

        public HexField(int rows, int cols) 
        {
            Rows = rows;
            Cols = cols;
            Cells = new HexCell[rows, cols];
        }

        // Генерация игрового поля
        public void GenerateField(int bombCount)
        {
            Random random = new Random();
            int totalCells = Rows * Cols;

            // Инициализация всех клеток как не содержащих мин
            for (int row = 0; row < Rows; row++)
            {
                for (int col = 0; col < Cols; col++)
                {
                    Cells[row, col] = new HexCell(false);
                }
            }

            // Размещение мин
            HashSet<int> minePositions = new HashSet<int>();
            while (minePositions.Count < bombCount)
            {
                int position = random.Next(totalCells);
                minePositions.Add(position);
            }

            foreach (int position in minePositions)
            {
                int row = position / Cols;
                int col = position % Cols;
                Cells[row, col].IsMine = true;
            }
        }
        //Метoд определения количества соседних бомб
        public void GetNeighborMines()
        {
            int row, col;
            int num = 0;
            for (row = 0; row < Rows; row++)
            {
                for (col = 0; col < Cols; col++)
                {
                    if (Cells[row, col].IsMine == false)
                    {
                        if ((row != 0) && Cells[row - 1, col].IsMine)
                            num++;
                        if ((row != 0) && (col % 2 == 0) && (col != 0) && Cells[row - 1, col-1].IsMine)
                            num++;
                        if ((row != 0) && (col % 2 == 0) && (col != Cols - 1) && Cells[row - 1, col+1].IsMine)
                            num++;
                        if ((col != 0) && Cells[row, col-1].IsMine)
                            num++;
                        if ((col != Cols - 1) && Cells[row, col+1].IsMine)
                            num++;
                        if ((row != Rows - 1) && Cells[row + 1, col].IsMine)
                            num++;
                        if ((row != Rows - 1) && (col % 2 == 1) && (col != 0) && Cells[row + 1, col-1].IsMine)
                            num++;
                        if ((row != Rows - 1) && (col % 2 == 1) && (col != Cols - 1) && Cells[row + 1, col+1].IsMine )
                            num++;
                        Cells[row, col].NeighborMines = num;
                        num = 0;
                    }
                }
            }
        }

        //Метoд для открытия всех бомб
        public void OpenMines()
        {
            foreach(var item in Cells)
            {
                if(item.IsMine)
                    item.IsOpen = true;
            }
        }

    }
}
