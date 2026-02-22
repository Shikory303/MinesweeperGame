using MinesweeperGame.GameLogic;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Windows.Forms;
using System.Media;

namespace MinesweeperGame
{
    public partial class GameForm : Form
    {
        private HexField hexField;
        private const int hexSize = 30;

        private bool isGameOver = false;
        private string gameResultMessage = "";

        private Timer gameTimer;
        private Label timerLabel;
        private int elapsedSeconds = 0; // Счётчик времени

        private Label bombcountLabel;
        private int bombCount = 0;

        private RecordManager recordManager;
        private int level; // Уровень сложности

        private Button pauseButton;

        private int animationFrameIndex = 0; // Индекс текущего кадра анимации
        private List<Image> animationFrames; // Кадры анимации
        private Timer animationTimer;
        private string animationText = "";

        private SoundPlayer lose_sound;
        private SoundPlayer win_sound;
        private SoundPlayer open_sound;
        private SoundPlayer flag_sound;

        //конструктор формы
        public GameForm(int level, bool loadSavedGame)  
        {
            InitializeComponent();
            this.Text = "Сапёр";
            this.StartPosition = FormStartPosition.CenterScreen;

            // Отключаем возможность изменения размера окна
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            recordManager = new RecordManager();

            lose_sound = new SoundPlayer("lose_sound.wav");
            win_sound = new SoundPlayer("win_sound.wav");
            open_sound = new SoundPlayer("open_sound.wav");
            flag_sound = new SoundPlayer("flag_sound.wav");

            if (loadSavedGame)
            {
                LoadGame();
            }
            else
            {
                InitializeNewGame(level);
            }

            AdjustWindowSize();
            DoubleBuffered = true;
            // Инициализация таймера
            InitializeTimer();
            //Инициализация кол-ва бомб
            InitializeBombCount();
            //Инициализация кнопки паузы
            InitializePauseButton();
        }
        //Создание новой игры
        private void InitializeNewGame(int level)
        {
            int rows = 0;
            int cols = 0;

            // Задаём размеры игрового поля и количество полей взавизимости от уровня сложности
            switch (level)
            {
                case 1: rows = 10; cols = 10; bombCount = 20; break;
                case 2: rows = 13; cols = 18; bombCount = 46; break;
                case 3: rows = 13; cols = 30; bombCount = 78; break;
            }

            hexField = new HexField(rows, cols);
            hexField.GenerateField(bombCount);
            hexField.GetNeighborMines();

            this.level = level;
            
            AdjustWindowSize();
            DoubleBuffered = true;
        }
        //Инициализация кнопки паузы
        private void InitializePauseButton()
        {
            pauseButton = new Button
            {
                Text = "Пауза",
                Font = new Font("Arial", 14),
                AutoSize = true,
                Location = new Point((ClientSize.Width - 50) / 2, 10), // Расположим кнопку между таймером и количеством бомб
                BackColor = Color.White
            };

            pauseButton.Click += PauseButton_Click;
            this.Controls.Add(pauseButton);
        }
        //Работа кнопки паузы
        private void PauseButton_Click(object sender, EventArgs e)
        {
            if(!isGameOver)
            {
                gameTimer.Stop();
                ShowPauseMenu();
            }
        }
        //Меню паузы
        private void ShowPauseMenu()
        {
            using (Form pauseMenu = new Form())
            {
                pauseMenu.Text = "Пауза";
                pauseMenu.StartPosition = FormStartPosition.Manual;
                pauseMenu.FormBorderStyle = FormBorderStyle.None;
                pauseMenu.BackColor = Color.Gray; // Полупрозрачный фон
                pauseMenu.Opacity = 0.7;

                // Размер формы остаётся равным клиентской области
                pauseMenu.Size = this.ClientSize;

                // Смещаем форму под заголовок родительского окна
                pauseMenu.Location = this.PointToScreen(Point.Empty);

                pauseMenu.ShowInTaskbar = false;

                Button continueButton = new Button
                {
                    Text = "Продолжить",
                    Font = new Font("Arial", 14),
                    Size = new Size(150, 50),
                    Location = new Point((pauseMenu.ClientSize.Width - 150) / 2, pauseMenu.ClientSize.Height / 2 - 60),
                    BackColor = Color.LightGray
                };
                continueButton.Click += (s, e) =>
                {
                    gameTimer.Start();
                    pauseMenu.Close();
                };

                Button saveAndExitButton = new Button
                {
                    Text = "Сохранить и выйти",
                    Font = new Font("Arial", 14),
                    Size = new Size(200, 50),
                    Location = new Point((pauseMenu.ClientSize.Width - 200) / 2, pauseMenu.ClientSize.Height / 2 + 10),
                    BackColor = Color.LightGray
                };
                saveAndExitButton.Click += (s, e) =>
                {
                    SaveGame();
                    pauseMenu.Close();
                    this.Close();
                };

                pauseMenu.Controls.Add(continueButton);
                pauseMenu.Controls.Add(saveAndExitButton);

                pauseMenu.ShowDialog();
            }
        }

        //Метод для сохранения прогресса
        private void SaveGame()
        {
            var saveManager = new SaveManager();
            var saveData = new SaveData(elapsedSeconds, level, bombCount, hexField.Cells);

            saveManager.SaveGame(saveData);
            MessageBox.Show("Игра сохранена!", "Сохранение", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        //Метод загрузки сохраненной игровой сессии
        private void LoadGame()
        {
            var saveManager = new SaveManager();
            var saveData = saveManager.LoadGame();
            int col, row;
            if (saveData != null)
            {
                elapsedSeconds = saveData.Time;
                level = saveData.Level;
                bombCount = saveData.BombCount;

                hexField = new HexField(saveData.savedCells.GetLength(0), saveData.savedCells.GetLength(1));
                for (row = 0; row < hexField.Rows; row++)
                {
                    for (col = 0; col < hexField.Cols; col++)
                    {
                        var cell = saveData.savedCells[row, col];
                        hexField.Cells[row, col] = new HexCell(cell.IsMine);
                        hexField.Cells[row, col].IsOpen = cell.IsOpen;
                        hexField.Cells[row, col].IsFlagged = cell.IsFlagged;
                        hexField.Cells[row, col].NeighborMines = cell.NeighborMines;
                    }
                }
                saveManager.DeleteSave();
                Invalidate();
            }
            else
            {
                MessageBox.Show("Нет сохраненной игры!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        //Отрисовка количества бомб
        private void InitializeBombCount()
        {
            bombcountLabel = new Label
            {
                Text = $"Осталось бомб: {bombCount}",
                Font = new Font("Arial", 14),
                AutoSize = true,
                ForeColor = Color.Black,
                BackColor = Color.Transparent,
                Location = new Point(10, 10) // Указываем начальное положение метки
            };

            this.Controls.Add(bombcountLabel);
        }
        //Обновление кол-ва бомб
        private void UpdateBombCountLabel()
        {
            bombcountLabel.Text = $"Осталось бомб: {bombCount}";
        }

        //инициализатор таймера
        private void InitializeTimer()
        {
            // Создаем метку для отображения времени
            timerLabel = new Label
            {
                Text = "Время: 0 сек",
                Font = new Font("Arial", 14),
                AutoSize = true,
                ForeColor = Color.Black,
                BackColor = Color.Transparent
            };
            UpdateTimerLabelPosition(); // Установить начальное положение метки
            this.Controls.Add(timerLabel);

            // Создаем таймер
            gameTimer = new Timer();
            gameTimer.Interval = 1000; // 1000 мс = 1 секунда
            gameTimer.Tick += GameTimer_Tick;
            gameTimer.Start();
        }
        //метод для обновления позиции таймера
        private void UpdateTimerLabelPosition()
        {
            int padding = 10; // Отступ от края
            int labelWidth = TextRenderer.MeasureText(timerLabel.Text, timerLabel.Font).Width;

            if (labelWidth > ClientSize.Width - padding)
            {
                // Если текст слишком длинный, обрезаем его
                timerLabel.Text = "Время: ∞ сек"; // Пример замены на короткий текст
            }

            timerLabel.Location = new Point(ClientSize.Width - labelWidth - padding, 10);
        }
        // Обработчик события Tick для таймера
        private void GameTimer_Tick(object sender, EventArgs e)
        {
            elapsedSeconds++;
            timerLabel.Text = $"Время: {elapsedSeconds} сек";
            UpdateTimerLabelPosition();
        }
        //проверка конца игры
        private void CheckGameOver()
        {
            if (isGameOver)
                return;

            // Проверка: поражение
            foreach (var cell in hexField.Cells)
            {
                if (cell.IsOpen && cell.IsMine)
                {
                    hexField.OpenMines();
                    gameTimer.Stop(); 
                    gameResultMessage = "Вы проиграли!";
                    animationText = "Поражение";
                    lose_sound.Play();
                    LoadSprites(false);
                    StartAnimation(false); // Начинаем анимацию взрыва
                    isGameOver = true;
                    return;
                }
            }

            // Проверка: победа
            bool allMinesCorrectlyFlagged = true;
            bool allSafeCellsOpened = true;

            foreach (var cell in hexField.Cells)
            {
                if (cell.IsMine && !cell.IsFlagged)
                {
                    allMinesCorrectlyFlagged = false;
                }
                if (!cell.IsMine && !cell.IsOpen)
                {
                    allSafeCellsOpened = false;
                }
            }

            if (allMinesCorrectlyFlagged && allSafeCellsOpened)
            {
                Invalidate(); // Перерисовка формы
                gameTimer.Stop();
                animationText = "Победа";
                win_sound.Play();
                LoadSprites(true);
                StartAnimation(true); // Начинаем анимацию
            }
        }
        private void Win()
        {
            // Запрашиваем имя игрока
            string playerName = PromptForName();

            // Добавляем запись в таблицу рекордов
            var record = new Record(playerName, level, TimeSpan.FromSeconds(elapsedSeconds));
            recordManager.AddRecord(record);
            if(elapsedSeconds > 60)
                gameResultMessage = $"Поздравляем, {playerName}! Вы выиграли за {(int)(elapsedSeconds/60)} минут {elapsedSeconds%60} секунд!";
            else
                gameResultMessage = $"Поздравляем, {playerName}! Вы выиграли за {elapsedSeconds} секунд!";

        }
        //Получение имени игрока
        private string PromptForName()
        {
            string playerName = "Игрок";
            using (var prompt = new Form())
            {
                prompt.Text = "Введите имя";

                // Установка позиции окна
                prompt.StartPosition = FormStartPosition.Manual; // Вручную задаём позицию
                prompt.Location = new Point(625, 300); // Указываем координаты на экране (X, Y)

                prompt.Width = 320;
                prompt.Height = 160;
                prompt.FormBorderStyle = FormBorderStyle.FixedDialog; // Блокировка изменения размера
                prompt.MaximizeBox = false;
                prompt.MinimizeBox = false;

                var textLabel = new Label() { Left = 50, Top = 20, Text = "Ваше имя:" };
                var textBox = new TextBox() { Left = 50, Top = 50, Width = 200 };
                var confirmation = new Button() { Text = "OK", Left = 150, Width = 100, Top = 80, DialogResult = DialogResult.OK };

                prompt.Controls.Add(textBox);
                prompt.Controls.Add(confirmation);
                prompt.Controls.Add(textLabel);
                prompt.AcceptButton = confirmation;

                if (prompt.ShowDialog() == DialogResult.OK)
                {
                    playerName = textBox.Text;
                }
            }
            return playerName;
        }
        //Адаптация окна под поле
        private void AdjustWindowSize()
        {
            int width = (int)(hexField.Cols * hexSize * 1.5 + 50);
            int height = (int)(hexField.Rows * hexSize * Math.Sqrt(3) + 100);
            this.ClientSize = new Size(width, height);
            // Обновляем позицию метки таймера
            if (timerLabel != null)
            {
                timerLabel.Location = new Point(ClientSize.Width - timerLabel.Width - 10, 10);
            }
        }
        //Отрисовка полей
        private void DrawHex(Graphics g, Point center, int size, Pen pen, bool IsOpen, bool IsMine, bool IsFlagged, int NeighborMines, List<Brush> numbers)
        {
            PointF[] points = GetHexagonPoints(center, size);
            Brush closed = new SolidBrush(Color.Gray);
            Brush bombBrush = new SolidBrush(Color.Red);

            if (IsOpen)
            {
                if (IsMine)
                {
                    g.FillPolygon(bombBrush, points);
                }
                else if (NeighborMines != 0)
                {
                    DrawNeighbor(g, numbers, NeighborMines, center);
                }
            }
            else
            {
                g.FillPolygon(closed, points);
                if (IsFlagged)
                {
                    DrawFlag(g, center, size);
                }
            }
            g.DrawPolygon(pen, points);
        }
        //Отрисовка числа соседних мин
        private void DrawNeighbor(Graphics g, List<Brush> numbers, int num, Point center)
        {
            Font font = new Font("Arial", 14);
            string text = num.ToString();
            SizeF textSize = g.MeasureString(text, font);
            g.DrawString(text, font, numbers[num - 1], center.X - textSize.Width / 2, center.Y - textSize.Height / 2);
        }
        //Получение координат углов поля
        private PointF[] GetHexagonPoints(Point center, int size)
        {
            PointF[] points = new PointF[6];
            for (int i = 0; i < 6; i++)
            {
                double angle = Math.PI / 3 * i;
                points[i] = new PointF(
                    center.X + size * (float)Math.Cos(angle),
                    center.Y + size * (float)Math.Sin(angle)
                );
            }
            return points;
        }
        //Отрисовка флага
        private void DrawFlag(Graphics g, Point center, int size)
        {
            Brush flagBrush = new SolidBrush(Color.Red);
            float flagWidth = size * 0.5f;
            float flagHeight = size * 0.7f;
            PointF top = new PointF(center.X, center.Y - flagHeight / 2);
            PointF bottom = new PointF(center.X, center.Y + flagHeight / 2);
            PointF right = new PointF(center.X + flagWidth / 2, center.Y - flagHeight / 4);
            PointF[] flagPoints = { top, right, center };
            g.FillPolygon(flagBrush, flagPoints);

            Pen stickPen = new Pen(Color.Black, 2);
            g.DrawLine(stickPen, top, bottom);
            stickPen.Dispose();
        }
        //Отрисовка
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            if (animationTimer != null && animationTimer.Enabled && animationFrameIndex < animationFrames.Count)
            {
                // Центр экрана для анимации
                Point center = new Point(ClientSize.Width / 2, ClientSize.Height / 2);
                Image currentFrame = animationFrames[animationFrameIndex];
                e.Graphics.DrawImage(
                    currentFrame,
                    center.X - currentFrame.Width / 2,
                    center.Y - currentFrame.Height / 2
                );
                Font font = new Font("Arial", 24, FontStyle.Bold);
                Brush textBrush = new SolidBrush(Color.Black);
                SizeF textSize = g.MeasureString(animationText, font);
                float textX = (this.ClientSize.Width - textSize.Width) / 2;
                float textY = this.ClientSize.Height - textSize.Height - 70; // Отступ от нижнего края

                g.DrawString(animationText, font, textBrush, textX, textY);
            }
            else
            {
                // Отрисовка игрового поля
                int hexSize = 30;
                Pen pen = new Pen(Color.Black, 2);
                List<Brush> numbers = new List<Brush>
                {
                    new SolidBrush(Color.Blue),
                    new SolidBrush(Color.Green),
                    new SolidBrush(Color.Red),
                    new SolidBrush(Color.Magenta),
                    new SolidBrush(Color.Yellow),
                    new SolidBrush(Color.Orange)
                };

                float offsetX = 50;
                float offsetY = 80;

                for (int row = 0; row < hexField.Rows; row++)
                {
                    for (int col = 0; col < hexField.Cols; col++)
                    {
                        int x = (int)(offsetX + col * (hexSize * 1.5));
                        int y = (int)(offsetY + row * (hexSize * Math.Sqrt(3)) + (col % 2 == 0 ? 0 : (int)(hexSize * Math.Sqrt(3) / 2)));
                        Point center = new Point(x, y);

                        DrawHex(g, center, hexSize, pen, hexField.Cells[row, col].IsOpen, hexField.Cells[row, col].IsMine,
                            hexField.Cells[row, col].IsFlagged, hexField.Cells[row, col].NeighborMines, numbers);
                    }
                }

                // Отображение сообщения, если игра завершена
                if (isGameOver)
                {
                    isGameOver = false;
                    ShowGameResultMessage(gameResultMessage);
                }
            }    
        }
        //Метод для вывода результата игры
        private void ShowGameResultMessage(string message)
        {
            Invalidate(); // Перерисовка игрового поля, чтобы отобразить открытые бомбы
            using (Form messageBox = new Form())
            {
                messageBox.Text = "Результат игры";
                messageBox.StartPosition = FormStartPosition.CenterScreen;
                messageBox.Size = new Size(300, 200);
                messageBox.FormBorderStyle = FormBorderStyle.FixedDialog;
                messageBox.MaximizeBox = false;
                messageBox.MinimizeBox = false;
                messageBox.ControlBox = false;

                Label messageLabel = new Label()
                {
                    Text = message,
                    Font = new Font("Arial", 14, FontStyle.Bold),
                    AutoSize = false,
                    TextAlign = ContentAlignment.MiddleCenter,
                    Dock = DockStyle.Top,
                    Height = 80
                };

                Button returnButton = new Button()
                {
                    Text = "Вернуться в меню",
                    DialogResult = DialogResult.OK,
                    Size = new Size(150, 40),
                    Location = new Point((messageBox.ClientSize.Width - 150) / 2, 100)
                };

                returnButton.Click += (s, e) => messageBox.Close();

                messageBox.Controls.Add(messageLabel);
                messageBox.Controls.Add(returnButton);

                messageBox.AcceptButton = returnButton;

                messageBox.ShowDialog();
            }

            this.Close();
        }

        //Проверка на то, что точка находится на сегменте поля
        private bool IsPointInHexagon(Point mousePos, Point center, int size)
        {
            PointF[] hexPoints = GetHexagonPoints(center, size);
            using (GraphicsPath path = new GraphicsPath())
            {
                path.AddPolygon(hexPoints);
                return path.IsVisible(mousePos);
            }
        }
        //Взаимодействие мыши с игрой
        protected override void OnMouseClick(MouseEventArgs e)
        {
            if (isGameOver)
                return; // Игрок не может взаимодействовать после завершения игры

            int offsetX = 50;
            int offsetY = 80;

            for (int row = 0; row < hexField.Cells.GetLength(0); row++)
            {
                for (int col = 0; col < hexField.Cells.GetLength(1); col++)
                {
                    int x = offsetX + col * (int)(hexSize * 1.5);
                    int y = offsetY + row * (int)(hexSize * Math.Sqrt(3)) + (col % 2 == 0 ? 0 : (int)(hexSize * Math.Sqrt(3) / 2));
                    Point center = new Point(x, y);

                    if (IsPointInHexagon(e.Location, center, hexSize))
                    {
                        if (e.Button == MouseButtons.Left)
                        {
                            if (!hexField.Cells[row, col].IsOpen && !hexField.Cells[row, col].IsFlagged)
                            {
                                open_sound.Play();
                                if (hexField.Cells[row, col].IsMine)
                                {
                                    hexField.Cells[row, col].IsOpen = true;
                                }
                                else
                                {
                                    OpenCell(row, col);
                                }
                            }
                        }
                        else if (e.Button == MouseButtons.Right)
                        {
                            var cell = hexField.Cells[row, col];
                            if(!cell.IsOpen)
                            {
                                flag_sound.Play();
                                if (!cell.IsFlagged && !cell.IsOpen && bombCount > 0)
                                {
                                    cell.IsFlagged = true;
                                    bombCount--;
                                }
                                else if (cell.IsFlagged)
                                {
                                    cell.IsFlagged = false;
                                    bombCount++;
                                }
                            }
                            // Обновляем текст метки
                            UpdateBombCountLabel();
                        }

                        CheckGameOver(); // Проверяем, завершена ли игра
                        Invalidate(); // Перерисовываем поле
                        return;
                    }
                }
            }
        }

        //Открытие соседних полей при нажатии на пустое поле (рекурсия)
        private void OpenCell(int row, int col)
        {
            if (hexField.Cells[row, col].IsOpen || hexField.Cells[row, col].IsFlagged || hexField.Cells[row, col].IsMine)
            {
                return;
            }

            hexField.Cells[row, col].IsOpen = true;

            if (hexField.Cells[row, col].NeighborMines == 0)
            {
                for (int i = -1; i <= 1; i++)
                {
                    for (int j = -1; j <= 1; j++)
                    {
                        if (i == 0 && j == 0)
                            continue;

                        int newRow = row + i;
                        int newCol = col + j;

                        if (newRow >= 0 && newRow < hexField.Rows && newCol >= 0 && newCol < hexField.Cols)
                        {
                            OpenCell(newRow, newCol);
                        }
                    }
                }
            }
        }

        //Загрузка изображений для анимации взрыва
        private void LoadSprites(bool win)
        {
            if(win)
            {
                animationFrames = new List<Image>
                {
                    Image.FromFile(Path.Combine(Application.StartupPath, "win1.png")),
                    Image.FromFile(Path.Combine(Application.StartupPath, "win2.png")),
                    Image.FromFile(Path.Combine(Application.StartupPath, "win3.png")),
                    Image.FromFile(Path.Combine(Application.StartupPath, "win4.png")),
                    Image.FromFile(Path.Combine(Application.StartupPath, "win5.png")),
                    Image.FromFile(Path.Combine(Application.StartupPath, "win6.png")),
                };
            }
            else
            {
                animationFrames = new List<Image>
                {
                    Image.FromFile(Path.Combine(Application.StartupPath, "lose1.png")),
                    Image.FromFile(Path.Combine(Application.StartupPath, "lose2.png")),
                    Image.FromFile(Path.Combine(Application.StartupPath, "lose3.png")),
                    Image.FromFile(Path.Combine(Application.StartupPath, "lose4.png"))
                };
            }
            
        }
        //Метод запуска анимации
        private void StartAnimation(bool win)
        {
            animationFrameIndex = 0;
            bool first = true;
            animationTimer = new Timer
            {
                Interval = 200 // Интервал в миллисекундах между кадрами
            };
            animationTimer.Tick += (s, e) =>
            {
                if (animationFrameIndex < animationFrames.Count)
                { 
                   Invalidate(); // Перерисовка экрана
                }
                else
                {
                    animationTimer.Stop();
                    animationTimer.Dispose();
                    if (win)
                    {
                        Win();
                        isGameOver = true;
                    }
                       
                }
                animationFrameIndex++;
                if(win && first && animationFrameIndex == animationFrames.Count)
                {
                    animationFrameIndex = 0;
                    first = false;
                }
            };

            animationTimer.Start();
        }

        private void GameForm_Load(object sender, EventArgs e)
        {

        }
    }
}
