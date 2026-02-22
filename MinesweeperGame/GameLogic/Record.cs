using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MinesweeperGame.GameLogic
{
    internal class Record
    {
        public string PlayerName { get; set; } // Имя игрока
        public int Level { get; set; } // Уровень сложности: 1 - Лёгкий, 2 - Средний, 3 - Тяжёлый
        public TimeSpan Time { get; set; } // Время прохождения

        public Record(string playerName, int level, TimeSpan time)
        {
            PlayerName = playerName;
            Level = level;
            Time = time;
        }
    }
}
