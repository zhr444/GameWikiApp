using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Configuration;

namespace GameWikiApp.Data
{
    public static class DatabaseHelper
    {
        // Подхватываем строку подключения из App.config
        private static readonly string ConnectionString = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;

        public static DataTable GetTableData(string tableName)
        {
            DataTable dataTable = new DataTable();

            // Запрашиваем данные из нужной таблицы
            string query = $"SELECT * FROM [{tableName}]";

            using (SqlConnection connection = new SqlConnection(ConnectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                    {
                        adapter.Fill(dataTable);
                    }
                }
            }
            return dataTable;
        }
    }
}