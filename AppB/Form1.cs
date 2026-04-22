using System;
using System.Data;
using System.Data.SQLite;
using System.Windows.Forms;

namespace AppB
{
    public partial class Form1 : Form
    {
      
        string connB = @"Data Source=C:\DataSQL\AppB.db;Version=3;";

        public Form1()
        {
            InitializeComponent();
        }

        // Load dữ liệu từ AppB
        private void btnLoad_Click(object sender, EventArgs e)
        {
            try
            {
                using (SQLiteConnection conn = new SQLiteConnection(connB))
                {
                    conn.Open();

                    // --- BƯỚC 1: Tự động tạo bảng nếu chưa có ---
                    // Việc này giúp tránh lỗi "no such table" khi file mới được tạo
                    string createTableQuery = "CREATE TABLE IF NOT EXISTS ProductsB (Name TEXT, Price REAL)";
                    using (var createCmd = new SQLiteCommand(createTableQuery, conn))
                    {
                        createCmd.ExecuteNonQuery();
                    }

                    // --- BƯỚC 2: Truy vấn dữ liệu ---
                    string query = "SELECT * FROM ProductsB";
                    using (var da = new SQLiteDataAdapter(query, conn))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        // Đổ dữ liệu vào GridView
                        dataGridView1.DataSource = dt;

                        // Thông báo số lượng dòng tìm thấy
                        if (dt.Rows.Count == 0)
                        {
                            MessageBox.Show("Kết nối thành công nhưng hiện tại chưa có dữ liệu trong bảng.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Hiện lỗi chi tiết nếu có vấn đề về DLL hoặc đường dẫn
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }
    }
}