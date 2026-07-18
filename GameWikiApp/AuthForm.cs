using System;
using Microsoft.Data.SqlClient;
using System.Windows.Forms;
using System.Configuration;

namespace GameWikiApp
{
    public partial class AuthForm : Form
    {
        private readonly string _connectionString = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;

        public bool IsAuthenticated { get; private set; } = false;
        public string UserRole { get; private set; } = "User";

        public AuthForm()
        {
            InitializeComponent();

            btnLogin.Click += BtnLogin_Click;
            btnRegister.Click += BtnRegister_Click;
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();
             
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Введите логин и пароль!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 🔐 ШИФРУЕМ ВВЕДЕННЫЙ ПАРОЛЬ ПЕРЕД ПРОВЕРКОЙ В БАЗЕ
            string hashedPassword = SecurityHelper.HashPassword(password);

            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    string query = "SELECT Role FROM Users WHERE Username = @u AND Password = @p";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@u", username);
                        cmd.Parameters.AddWithValue("@p", hashedPassword); // Передаем зашифрованный пароль

                        conn.Open();
                        object result = cmd.ExecuteScalar();

                        if (result != null)
                        {
                            IsAuthenticated = true;
                            UserRole = result.ToString();
                            this.Close(); // Пускаем в главное меню
                        }
                        else
                        {
                            MessageBox.Show("Неверный логин или пароль!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show("Ошибка БД: " + ex.Message, "Сбой", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void BtnRegister_Click(object sender, EventArgs e)
        {
            // Открываем новую красивую форму регистрации
            RegisterForm regForm = new RegisterForm();

            // Если регистрация прошла успешно
            if (regForm.ShowDialog() == DialogResult.OK)
            {
                // Очищаем поля логина и пароля, чтобы пользователь ввел новые данные
                txtUsername.Text = "";
                txtPassword.Text = "";
            }
        }
    }
}