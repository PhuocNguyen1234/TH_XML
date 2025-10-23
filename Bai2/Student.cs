using System;
using System.Data;
using System.Windows.Forms;
using System.Xml;

namespace Bai2
{
    public partial class Student : Form
    {
        private readonly string _path = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data", "students.xml");
        private readonly XmlDocument _doc = new XmlDocument();
        private DataTable _dataTable; // Thêm biến để lưu DataTable gốc

        public Student()
        {
            InitializeComponent();
            _dataTable = new DataTable(); // Khởi tạo DataTable
        }

        private void StudentForm_Load(object sender, EventArgs e)
        {
            LoadData();
            LoadClassComboBox(); // Tải danh sách lớp vào ComboBox
        }

        private void LoadData()
        {
            _dataTable = new DataTable("Students")
            {
                Columns =
                {
                    new DataColumn("StudentCode", typeof(string)),
                    new DataColumn("StudentName", typeof(string)),
                    new DataColumn("Class", typeof(string))
                }
            };

            try
            {
                Console.WriteLine($"Đường dẫn kiểm tra: {_path}");
                if (!System.IO.File.Exists(_path))
                {
                    MessageBox.Show($"Tệp students.xml không tồn tại tại: {_path}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                _doc.Load(_path);
                var studentNodes = _doc.SelectNodes("/ute/student");
                Console.WriteLine($"Số node student tìm thấy: {studentNodes?.Count ?? 0}");

                if (studentNodes == null || studentNodes.Count == 0)
                {
                    MessageBox.Show("Không tìm thấy node student trong tệp XML!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                foreach (XmlNode student in studentNodes)
                {
                    var codeNode = student.SelectSingleNode("code");
                    var nameNode = student.SelectSingleNode("name");
                    var classNode = student.SelectSingleNode("class");

                    if (codeNode == null || nameNode == null || classNode == null)
                    {
                        Console.WriteLine("Một hoặc nhiều node con không tồn tại trong student.");
                        continue;
                    }

                    var studentCode = codeNode.InnerText.Trim();
                    var studentName = nameNode.InnerText.Trim();
                    var studentClass = classNode.InnerText.Trim();

                    Console.WriteLine($"Code: {studentCode}, Name: {studentName}, Class: {studentClass}");

                    if (!string.IsNullOrWhiteSpace(studentCode))
                    {
                        _dataTable.Rows.Add(studentCode, studentName, studentClass);
                    }
                }

                Console.WriteLine($"Số hàng trong DataTable: {_dataTable.Rows.Count}");
                dataGridView1.DataSource = _dataTable;
                dataGridView1.Refresh();
                dataGridView1.AutoResizeColumns();
            }
            catch (XmlException ex)
            {
                MessageBox.Show($"Lỗi phân tích XML: {ex.Message}\nStackTrace: {ex.StackTrace}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (IOException ex)
            {
                MessageBox.Show($"Lỗi đọc tệp: {ex.Message}\nStackTrace: {ex.StackTrace}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi không xác định: {ex.Message}\nStackTrace: {ex.StackTrace}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadClassComboBox()
        {
            try
            {
                _doc.Load(_path);
                var studentNodes = _doc.SelectNodes("/ute/student");
                var classes = new HashSet<string>(); // Sử dụng HashSet để tránh trùng lặp

                if (studentNodes != null)
                {
                    foreach (XmlNode student in studentNodes)
                    {
                        var classNode = student.SelectSingleNode("class");
                        if (classNode != null)
                        {
                            classes.Add(classNode.InnerText.Trim());
                        }
                    }
                }

                cboClas.Items.Clear();
                cboClas.Items.Add("Tất cả"); // Thêm tùy chọn "Tất cả" để hiển thị toàn bộ dữ liệu
                cboClas.Items.AddRange(classes.ToArray());
                cboClas.SelectedIndex = 0; // Chọn "Tất cả" mặc định
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tải danh sách lớp: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cboClas_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboClas.SelectedItem == null) return;

            string selectedClass = cboClas.SelectedItem.ToString();
            var filteredTable = _dataTable.Clone(); // Sao chép cấu trúc DataTable

            if (selectedClass == "Tất cả")
            {
                foreach (DataRow row in _dataTable.Rows)
                {
                    filteredTable.ImportRow(row);
                }
            }
            else
            {
                var rows = _dataTable.Select($"Class = '{selectedClass}'");
                foreach (DataRow row in rows)
                {
                    filteredTable.ImportRow(row);
                }
            }

            dataGridView1.DataSource = filteredTable;
            dataGridView1.Refresh();
            dataGridView1.AutoResizeColumns();
        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            try
            {
                _doc.Load(_path);
                var root = _doc.DocumentElement;

                var existingStudent = root?.SelectSingleNode($"/ute/student[code[text()='{txtStudentCode.Text.Trim()}']]");
                if (existingStudent != null)
                {
                    MessageBox.Show("Mã sinh viên đã tồn tại!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var newStudent = _doc.CreateElement("student");
                var codeElement = _doc.CreateElement("code");
                codeElement.InnerText = txtStudentCode.Text.Trim();
                newStudent.AppendChild(codeElement);

                var nameElement = _doc.CreateElement("name");
                nameElement.InnerText = txtName.Text.Trim();
                newStudent.AppendChild(nameElement);

                var classElement = _doc.CreateElement("class");
                classElement.InnerText = txtClass.Text.Trim();
                newStudent.AppendChild(classElement);

                root?.AppendChild(newStudent);
                _doc.Save(_path);

                LoadData();
                LoadClassComboBox(); // Cập nhật ComboBox sau khi thêm
                ClearFields();
            }
            catch (XmlException ex)
            {
                MessageBox.Show($"Lỗi thao tác XML: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (IOException ex)
            {
                MessageBox.Show($"Lỗi ghi tệp: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi không xác định: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                _doc.Load(_path);
                var node = _doc.SelectSingleNode($"/ute/student[code[text()='{txtStudentCode.Text.Trim()}']]");
                if (node == null)
                {
                    MessageBox.Show("Không tìm thấy sinh viên để cập nhật!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var nameNode = node.SelectSingleNode("name");
                var classNode = node.SelectSingleNode("class");
                if (nameNode != null) nameNode.InnerText = txtName.Text.Trim();
                if (classNode != null) classNode.InnerText = txtClass.Text.Trim();

                _doc.Save(_path);
                LoadData();
                LoadClassComboBox(); // Cập nhật ComboBox sau khi cập nhật
                ClearFields();
            }
            catch (XmlException ex)
            {
                MessageBox.Show($"Lỗi thao tác XML: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (IOException ex)
            {
                MessageBox.Show($"Lỗi ghi tệp: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi không xác định: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                _doc.Load(_path);
                var node = _doc.SelectSingleNode($"/ute/student[code[text()='{txtStudentCode.Text.Trim()}']]");
                if (node == null)
                {
                    MessageBox.Show("Không tìm thấy sinh viên để xóa!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                node.ParentNode?.RemoveChild(node);
                _doc.Save(_path);
                LoadData();
                LoadClassComboBox(); // Cập nhật ComboBox sau khi xóa
                ClearFields();
            }
            catch (XmlException ex)
            {
                MessageBox.Show($"Lỗi thao tác XML: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (IOException ex)
            {
                MessageBox.Show($"Lỗi ghi tệp: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi không xác định: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvStudent_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                txtStudentCode.Text = dataGridView1.Rows[e.RowIndex].Cells["StudentCode"].Value?.ToString() ?? string.Empty;
                txtName.Text = dataGridView1.Rows[e.RowIndex].Cells["StudentName"].Value?.ToString() ?? string.Empty;
                txtClass.Text = dataGridView1.Rows[e.RowIndex].Cells["Class"].Value?.ToString() ?? string.Empty;
            }
        }

        private void ClearFields()
        {
            txtStudentCode.Text = string.Empty;
            txtName.Text = string.Empty;
            txtClass.Text = string.Empty;
        }
    }
}