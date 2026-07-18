using System;
using System.Drawing;
using System.Windows.Forms;

namespace GameWikiApp
{
    public partial class Form1 : Form
    {
        public static string CurrentUserRole = "User";
        public static bool IsDarkMode = false; // Глобальный переключатель темы

        public Form1()
        {
            InitializeComponent();

            this.Load += Form1_Load;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            this.Hide(); // Прячем пустое меню

            // 1. ЗАПУСКАЕМ КРАСИВЫЙ ЭКРАН ЗАГРУЗКИ
            SplashForm splash = new SplashForm();
            splash.ShowDialog();

            // 2. ЗАПУСКАЕМ ОКНО АВТОРИЗАЦИИ
            AuthForm authForm = new AuthForm();
            authForm.ShowDialog();

            if (authForm.IsAuthenticated)
            {
                CurrentUserRole = authForm.UserRole;
                this.Text = $"Game Wiki | Режим: {(CurrentUserRole == "Admin" ? "Администратор" : "Пользователь")}";
                BuildMenuUI(); // Строим меню с учетом выбранной темы
                this.Show();
            }
            else
            {
                Application.Exit();
            }
        }

        private void BuildMenuUI()
        {
            // Очищаем форму от старых кнопок перед перерисовкой
            this.Controls.Clear();
            this.ClientSize = new Size(570, 310);

            // Определяем цвета в зависимости от состояния IsDarkMode
            Color bgColor = IsDarkMode ? Color.FromArgb(35, 35, 40) : Color.FromArgb(245, 245, 250);
            Color textColor = IsDarkMode ? Color.White : Color.FromArgb(40, 40, 40);
            Color btnBgColor = IsDarkMode ? Color.FromArgb(45, 45, 50) : Color.White;
            Color borderColor = IsDarkMode ? Color.FromArgb(70, 70, 80) : Color.FromArgb(220, 220, 225);

            this.BackColor = bgColor;

            int btnWidth = 165, btnHeight = 50, spacing = 15, startX = 20, startY = 20;

            // Создаем кнопки с учетом выбранной темы
            Button btnMobs = CreateMenuButton("Мобы", startX, startY, btnBgColor, textColor, borderColor);
            btnMobs.Click += (s, e) => OpenCategory("Мобы", "Mobs");

            Button btnBiomes = CreateMenuButton("Биомы", startX + btnWidth + spacing, startY, btnBgColor, textColor, borderColor);
            btnBiomes.Click += (s, e) => OpenCategory("Биомы", "Biomes");

            // Кнопка Инфо всегда синяя
            Button btnLoad = CreateMenuButton("Инфо", startX + (btnWidth + spacing) * 2, startY, Color.FromArgb(52, 152, 219), Color.White, Color.Empty);
            btnLoad.Click += (s, e) => MessageBox.Show($"Вы вошли как: {CurrentUserRole}\nТема: {(IsDarkMode ? "Темная" : "Светлая")}", "Статус", MessageBoxButtons.OK, MessageBoxIcon.Information);

            Button btnItems = CreateMenuButton("Предметы", startX, startY + btnHeight + spacing, btnBgColor, textColor, borderColor);
            btnItems.Click += (s, e) => OpenCategory("Предметы", "Items");

            Button btnBuilding = CreateMenuButton("Строительство", startX + btnWidth + spacing, startY + btnHeight + spacing, btnBgColor, textColor, borderColor);
            btnBuilding.Click += (s, e) => OpenCategory("Строительство", "Building");

            // --- НОВАЯ КНОПКА: ПЕРЕКЛЮЧАТЕЛЬ ТЕМЫ ---
            Button btnTheme = CreateMenuButton(IsDarkMode ? "☀️ Светлая тема" : "🌙 Темная тема", startX + (btnWidth + spacing) * 2, startY + btnHeight + spacing, btnBgColor, textColor, borderColor);
            btnTheme.Click += BtnTheme_Click;

            Button btnEquipment = CreateMenuButton("Экипировка", startX, startY + (btnHeight + spacing) * 2, btnBgColor, textColor, borderColor);
            btnEquipment.Click += (s, e) => OpenCategory("Экипировка", "Equipment");

            Button btnNature = CreateMenuButton("Природа", startX + btnWidth + spacing, startY + (btnHeight + spacing) * 2, btnBgColor, textColor, borderColor);
            btnNature.Click += (s, e) => OpenCategory("Природа", "Nature");

            Button btnPlayer = CreateMenuButton("Игрок", startX, startY + (btnHeight + spacing) * 3, btnBgColor, textColor, borderColor);
            btnPlayer.Click += (s, e) => OpenCategory("Игрок", "PlayerStats");

            // Кнопка выхода всегда красная
            Button btnExit = CreateMenuButton("Выход", startX + (btnWidth + spacing) * 2, startY + (btnHeight + spacing) * 3, Color.FromArgb(231, 76, 60), Color.White, Color.Empty);
            btnExit.Click += (s, e) => Application.Exit();

            // Добавляем все на форму
            this.Controls.AddRange(new Control[] { btnMobs, btnBiomes, btnLoad, btnItems, btnBuilding, btnTheme, btnEquipment, btnNature, btnPlayer, btnExit });
        }

        private void BtnTheme_Click(object sender, EventArgs e)
        {
            // Меняем флаг темы на противоположный и мгновенно перерисовываем меню
            IsDarkMode = !IsDarkMode;
            BuildMenuUI();
        }

        private Button CreateMenuButton(string text, int x, int y, Color backColor, Color foreColor, Color borderColor)
        {
            Button btn = new Button()
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(165, 50),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                Cursor = Cursors.Hand,
                BackColor = backColor,
                ForeColor = foreColor
            };

            // Если передана рамка - рисуем её, если Color.Empty - убираем рамку полностью
            if (borderColor != Color.Empty)
            {
                btn.FlatAppearance.BorderColor = borderColor;
                btn.FlatAppearance.BorderSize = 1;
            }
            else
            {
                btn.FlatAppearance.BorderSize = 0;
            }

            return btn;
        }

        private void OpenCategory(string title, string tableName)
        {
            try
            {
                DataForm dataForm = new DataForm(title, tableName, CurrentUserRole);
                dataForm.ShowDialog();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }
    }
}