using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO; // Для работы с файлами и папками
using Microsoft.Data.SqlClient;
using System.Windows.Forms;

namespace GameWikiApp
{
    public partial class EditForm : Form
    {
        private readonly string _tableName;
        private readonly string _connectionString;
        private readonly int? _recordId;
        private Dictionary<string, TextBox> _inputFields;

        public EditForm(string tableName, string connectionString, int? recordId = null)
        {
            _tableName = tableName;
            _connectionString = connectionString;
            _recordId = recordId;
            _inputFields = new Dictionary<string, TextBox>();

            this.Text = _recordId.HasValue ? "Изменить данные" : "Добавить новую запись";
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = Form1.IsDarkMode ? Color.FromArgb(35, 35, 40) : Color.FromArgb(245, 245, 250);

            BuildDynamicUI();
        }

        private void BuildDynamicUI()
        {
            int startY = 20;
            int startX = 20;
            bool isDark = Form1.IsDarkMode;

            Color textColor = isDark ? Color.White : Color.FromArgb(40, 40, 40);
            Color txtBgColor = isDark ? Color.FromArgb(45, 45, 50) : Color.White;

            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    string query = _recordId.HasValue ? $"SELECT * FROM [{_tableName}] WHERE Id = @id" : $"SELECT TOP 0 * FROM [{_tableName}]";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        if (_recordId.HasValue) cmd.Parameters.AddWithValue("@id", _recordId.Value);

                        SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);

                        foreach (DataColumn column in dt.Columns)
                        {
                            if (column.ColumnName == "Id") continue;

                            Label lbl = new Label();
                            lbl.Text = TranslateColumnName(column.ColumnName) + ":";
                            lbl.Location = new Point(startX, startY);
                            lbl.Font = new Font("Segoe UI", 10F);
                            lbl.ForeColor = textColor;
                            lbl.AutoSize = true;
                            this.Controls.Add(lbl);

                            TextBox txt = new TextBox();
                            txt.Font = new Font("Segoe UI", 11F);
                            txt.BackColor = txtBgColor;
                            txt.ForeColor = textColor;
                            txt.BorderStyle = BorderStyle.FixedSingle;

                            if (_recordId.HasValue && dt.Rows.Count > 0)
                            {
                                txt.Text = dt.Rows[0][column.ColumnName].ToString();
                            }

                            // --- МАГИЯ ДЛЯ КАРТИНОК ---
                            if (column.ColumnName == "ImagePath")
                            {
                                txt.Location = new Point(startX, startY + 25);
                                txt.Size = new Size(190, 27);
                                txt.ReadOnly = true; // Запрещаем вводить путь вручную

                                Button btnBrowse = new Button();
                                btnBrowse.Text = "📁 Обзор";
                                btnBrowse.Location = new Point(startX + 200, startY + 24);
                                btnBrowse.Size = new Size(100, 29);
                                btnBrowse.BackColor = Color.FromArgb(52, 152, 219);
                                btnBrowse.ForeColor = Color.White;
                                btnBrowse.FlatStyle = FlatStyle.Flat;
                                btnBrowse.FlatAppearance.BorderSize = 0;
                                btnBrowse.Cursor = Cursors.Hand;

                                // Логика выбора и копирования картинки
                                btnBrowse.Click += (s, e) => {
                                    OpenFileDialog ofd = new OpenFileDialog();
                                    ofd.Filter = "Картинки|*.jpg;*.jpeg;*.png;*.gif";
                                    if (ofd.ShowDialog() == DialogResult.OK)
                                    {
                                        string imgFolder = Path.Combine(Application.StartupPath, "Images");
                                        if (!Directory.Exists(imgFolder)) Directory.CreateDirectory(imgFolder); // Создаем папку, если ее нет

                                        string ext = Path.GetExtension(ofd.FileName);
                                        string newFileName = Guid.NewGuid().ToString() + ext; // Уникальное имя
                                        string targetPath = Path.Combine(imgFolder, newFileName);

                                        File.Copy(ofd.FileName, targetPath); // Копируем файл в нашу программу
                                        txt.Text = newFileName; // Сохраняем в текстовое поле только короткое имя
                                    }
                                };
                                this.Controls.Add(btnBrowse);
                            }
                            else
                            {
                                // Обычные поля на всю ширину
                                txt.Location = new Point(startX, startY + 25);
                                txt.Size = new Size(300, 27);
                            }

                            this.Controls.Add(txt);
                            _inputFields.Add(column.ColumnName, txt);
                            startY += 65;
                        }
                    }
                }

                Button btnSave = new Button();
                btnSave.Text = "💾 Сохранить";
                btnSave.Location = new Point(startX, startY + 10);
                btnSave.Size = new Size(300, 40);
                btnSave.BackColor = Color.FromArgb(46, 204, 113);
                btnSave.ForeColor = Color.White;
                btnSave.FlatStyle = FlatStyle.Flat;
                btnSave.FlatAppearance.BorderSize = 0;
                btnSave.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
                btnSave.Cursor = Cursors.Hand;
                btnSave.Click += BtnSave_Click;
                this.Controls.Add(btnSave);

                this.ClientSize = new Size(340, startY + 70);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки формы:\n{ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
            }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    SqlCommand cmd = new SqlCommand();
                    cmd.Connection = conn;

                    List<string> columns = new List<string>();
                    List<string> parameters = new List<string>();
                    List<string> updateSets = new List<string>();

                    foreach (var field in _inputFields)
                    {
                        string colName = field.Key;
                        string paramName = "@" + colName;
                        string value = field.Value.Text.Trim();

                        columns.Add(colName);
                        parameters.Add(paramName);
                        updateSets.Add($"{colName} = {paramName}");

                        if (string.IsNullOrEmpty(value))
                            cmd.Parameters.AddWithValue(paramName, DBNull.Value);
                        else
                            cmd.Parameters.AddWithValue(paramName, value);
                    }

                    if (_recordId.HasValue)
                    {
                        cmd.CommandText = $"UPDATE [{_tableName}] SET {string.Join(", ", updateSets)} WHERE Id = @id";
                        cmd.Parameters.AddWithValue("@id", _recordId.Value);
                    }
                    else
                    {
                        cmd.CommandText = $"INSERT INTO [{_tableName}] ({string.Join(", ", columns)}) VALUES ({string.Join(", ", parameters)})";
                    }

                    conn.Open();
                    cmd.ExecuteNonQuery();

                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении:\n{ex.Message}", "Ошибка БД", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string TranslateColumnName(string name)
        {
            switch (name)
            {
                case "Name": return "Название";
                case "Description": return "Описание";
                case "Health": return "Здоровье";
                case "Temperature": return "Температура";
                case "ItemType": return "Тип предмета";
                case "Material": return "Материал";
                case "BlastResistance": return "Взрывоустойчивость";
                case "Durability": return "Прочность";
                case "DefenseOrDamage": return "Защита / Урон";
                case "GrowthTime": return "Время роста";
                case "StatName": return "Характеристика";
                case "StatValue": return "Значение";
                case "ImagePath": return "Картинка";
                default: return name;
            }
        }
    }
}