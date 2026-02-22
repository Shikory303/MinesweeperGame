using System;
using System.Windows.Forms;

namespace MinesweeperGame
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Запускаем меню
            Application.Run(new MenuForm());
        }
    }
}
