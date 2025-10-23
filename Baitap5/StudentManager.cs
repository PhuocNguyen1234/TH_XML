using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using static System.Runtime.CompilerServices.RuntimeHelpers;
using static System.Windows.Forms.LinkLabel;

namespace Baitap5
{
    public partial class StudentManager : Form
    {
        public string path = Application.StartupPath + "\\Data\\student.xml";
        public XDocument doc;
        public int current = 0; // dòng hiện tại của DataGridView
        public int maxRow = 0;   // số dòng của DataGridView=số phần tử của tệp XML
        public string gr = "All";
        public StudentManager()
        {
            InitializeComponent();
        }

        public void initCombo()
        {
            doc = XDocument.Load(path);
            var list = doc.Descendants("student");

            string tmp = "All";
            this.cboClass.Items.Clear();
            this.cboClass.Items.Add("All");
            string group;

            ArrayList myClass = new ArrayList();

            foreach (XElement node in list)
            {
                group = node.Attribute("class").Value;
                if (!tmp.Contains(group))
                {
                    tmp = tmp + "," + group;
                    myClass.Add(group);
                }
            }

            myClass.Sort();
            for (int i = 0; i < myClass.Count - 1; i++)
            {
                this.cboClass.Items.Add(myClass[i]);
            }
        }
        private void btnQuit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void StudentManager_Load(object sender, EventArgs e)
        {
            initGrid(gr);
            if (dgvStudent.Rows.Count > 0)
            {
                dgvStudent.Rows[0].Selected = true;
                grid2textbox(0);
            }
        }
        public void grid2textbox(int cur)
        {
            // đưa dữ liệu dòng thứ cur lên textbox
            this.txtStudentCode.Text =
                 this.dgvStudent.Rows[cur].Cells[0].Value.ToString();
            this.txtFullName.Text =
                 this.dgvStudent.Rows[cur].Cells[1].Value.ToString();
            this.txtClass.Text =
                 this.dgvStudent.Rows[cur].Cells[2].Value.ToString();
            this.txtAddress.Text =
                 this.dgvStudent.Rows[cur].Cells[3].Value.ToString();
        }

        public void initGrid(string gr)
        {
            this.dgvStudent.ColumnCount = 4;
            this.dgvStudent.Columns[0].Name = "Code";
            this.dgvStudent.Columns[0].DefaultCellStyle
                .Alignment = DataGridViewContentAlignment.MiddleCenter;
            this.dgvStudent.Columns[0].HeaderCell
                .Style.Alignment = DataGridViewContentAlignment.MiddleRight;
            this.dgvStudent.Columns[0].Width = 85;

            this.dgvStudent.Columns[1].Name = "Name";
            this.dgvStudent.Columns[1].Width = 180;
            this.dgvStudent.Columns[2].Name = "Class";
            this.dgvStudent.Columns[2].DefaultCellStyle
                .Alignment = DataGridViewContentAlignment.MiddleCenter;
            this.dgvStudent.Columns[2].HeaderCell
                .Style.Alignment = DataGridViewContentAlignment.MiddleRight;
            this.dgvStudent.Columns[2].Width = 85;

            this.dgvStudent.Columns[3].Name = "Address";
            this.dgvStudent.Columns[3].Width = 180;

            this.dgvStudent.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvStudent.MultiSelect = false;

            Library lb = new Library();
            doc = lb.open(path);
            var list = doc.Descendants("student");
            string code, name, group, add = "";

            this.dgvStudent.Rows.Clear();
            foreach (XElement node in list)
            {
                group = node.Attribute("class").Value;
                if (gr == group || gr == "All")
                {
                    code = node.Attribute("code").Value;
                    name = node.Attribute("name").Value;
                    add = node.Attribute("address").Value;
                    this.dgvStudent.Rows.Add(code, name, group, add);
                }
            }
            maxRow = this.dgvStudent.RowCount - 1; // trừ dòng tiêu đề
            initCombo();
        }
        private void btnFind_Click(object sender, EventArgs e)
        {
            Library lb = new Library();
            string code = this.txtStudentCode.Text;
            XElement node = lb.find(code, path);
            emptyTextBox(true);

            if (node == null)
            {
                MessageBox.Show("Node not found or Student Code is empty");
            }
            else
            {
                this.txtStudentCode.Text = code;
                this.txtFullName.Text = node.Attribute("name").Value;
                this.txtClass.Text = node.Attribute("class").Value;
                this.txtAddress.Text = node.Attribute("address").Value;

                // Tìm và chọn dòng tương ứng trong DataGridView
                for (int i = 0; i < dgvStudent.Rows.Count; i++)
                {
                    if (dgvStudent.Rows[i].Cells[0].Value.ToString() == code)
                    {
                        current = i;
                        dgvStudent.Rows[current].Selected = true;
                        dgvStudent.CurrentCell = dgvStudent.Rows[current].Cells[0];
                        break;
                    }
                }
            }
        }
        private void txtStudentCode_TextChanged(object sender, EventArgs e)
        {
            this.txtFullName.Text = "";
            this.txtClass.Text = "";
            this.txtAddress.Text = "";
        }
        private void btnNew_Click(object sender, EventArgs e)
        {
            if (this.btnNew.Text == "New")
            {
                this.btnNew.Text = "Save";
                this.btnNew.ForeColor = Color.Red;
                emptyTextBox(true);
                this.txtStudentCode.Focus();
            }
            else
            {
                if (txtStudentCode.Text != "" && txtFullName.Text != "" &&
                            txtClass.Text != "" && txtAddress.Text != "")
                {
                    this.btnNew.Text = "New";
                    this.btnNew.ForeColor = Color.Black;
                    Library lb = new Library();
                    lb.insert(this.txtStudentCode.Text, this.txtFullName.Text,
                              this.txtClass.Text, this.txtAddress.Text, path);
                    initGrid(gr);

                    // Chọn dòng mới thêm (dòng cuối cùng)
                    if (dgvStudent.Rows.Count > 0)
                    {
                        current = dgvStudent.Rows.Count - 1;
                        dgvStudent.Rows[current].Selected = true;
                        dgvStudent.CurrentCell = dgvStudent.Rows[current].Cells[0];
                        grid2textbox(current);
                    }
                }
                else
                {
                    MessageBox.Show("Không để trống mọi fiels");
                    this.txtStudentCode.Focus();
                }
            }
        }

        public void emptyTextBox(bool ok)
        {
            if (ok)
            {
                this.txtStudentCode.Text = "";
            }
            this.txtFullName.Text = "";
            this.txtClass.Text = "";
            this.txtAddress.Text = "";
        }
        private void btnDelete_Click(object sender, EventArgs e)
        {
            Library lb = new Library();
            bool ok = false;
            string code = this.txtStudentCode.Text;
            DialogResult result =
                MessageBox.Show("You are sure to delete this node?",
                                 "Important Question",
                                 MessageBoxButtons.YesNo,
                                 MessageBoxIcon.Question);

            if (result == DialogResult.Yes && code.Trim() != "")
            {
                ok = lb.delete(code, path);
            }

            /* -------------- Chạy tốt, sử dụng LINQ ----------------
            doc.Descendants("student")
                .Where(x => (string)x.Attribute("code") == code) 
                .Remove();
            doc.Save(path);           
           ---------------------------------------------------------*/

            emptyTextBox(true);
            initGrid(gr);
            MessageBox.Show((ok == true ? "Removed!" :
                             "Don't remove or Node not found"));

            if (dgvStudent.Rows.Count > 0)
            {
                current = 0;
                dgvStudent.Rows[current].Selected = true;
                dgvStudent.CurrentCell = dgvStudent.Rows[current].Cells[0];
                grid2textbox(current);
            }
        }


        private void btnNext_Click(object sender, EventArgs e)
        {
            if (current < maxRow)
            {
                current++;
            }
            else
            {
                current = 0;
            }
            dgvStudent.Rows[current].Selected = true;
            dgvStudent.CurrentCell = dgvStudent.Rows[current].Cells[0];
            grid2textbox(current);
        }

        private void btnPrevious_Click(object sender, EventArgs e)
        {
            if (current > 0)
            {
                current--;
            }
            else
            {
                current = maxRow;
            }
            dgvStudent.Rows[current].Selected = true;
            dgvStudent.CurrentCell = dgvStudent.Rows[current].Cells[0];
            grid2textbox(current);
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            Library lb = new Library();
            if (this.btnUpdate.Text == "Update")
            {
                this.txtFullName.Focus();
                this.btnUpdate.Text = "Save";
                this.btnUpdate.ForeColor = Color.Red;
                this.txtStudentCode.Enabled = false;
            }
            else if (this.btnUpdate.Text == "Save" &&
                     this.txtFullName.Text != "" &&
                     this.txtClass.Text != "" &&
                     this.txtAddress.Text != "")
            {
                lb.update(this.txtStudentCode.Text,
                    this.txtFullName.Text,
                    this.txtClass.Text,
                    this.txtAddress.Text,
                    path);
                this.txtStudentCode.Enabled = true;
                this.btnUpdate.ForeColor = Color.Black;
                initGrid(gr);
                dgvStudent.Rows[current].Selected = true;
                dgvStudent.CurrentCell = dgvStudent.Rows[current].Cells[0];
                grid2textbox(current);
                this.btnUpdate.Text = "Update";
            }
            else
            {
                MessageBox.Show("Không để trống các field",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                this.txtFullName.Focus();
            }
        }

        private void btnSort_Click(object sender, EventArgs e)
        {
            MessageBox.Show("1- Đưa dữ liệu vào mảng, sắp mảng, đưa lại tệp XML \n 2 - Dùng câu lệnh LINQ, rất gọn.Sẽ trình bày ở chương sau.", "Thông báo",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);

            SortedDictionary<string, sv> student =
                             new SortedDictionary<string, sv>();
            XDocument xdoc = new XDocument();
            xdoc = XDocument.Load(path);
            //var list = xdoc.Descendants("student");
            var list = xdoc.Root.Nodes();
            foreach (XElement el in list)
            {
                sv s = new sv();
                string code = el.Attribute("code").Value;
                string name = el.Attribute("name").Value;
                string group = el.Attribute("class").Value;
                string address = el.Attribute("address").Value;
                s.name = name;
                s.group = group;
                s.address = address;
                student.Add(code, s);
            }
            MessageBox.Show("Sorted Dictiary of Object",
                "Information",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            XDocument doc = new XDocument(new XElement("dct"));
            foreach (var p in student)
            {
                XElement node = new XElement("student",
                    new XAttribute("code", p.Key),
                    new XAttribute("name", p.Value.name),
                    new XAttribute("class", p.Value.group),
                    new XAttribute("address", p.Value.address)
                    );
                doc.Root.Add(node);
            }
            doc.Save(path);

            initGrid(gr);
            if (dgvStudent.Rows.Count > 0)
            {
                current = 0;
                dgvStudent.Rows[current].Selected = true;
                dgvStudent.CurrentCell = dgvStudent.Rows[current].Cells[0];
                grid2textbox(current);
            }
        }

        private void dgvStudent_CellContentClick(object sender,
                     DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                current = e.RowIndex;
                dgvStudent.Rows[current].Selected = true;
                dgvStudent.CurrentCell = dgvStudent.Rows[current].Cells[0];
                this.txtStudentCode.Text =
                     this.dgvStudent.Rows[current].Cells[0].Value.ToString();
                this.txtFullName.Text =
                     this.dgvStudent.Rows[current].Cells[1].Value.ToString();
                this.txtClass.Text =
                     this.dgvStudent.Rows[current].Cells[2].Value.ToString();
                this.txtAddress.Text =
                     this.dgvStudent.Rows[current].Cells[3].Value.ToString();
            }
        }

        private void cboClass_SelectedIndexChanged(object sender, EventArgs e)
        {
            gr = this.cboClass.Text;
            initGrid(gr);
            if (dgvStudent.Rows.Count > 0)
            {
                current = 0;
                dgvStudent.Rows[current].Selected = true;
                dgvStudent.CurrentCell = dgvStudent.Rows[current].Cells[0];
                grid2textbox(current);
            }
        }

        private void dgvStudent_SelectionChanged(object sender, EventArgs e)
        {
            // Đặt lại font cho tất cả các dòng
            foreach (DataGridViewRow row in dgvStudent.Rows)
            {
                row.DefaultCellStyle.Font = new Font(dgvStudent.Font, FontStyle.Regular);
            }

            // In đậm dòng được chọn
            if (dgvStudent.SelectedRows.Count > 0)
            {
                dgvStudent.SelectedRows[0].DefaultCellStyle.Font = new Font(dgvStudent.Font, FontStyle.Bold);
            }
        }
    }
}