using MinesweeperGame.GameLogic;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace MinesweeperGame
{
    public partial class MenuForm : Form
    {
        private Button continueButton;
        public MenuForm()
        {
            InitializeComponent();
            this.Text = "Сапёр - Главное меню";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.ClientSize = new System.Drawing.Size(400, 300);

            // Отключаем возможность изменения размера окна
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            // Устанавливаем фоновое изображение
            this.BackgroundImage = Image.FromFile("menu_back.jpg");
            this.BackgroundImageLayout = ImageLayout.Stretch;

            // Создаем кнопку "Новая игра"
            Button newGameButton = new Button
            {
                Text = "Новая игра",
                Location = new System.Drawing.Point(100, 50),
                Size = new System.Drawing.Size(200, 40),
                BackColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            newGameButton.Click += NewGameButton_Click;
            this.Controls.Add(newGameButton);

            // Создаем кнопку "Продолжить"
            continueButton = new Button
            {
                Text = "Продолжить",
                Location = new System.Drawing.Point(100, 100),
                Size = new System.Drawing.Size(200, 40),
                BackColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Enabled = CheckContinue()
            };
            continueButton.Click += Continue_Click;
            this.Controls.Add(continueButton);

            //Создаем кнопку "Таблица рекордов"
            Button recordsButton = new Button
            {
                Text = "Таблица рекордов",
                Location = new System.Drawing.Point(100, 150),
                Size = new System.Drawing.Size(200, 40),
                BackColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            recordsButton.Click += (s, e) =>
            {
                RecordTableForm recordsForm = new RecordTableForm();
                recordsForm.ShowDialog();
            };
            this.Controls.Add(recordsButton);

            // Создаем кнопку "Выход"
            Button exitButton = new Button
            {
                Text = "Выход",
                Location = new System.Drawing.Point(100, 200),
                Size = new System.Drawing.Size(200, 40),
                BackColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            exitButton.Click += ExitButton_Click;
            this.Controls.Add(exitButton);
        }

        //Метод проверки наличия сохраненной игры
        private bool CheckContinue()
        {
            var sm = new SaveManager();
            return sm.CheckSave();
        }

        private void NewGameButton_Click(object sender, EventArgs e)
        {
            var sm = new SaveManager();
            bool flag = true;
            if(sm.CheckSave())
            {
               var result = MessageBox.Show(
               "Вы уверены, что хотите начать новую игру? Сохранённая игра будет утеряна.",
               "Новая игра",
               MessageBoxButtons.YesNo,
               MessageBoxIcon.Warning);
               if (result == DialogResult.Yes)
               {
                    sm.DeleteSave();
               }
               else
               {
                    flag = false;
               }
            }

            if (flag)
            {
                // Открываем окно выбора уровня сложности
                DifficultySelectionForm difficultyForm = new DifficultySelectionForm();
                difficultyForm.LevelSelected += DifficultyForm_LevelSelected;
                difficultyForm.Show();
                this.Hide(); // Скрываем главное меню
            }
        }
        private void Continue_Click(object sender, EventArgs e)
        {
            GameForm gameForm = new GameForm(0, true); // Передаем номер уровня
            gameForm.FormClosed += (s, args) =>
            {
                continueButton.Enabled = CheckContinue();
                this.Show(); // Показываем главное меню при закрытии игры
            };

            gameForm.Show();
            this.Hide(); // Скрываем меню
        }

        private void DifficultyForm_LevelSelected(object sender, DifficultyEventArgs e)
        {
            // Передаем выбранный уровень в игровую форму
            GameForm gameForm = new GameForm(e.Level, false); // Передаем номер уровня
            gameForm.FormClosed += (s, args) =>
            {
                continueButton.Enabled = CheckContinue();
                this.Show(); // Показываем главное меню при закрытии игры
            };

            gameForm.Show();
            this.Hide(); // Скрываем меню
        }

        private void ExitButton_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void MenuForm_Load(object sender, EventArgs e)
        {

        }
    }

    // Класс для окна выбора уровня сложности
    public class DifficultySelectionForm : Form
    {
        public event EventHandler<DifficultyEventArgs> LevelSelected;

        public DifficultySelectionForm()
        {
            this.Text = "Выбор сложности";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.ClientSize = new System.Drawing.Size(400, 300);

            // Отключаем возможность изменения размера окна
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            // Кнопка для легкого уровня
            Button easyButton = new Button
            {
                Text = "Легкий (10 x 10)",
                Location = new System.Drawing.Point(100, 50),
                Size = new System.Drawing.Size(200, 40),
                BackColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            easyButton.Click += (s, e) => OnLevelSelected(1); // 1 для легкого уровня
            this.Controls.Add(easyButton);

            // Кнопка для среднего уровня
            Button mediumButton = new Button
            {
                Text = "Средний (13 x 18)",
                Location = new System.Drawing.Point(100, 110),
                Size = new System.Drawing.Size(200, 40),
                BackColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            mediumButton.Click += (s, e) => OnLevelSelected(2); // 2 для среднего уровня
            this.Controls.Add(mediumButton);

            // Кнопка для тяжелого уровня
            Button hardButton = new Button
            {
                Text = "Тяжелый (13 x 30)",
                Location = new System.Drawing.Point(100, 170),
                Size = new System.Drawing.Size(200, 40),
                BackColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            hardButton.Click += (s, e) => OnLevelSelected(3); // 3 для тяжелого уровня
            this.Controls.Add(hardButton);
        }

        private void OnLevelSelected(int level)
        {
            // Отправляем выбранный уровень
            LevelSelected?.Invoke(this, new DifficultyEventArgs(level));
            this.Close(); // Закрываем окно выбора сложности
        }
    }

    // Класс для передачи информации о выбранном уровне
    public class DifficultyEventArgs : EventArgs
    {
        public int Level { get; }

        public DifficultyEventArgs(int level)
        {
            Level = level;
        }
    }
}
