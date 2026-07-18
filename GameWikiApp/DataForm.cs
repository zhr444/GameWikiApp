using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Text;
using Microsoft.Data.SqlClient;
using System.Windows.Forms;
using System.Configuration;

namespace GameWikiApp
{
    public partial class DataForm : Form
    {
        private readonly string _tableName;
        private readonly string _userRole;
        private readonly string _connectionString;

        private BindingSource _bindingSource;
        private DataTable _dataTable;

        // Поле для картинки
        private PictureBox _picPreview;

        public DataForm(string title, string tableName, string userRole)
        {
            InitializeComponent();

            this.Text = $"Справочник: {title}";
            _tableName = tableName;
            _userRole = userRole;
            _connectionString = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;

            // --- СОЗДАЕМ ОКОШКО ДЛЯ КАРТИНКИ СПРАВА ---
            _picPreview = new PictureBox();
            _picPreview.Dock = DockStyle.Right;
            _picPreview.Width = 300; // Ширина картинки
            _picPreview.SizeMode = PictureBoxSizeMode.Zoom;
            this.Controls.Add(_picPreview);
            _picPreview.BringToFront(); // Чтобы таблица не перекрывала картинку

            ApplyTheme();

            this.Load += DataForm_Load;

            txtSearch.TextChanged += TxtSearch_TextChanged;
            btnExport.Click += BtnExport_Click;

            btnAdd.Click += (s, e) => OpenEditor(null);
            btnEdit.Click += BtnEdit_Click;
            btnDelete.Click += BtnDelete_Click;

            // Событие: когда кликаем по строке, пытаемся загрузить картинку
            dataGridView1.SelectionChanged += DataGridView1_SelectionChanged;

            if (_userRole != "Admin")
            {
                btnAdd.Visible = false;
                btnEdit.Visible = false;
                btnDelete.Visible = false;
            }
        }

        private void DataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0 && dataGridView1.Columns.Contains("ImagePath"))
            {
                var cell = dataGridView1.SelectedRows[0].Cells["ImagePath"].Value;
                if (cell != null && cell != DBNull.Value && !string.IsNullOrEmpty(cell.ToString()))
                {
                    string fullPath = Path.Combine(Application.StartupPath, "Images", cell.ToString());
                    if (File.Exists(fullPath))
                    {
                        // Используем MemoryStream, чтобы программа не блокировала файл картинки
                        using (var ms = new MemoryStream(File.ReadAllBytes(fullPath)))
                        {
                            _picPreview.Image = Image.FromStream(ms);
                        }
                    }
                    else _picPreview.Image = null;
                }
                else _picPreview.Image = null;
            }
            else _picPreview.Image = null;
        }

        private void ApplyTheme()
        {
            bool isDark = Form1.IsDarkMode;

            this.BackColor = isDark ? Color.FromArgb(35, 35, 40) : Color.FromArgb(245, 245, 250);
            topPanel.BackColor = isDark ? Color.FromArgb(25, 25, 30) : Color.White;
            lblSearchTitle.ForeColor = isDark ? Color.White : Color.FromArgb(40, 40, 40);

            txtSearch.BackColor = isDark ? Color.FromArgb(45, 45, 50) : Color.FromArgb(250, 250, 250);
            txtSearch.ForeColor = isDark ? Color.White : Color.FromArgb(40, 40, 40);

            lblCount.ForeColor = Color.FromArgb(52, 152, 219);

            // Перекрашиваем фон под картинкой
            _picPreview.BackColor = isDark ? Color.FromArgb(30, 30, 35) : Color.FromArgb(235, 235, 240);
        }

        private void DataForm_Load(object sender, EventArgs e)
        {
            LoadDataFromDB();
        }

        private void LoadDataFromDB()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    SqlDataAdapter adapter = new SqlDataAdapter($"SELECT * FROM [{_tableName}]", conn);
                    _dataTable = new DataTable();
                    adapter.Fill(_dataTable);

                    _bindingSource = new BindingSource();
                    _bindingSource.DataSource = _dataTable;
                    dataGridView1.DataSource = _bindingSource;
                }

                ApplyGridSettings();
                FormatColumns();
                UpdateRecordCount();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки:\n{ex.Message}", "Сбой", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void OpenEditor(int? recordId)
        {
            EditForm editor = new EditForm(_tableName, _connectionString, recordId);
            if (editor.ShowDialog() == DialogResult.OK)
            {
                LoadDataFromDB();
            }
        }

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0) return;
            int id = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["Id"].Value);
            OpenEditor(id);
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0) return;

            int id = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["Id"].Value);
            string name = dataGridView1.SelectedRows[0].Cells["Name"].Value.ToString();

            if (MessageBox.Show($"Удалить запись '{name}'?", "Удаление", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    SqlCommand cmd = new SqlCommand($"DELETE FROM [{_tableName}] WHERE Id = @id", conn);
                    cmd.Parameters.AddWithValue("@id", id);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
                LoadDataFromDB();
            }
        }

        private void BtnExport_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog() { Filter = "CSV файл (*.csv)|*.csv", FileName = $"Экспорт_{_tableName}.csv" };
            if (sfd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    StringBuilder sb = new StringBuilder();
                    string[] cols = new string[dataGridView1.Columns.Count];
                    for (int i = 0; i < dataGridView1.Columns.Count; i++)
                        if (dataGridView1.Columns[i].Visible) cols[i] = dataGridView1.Columns[i].HeaderText;
                    sb.AppendLine(string.Join(";", Array.FindAll(cols, c => c != null)));

                    foreach (DataGridViewRow row in dataGridView1.Rows)
                    {
                        if (row.IsNewRow) continue;
                        string[] cells = new string[dataGridView1.Columns.Count];
                        for (int i = 0; i < dataGridView1.Columns.Count; i++)
                            if (dataGridView1.Columns[i].Visible) cells[i] = row.Cells[i].Value?.ToString().Replace(";", ",") ?? "";
                        sb.AppendLine(string.Join(";", Array.FindAll(cells, c => c != null)));
                    }
                    File.WriteAllText(sfd.FileName, sb.ToString(), Encoding.UTF8);
                    MessageBox.Show("Успешно сохранено!", "Экспорт", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex) { MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            }
        }

        private void TxtSearch_TextChanged(object sender, EventArgs e)
        {
            if (_bindingSource != null)
            {
                string f = txtSearch.Text.Trim().Replace("'", "''");
                _bindingSource.Filter = string.IsNullOrEmpty(f) ? "" : $"Name LIKE '%{f}%'";
                UpdateRecordCount();
            }
        }

        private void UpdateRecordCount()
        {
            if (_bindingSource != null) lblCount.Text = $"Найдено: {_bindingSource.Count}";
        }

        private void ApplyGridSettings()
        {
            bool isDark = Form1.IsDarkMode;

            dataGridView1.BackgroundColor = isDark ? Color.FromArgb(35, 35, 40) : Color.White;
            dataGridView1.GridColor = isDark ? Color.FromArgb(70, 70, 80) : Color.FromArgb(230, 230, 235);

            dataGridView1.DefaultCellStyle.BackColor = isDark ? Color.FromArgb(45, 45, 50) : Color.White;
            dataGridView1.DefaultCellStyle.ForeColor = isDark ? Color.White : Color.FromArgb(40, 40, 40);

            dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = isDark ? Color.FromArgb(25, 25, 30) : Color.FromArgb(235, 235, 240);
            dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = isDark ? Color.White : Color.FromArgb(40, 40, 40);

            dataGridView1.BorderStyle = BorderStyle.None;
            dataGridView1.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.RowHeadersVisible = _userRole == "Admin";

            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;
            dataGridView1.DefaultCellStyle.SelectionBackColor = Color.FromArgb(52, 152, 219);
            dataGridView1.DefaultCellStyle.SelectionForeColor = Color.White;
            dataGridView1.DefaultCellStyle.Font = new Font("Segoe UI", 11F);
            dataGridView1.RowTemplate.Height = 40;
            dataGridView1.EnableHeadersVisualStyles = false;
            dataGridView1.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridView1.ColumnHeadersHeight = 45;
        }

        private void FormatColumns()
        {
            // Скрываем технические поля от пользователя
            if (dataGridView1.Columns["Id"] != null) dataGridView1.Columns["Id"].Visible = false;
            if (dataGridView1.Columns["ImagePath"] != null) dataGridView1.Columns["ImagePath"].Visible = false;

            if (dataGridView1.Columns["Name"] != null) dataGridView1.Columns["Name"].HeaderText = "Название";
            if (dataGridView1.Columns["Description"] != null) dataGridView1.Columns["Description"].HeaderText = "Описание";

            switch (_tableName)
            {
                case "Mobs": if (dataGridView1.Columns["Health"] != null) dataGridView1.Columns["Health"].HeaderText = "Здоровье (HP)"; break;
                case "Biomes": if (dataGridView1.Columns["Temperature"] != null) dataGridView1.Columns["Temperature"].HeaderText = "Температура"; break;
                case "Items": if (dataGridView1.Columns["ItemType"] != null) dataGridView1.Columns["ItemType"].HeaderText = "Тип предмета"; break;
                case "Building":
                    if (dataGridView1.Columns["Material"] != null) dataGridView1.Columns["Material"].HeaderText = "Материал";
                    if (dataGridView1.Columns["BlastResistance"] != null) dataGridView1.Columns["BlastResistance"].HeaderText = "Взрывоустойчивость"; break;
                case "Equipment":
                    if (dataGridView1.Columns["Durability"] != null) dataGridView1.Columns["Durability"].HeaderText = "Прочность";
                    if (dataGridView1.Columns["DefenseOrDamage"] != null) dataGridView1.Columns["DefenseOrDamage"].HeaderText = "Защита / Урон"; break;
                case "Nature": if (dataGridView1.Columns["GrowthTime"] != null) dataGridView1.Columns["GrowthTime"].HeaderText = "Время роста"; break;
                case "PlayerStats":
                    if (dataGridView1.Columns["StatName"] != null) dataGridView1.Columns["StatName"].HeaderText = "Характеристика";
                    if (dataGridView1.Columns["StatValue"] != null) dataGridView1.Columns["StatValue"].HeaderText = "Значение"; break;
            }
        }
    }
}