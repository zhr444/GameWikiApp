using System;
using System.Drawing;
using Microsoft.Data.SqlClient;
using System.Windows.Forms;
using System.Configuration;

namespace GameWikiApp
{
    public partial class RegisterForm : Form
    {
        private readonly string _connectionString = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;

        private TextBox txtUsername;
        private TextBox txtPassword;
        private TextBox txtConfirmPassword;

        public RegisterForm()
        {
            InitializeComponent(); // Чтобы не ругался дизайнер
            BuildUI();             // Сами рисуем интерфейс
        }

        private void BuildUI()
        {
            this.Text = "Новый аккаунт";
            this.Size = new Size(350, 420);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.FromArgb(245, 245, 250); // Светлая тема (как у окна входа)
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            Color textColor = Color.FromArgb(40, 40, 40);

            // Заголовок
            Label lblTitle = new Label() { Text = "Регистрация", Font = new Font("Segoe UI Black", 16F, FontStyle.Bold), ForeColor = textColor, Location = new Point(80, 20), AutoSize = true };

            // Поле логина
            Label lblUser = new Label() { Text = "Придумайте логин:", Font = new Font("Segoe UI", 10F), ForeColor = textColor, Location = new Point(40, 70), AutoSize = true };
            txtUsername = new TextBox() { Location = new Point(40, 95), Size = new Size(250, 27), Font = new Font("Segoe UI", 11F), BorderStyle = BorderStyle.FixedSingle };

            // Поле пароля
            Label lblPass = new Label() { Text = "Придумайте пароль:", Font = new Font("Segoe UI", 10F), ForeColor = textColor, Location = new Point(40, 140), AutoSize = true };
            txtPassword = new TextBox() { Location = new Point(40, 165), Size = new Size(250, 27), Font = new Font("Segoe UI", 11F), BorderStyle = BorderStyle.FixedSingle, PasswordChar = '*' };

            // Поле подтверждения пароля
            Label lblConfirm = new Label() { Text = "Повторите пароль:", Font = new Font("Segoe UI", 10F), ForeColor = textColor, Location = new Point(40, 210), AutoSize = true };
            txtConfirmPassword = new TextBox() { Location = new Point(40, 235), Size = new Size(250, 27), Font = new Font("Segoe UI", 11F), BorderStyle = BorderStyle.FixedSingle, PasswordChar = '*' };

            // Кнопка регистрации
            Button btnReg = new Button() { Text = "Создать аккаунт", Location = new Point(40, 290), Size = new Size(250, 40), BackColor = Color.FromArgb(46, 204, 113), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10F, FontStyle.Bold), Cursor = Cursors.Hand };
            btnReg.FlatAppearance.BorderSize = 0;
            btnReg.Click += BtnReg_Click;

            this.Controls.AddRange(new Control[] { lblTitle, lblUser, txtUsername, lblPass, txtPassword, lblConfirm, txtConfirmPassword, btnReg });
        }

        private void BtnReg_Click(object sender, EventArgs e)
        {
            string user = txtUsername.Text.Trim();
            string pass = txtPassword.Text.Trim();
            string conf = txtConfirmPassword.Text.Trim();

            // Проверки на дурака
            if (string.IsNullOrEmpty(user) || string.IsNullOrEmpty(pass))
            {
                MessageBox.Show("Заполните все поля!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (pass != conf)
            {
                MessageBox.Show("Пароли не совпадают! Попробуйте еще раз.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    // 1. Проверяем, не занят ли логин
                    string checkQuery = "SELECT COUNT(*) FROM Users WHERE Username = @u";
                    using (SqlCommand checkCmd = new SqlCommand(checkQuery, conn))
                    {
                        checkCmd.Parameters.AddWithValue("@u", user);
                        conn.Open();
                        if ((int)checkCmd.ExecuteScalar() > 0)
                        {
                            MessageBox.Show("Этот логин уже занят. Придумайте другой.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }

                    // 2. Регистрируем пользователя (роль User по умолчанию)
                    string insertQuery = "INSERT INTO Users (Username, Password, Role) VALUES (@u, @p, 'User')";
                    using (SqlCommand insertCmd = new SqlCommand(insertQuery, conn))
                    {
                        insertCmd.Parameters.AddWithValue("@u", user);
                        insertCmd.Parameters.AddWithValue("@p", pass);
                        insertCmd.ExecuteNonQuery();

                        MessageBox.Show("Регистрация успешна! Теперь вы можете войти.", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.DialogResult = DialogResult.OK; // Сигнал, что всё прошло успешно
                        this.Close(); // Закрываем окно регистрации
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка БД: " + ex.Message, "Сбой", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}