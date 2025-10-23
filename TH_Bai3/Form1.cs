using System;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using System.Xml;

namespace TH_Bai3
{
    public partial class Form1 : Form
    {
        private SqlConnection con;
        private string connString = @"Server=ADMIN-PC;Database=UTE;Integrated Security=True;TrustServerCertificate=True;";
        private string basePath = @"E:\UTE_Chuyen_nganh\Nam3\TH_Cong_nghe_XML\TH_Bai3\bin\Debug\net8.0-windows\"; // Đường dẫn thống nhất

        public Form1()
        {
            InitializeComponent();
            Connect();
            InitGrid(dgvRDB);
            InitGrid(dgvXML);
            // Thêm nhãn lklxml2sqlserver trên giao diện
            Label lklxml2sqlserver = new Label();
            lklxml2sqlserver.Name = "lklxml2sqlserver";
            lklxml2sqlserver.Text = "Convert XML to RDB";
            lklxml2sqlserver.Location = new System.Drawing.Point(10, 10);
            this.Controls.Add(lklxml2sqlserver);
        }

        private void Connect()
        {
            con = new SqlConnection(connString);
        }

        /// <summary>
        /// Định dạng DataGridView
        /// </summary>
        private void InitGrid(DataGridView dgv)
        {
            dgv.AutoGenerateColumns = false;
            dgv.ColumnCount = 4;

            dgv.Columns[0].Name = "Code";
            dgv.Columns[0].DataPropertyName = "scode";
            dgv.Columns[0].Width = 70;

            dgv.Columns[1].Name = "Name";
            dgv.Columns[1].DataPropertyName = "sname";
            dgv.Columns[1].Width = 170;

            dgv.Columns[2].Name = "Class";
            dgv.Columns[2].DataPropertyName = "class";
            dgv.Columns[2].Width = 80;

            dgv.Columns[3].Name = "Address";
            dgv.Columns[3].DataPropertyName = "address";
            dgv.Columns[3].Width = 170;

            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        /// <summary>
        /// 1) Load dữ liệu từ SQL Server sang dgvRDB
        /// </summary>
        private void lklRDB2GRID_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            try
            {
                string sql = "SELECT * FROM student";
                DataTable dt = new DataTable();

                using (SqlDataAdapter da = new SqlDataAdapter(sql, con))
                {
                    da.Fill(dt);
                }

                dgvRDB.DataSource = dt;
                MessageBox.Show("Đã load dữ liệu từ SQL. Số dòng: " + dt.Rows.Count);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi load dữ liệu SQL: " + ex.Message);
            }
        }

        /// <summary>
        /// 2) Xuất dữ liệu sang file XML
        /// </summary>
        private void lkl3XML_1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            try
            {
                string xmlPath = Path.Combine(basePath, "student.xml");
                string sql = "SELECT * FROM student FOR XML AUTO, ELEMENTS, ROOT('ute')";
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    con.Open();
                    using (XmlReader xr = cmd.ExecuteXmlReader())
                    {
                        XmlDocument doc = new XmlDocument();
                        doc.Load(xr);
                        doc.Save(xmlPath);
                    }
                    con.Close();
                }
                MessageBox.Show("Đã lưu file XML: " + xmlPath);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tạo XML: " + ex.Message);
                if (con.State == ConnectionState.Open) con.Close();
            }
        }

        /// <summary>
        /// 3) Load file XML vào dgvXML
        /// </summary>
        private void lkl3XML_2_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            try
            {
                string xmlPath = Path.Combine(basePath, "student.xml");
                if (!File.Exists(xmlPath))
                {
                    MessageBox.Show("File XML chưa tồn tại. Hãy export trước.");
                    return;
                }

                DataSet ds = new DataSet();
                ds.ReadXml(xmlPath);

                if (ds.Tables.Count > 0)
                {
                    dgvXML.DataSource = ds.Tables[0];
                    MessageBox.Show("Đã load dữ liệu từ XML. Số dòng: " + ds.Tables[0].Rows.Count);
                }
                else
                {
                    MessageBox.Show("Không tìm thấy dữ liệu trong XML.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi load XML: " + ex.Message);
            }
        }

        private void capnhatxml_Click(object sender, EventArgs e)
        {
            try
            {
                // Xóa từng bảng dữ liệu
                InsertOrUpDateSQL("delete from student");
                InsertOrUpDateSQL("delete from [user]"); // Sửa thành [user]
                // Cập nhập toàn bộ dữ liệu các bảng
                CapNhapTungBang("student");
                CapNhapTungBang("user");
                MessageBox.Show("Cập nhập SQL server thành công");
            }
            catch (Exception ex)
            {
                MessageBox.Show("" + ex);
            }
        }

        public DataTable HienThi(string file)
        {
            DataTable dt = new DataTable();
            string FilePath = file; // Sử dụng đường dẫn được truyền vào
            if (File.Exists(FilePath))
            {
                DataSet ds = new DataSet();
                System.IO.FileStream fsReadXML = new System.IO.FileStream(FilePath, System.IO.FileMode.Open);
                ds.ReadXml(fsReadXML);
                DataView dv = new DataView(ds.Tables[0]);
                dt = dv.Table;
                fsReadXML.Close();
            }
            else
            {
                MessageBox.Show("File XML '" + file + "' không tồn tại");
            }
            return dt;
        }

        public void InsertOrUpDateSQL(string sql)
        {
            Connect();
            con.Open();
            SqlCommand cmd = new SqlCommand(sql, con);
            cmd.ExecuteNonQuery();
            con.Close();
        }

        void CapNhapTungBang(string tenBang)
        {
            // Xây dựng đường dẫn file XML
            string duongDan = Path.Combine(basePath, tenBang + ".xml");
            DataTable table = HienThi(duongDan);

            // Kiểm tra dữ liệu trước khi xử lý
            if (table.Rows.Count == 0)
            {
                MessageBox.Show($"Không có dữ liệu trong file XML: {duongDan}");
                return;
            }

            // Xử lý từng dòng trong DataTable
            for (int i = 0; i < table.Rows.Count; i++)
            {
                string tableName = tenBang;
                if (tenBang.ToLower() == "user")
                    tableName = "[user]";

                string sql = $"insert into {tableName} values(";
                for (int j = 0; j < table.Columns.Count - 1; j++)
                {
                    sql += "N'" + table.Rows[i][j].ToString().Trim() + "',";
                }
                sql += "N'" + table.Rows[i][table.Columns.Count - 1].ToString().Trim() + "')";
                InsertOrUpDateSQL(sql);
            }
        }
    }
}