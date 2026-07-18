using System;
using System.Drawing;
using System.Windows.Forms;

namespace GameWikiApp
{
    public partial class SplashForm : Form
    {
        private Timer _timer;
        private ProgressBar _progressBar;
        private Label _lblStatus;

        public SplashForm()
        {
            InitializeComponent(); // Обязательная строчка для связи с дизайнером

            // Настраиваем окно (без системных рамок, строго по центру)
            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Size = new Size(450, 250);
            this.BackColor = Color.FromArgb(30, 30, 35); // Глубокий темный фон

            // Логотип 
            Label lblLogo = new Label();
            lblLogo.Text = "GAME WIKI";
            lblLogo.Font = new Font("Segoe UI Black", 34F, FontStyle.Bold);
            lblLogo.ForeColor = Color.FromArgb(46, 204, 113); // Фирменный изумрудный
            lblLogo.AutoSize = true;
            lblLogo.Location = new Point(70, 60);

            // Подзаголовок
            Label lblSub = new Label();
            lblSub.Text = "Ultimate Encyclopedia";
            lblSub.Font = new Font("Segoe UI", 12F, FontStyle.Regular);
            lblSub.ForeColor = Color.LightGray;
            lblSub.AutoSize = true;
            lblSub.Location = new Point(140, 120);

            // Текст статуса загрузки
            _lblStatus = new Label();
            _lblStatus.Text = "Инициализация движка...";
            _lblStatus.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
            _lblStatus.ForeColor = Color.Gray;
            _lblStatus.AutoSize = true;
            _lblStatus.Location = new Point(10, 210);

            // Полоса загрузки в самом низу
            _progressBar = new ProgressBar();
            _progressBar.Style = ProgressBarStyle.Continuous;
            _progressBar.Size = new Size(450, 8);
            _progressBar.Location = new Point(0, 242);

            // Добавляем элементы на форму
            this.Controls.Add(lblLogo);
            this.Controls.Add(lblSub);
            this.Controls.Add(_lblStatus);
            this.Controls.Add(_progressBar);

            // Настраиваем таймер (скорость загрузки)
            _timer = new Timer();
            _timer.Interval = 25;
            _timer.Tick += Timer_Tick;

            // Запускаем анимацию сразу после загрузки окна
            this.Load += (s, e) => _timer.Start();
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            _progressBar.Value += 2; // Двигаем полосу

            // Меняем текст статуса
            if (_progressBar.Value == 20) _lblStatus.Text = "Подключение к базе данных...";
            if (_progressBar.Value == 50) _lblStatus.Text = "Загрузка структур мобов и биомов...";
            if (_progressBar.Value == 80) _lblStatus.Text = "Построение интерфейса...";

            if (_progressBar.Value >= 100)
            {
                _timer.Stop();
                this.DialogResult = DialogResult.OK;
                this.Close(); // Закрываем экран загрузки
            }
        }
    }
}