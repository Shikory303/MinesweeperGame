using MinesweeperGame.GameLogic;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MinesweeperGame
{
    public partial class RecordTableForm : Form
    {
        private RecordManager record_manager;
        public RecordTableForm()
        {
            this.Text = "Таблица рекордов";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.ClientSize = new System.Drawing.Size(400, 300);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;

            // Отключаем возможность изменения размера окна
            this.MaximizeBox = false;

            Button returnButton = new Button
            {
                Text = "Возврат в меню",
                Location = new System.Drawing.Point(100, 240),
                Size = new System.Drawing.Size(200, 40),
                BackColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            returnButton.Click += (s, ev) =>
            {
                this.Close();
            };
            this.Controls.Add(returnButton);

            record_manager = new RecordManager();

            var records = record_manager.GetRecords()
                .OrderBy(r => r.Level)
                .ThenBy(r => r.Time)
                .ToList();

            if (records.Count == 0)
            {
                // Если рекордов нет, показываем сообщение
                var noRecordsLabel = new Label
                {
                    Text = "Рекордов нет",
                    AutoSize = false,
                    Location = new Point(135, 100), // Указываем точные координаты
                    Size = new Size(400, 300), // Указываем размер области
                    Font = new Font("Arial", 14, FontStyle.Bold),
                    ForeColor = Color.Gray
                };
                this.Controls.Add(noRecordsLabel);
            }
            else
            {
                // Создаём панель с прокруткой
                var scrollablePanel = new Panel
                {
                    Location = new System.Drawing.Point(10, 10),
                    Size = new System.Drawing.Size(380, 220),
                    AutoScroll = true
                };

                var listViewScroll = new ListView
                {
                    Dock = DockStyle.Top,
                    View = View.Details,
                    FullRowSelect = true,
                    Scrollable = false, // Прокрутка будет за счёт панели
                    Height = records.Count > 11 ? records.Count * 19 - 10 : 220
                };

                listViewScroll.Columns.Add("Имя", 150);
                listViewScroll.Columns.Add("Уровень", 80);
                listViewScroll.Columns.Add("Время", 100);

                foreach (var record in records)
                {
                    var item = new ListViewItem(record.PlayerName);
                    item.SubItems.Add(GetLevelName(record.Level));
                    item.SubItems.Add(record.Time.ToString(@"mm\:ss"));
                    listViewScroll.Items.Add(item);
                }

                scrollablePanel.Controls.Add(listViewScroll);
                this.Controls.Add(scrollablePanel);
            }
        }
        private string GetLevelName(int level)
        {
            switch (level)
            {
                case 1: return "Легкий";
                case 2: return "Средний";
                case 3: return "Тяжелый";
            }
            return " ";
        }
        private void RecordTableForm_Load(object sender, EventArgs e)
        {

        }
    }
}
