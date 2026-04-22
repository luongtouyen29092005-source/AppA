using System;
using System.Data.SQLite;
using System.Windows.Forms;

namespace AppA
{
    public partial class Form1 : Form
    {
        string connA = @"Data Source=C:\DataSQL\AppA.db;Version=3;";
        string connB = @"Data Source=C:\DataSQL\AppB.db;Version=3;";

        public Form1()
        {
            InitializeComponent();
        }

        // Thêm dữ liệu vào CSDL AppA
        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                using (SQLiteConnection conn = new SQLiteConnection(connA))
                {
                    conn.Open();

                    // --- BƯỚC QUAN TRỌNG: Tự động tạo bảng ProductsA nếu chưa có ---
                    string createTableQuery = "CREATE TABLE IF NOT EXISTS ProductsA (Name TEXT, Price REAL)";
                    using (var createCmd = new SQLiteCommand(createTableQuery, conn))
                    {
                        createCmd.ExecuteNonQuery();
                    }

                    // Thực hiện Insert dữ liệu
                    string query = "INSERT INTO ProductsA (Name, Price) VALUES (@name, @price)";
                    using (var cmd = new SQLiteCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@name", txtName.Text);
                        // Dùng TryParse để tránh lỗi khi nhập sai định dạng số
                        decimal price;
                        decimal.TryParse(txtPrice.Text, out price);
                        cmd.Parameters.AddWithValue("@price", price);

                        cmd.ExecuteNonQuery();
                    }
                }
                MessageBox.Show("Thêm vào AppA thành công!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        // Đồng bộ dữ liệu từ AppA sang AppB
        private void btnSyncToB_Click(object sender, EventArgs e)
        {
            try
            {
                using (SQLiteConnection connA = new SQLiteConnection(this.connA))
                using (SQLiteConnection connB = new SQLiteConnection(this.connB))
                {
                    connA.Open();
                    connB.Open();

                    // Đảm bảo bảng ProductsB ở AppB cũng tồn tại
                    string createTableB = "CREATE TABLE IF NOT EXISTS ProductsB (Name TEXT, Price REAL)";
                    using (var createCmdB = new SQLiteCommand(createTableB, connB))
                    {
                        createCmdB.ExecuteNonQuery();
                    }

                    // Lấy dữ liệu từ ProductsA
                    string query = "SELECT Name, Price FROM ProductsA";
                    using (var cmd = new SQLiteCommand(query, connA))
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string insert = "INSERT INTO ProductsB (Name, Price) VALUES (@name, @price)";
                            using (var cmdB = new SQLiteCommand(insert, connB))
                            {
                                cmdB.Parameters.AddWithValue("@name", reader["Name"]);
                                cmdB.Parameters.AddWithValue("@price", reader["Price"]);
                                cmdB.ExecuteNonQuery();
                            }
                        }
                    }
                }
                MessageBox.Show("Đồng bộ sang AppB thành công!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi đồng bộ: " + ex.Message);
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }
    }
}