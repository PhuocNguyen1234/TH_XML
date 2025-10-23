namespace Bai2
{
    partial class Student
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            txtStudentCode = new TextBox();
            txtName = new TextBox();
            txtClass = new TextBox();
            btnInsert = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            label5 = new Label();
            cboClas = new ComboBox();
            dataGridView1 = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10F);
            label1.Location = new Point(40, 63);
            label1.Name = "label1";
            label1.Size = new Size(93, 19);
            label1.TabIndex = 0;
            label1.Text = "Student Code";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10F);
            label2.Location = new Point(40, 113);
            label2.Name = "label2";
            label2.Size = new Size(45, 19);
            label2.TabIndex = 0;
            label2.Text = "Name";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10F);
            label3.Location = new Point(40, 157);
            label3.Name = "label3";
            label3.Size = new Size(40, 19);
            label3.TabIndex = 0;
            label3.Text = "Class";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            label4.Location = new Point(35, 9);
            label4.Name = "label4";
            label4.Size = new Size(103, 28);
            label4.TabIndex = 1;
            label4.Text = "STUDENT";
            // 
            // txtStudentCode
            // 
            txtStudentCode.Font = new Font("Segoe UI", 10F);
            txtStudentCode.Location = new Point(145, 57);
            txtStudentCode.Name = "txtStudentCode";
            txtStudentCode.Size = new Size(217, 25);
            txtStudentCode.TabIndex = 2;
            // 
            // txtName
            // 
            txtName.Font = new Font("Segoe UI", 10F);
            txtName.Location = new Point(145, 107);
            txtName.Name = "txtName";
            txtName.Size = new Size(217, 25);
            txtName.TabIndex = 2;
            // 
            // txtClass
            // 
            txtClass.Font = new Font("Segoe UI", 10F);
            txtClass.Location = new Point(145, 151);
            txtClass.Name = "txtClass";
            txtClass.Size = new Size(217, 25);
            txtClass.TabIndex = 2;
            // 
            // btnInsert
            // 
            btnInsert.Font = new Font("Segoe UI", 10F);
            btnInsert.Location = new Point(145, 208);
            btnInsert.Name = "btnInsert";
            btnInsert.Size = new Size(75, 28);
            btnInsert.TabIndex = 6;
            btnInsert.Text = "Insert";
            btnInsert.UseVisualStyleBackColor = true;
            btnInsert.Click += btnInsert_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Font = new Font("Segoe UI", 10F);
            btnUpdate.Location = new Point(241, 208);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(75, 28);
            btnUpdate.TabIndex = 6;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.Font = new Font("Segoe UI", 10F);
            btnDelete.Location = new Point(335, 208);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(75, 28);
            btnDelete.TabIndex = 6;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 10F);
            label5.Location = new Point(459, 214);
            label5.Name = "label5";
            label5.Size = new Size(40, 19);
            label5.TabIndex = 0;
            label5.Text = "Class";
            // 
            // cboClas
            // 
            cboClas.Font = new Font("Segoe UI", 10F);
            cboClas.FormattingEnabled = true;
            cboClas.Location = new Point(519, 211);
            cboClas.Name = "cboClas";
            cboClas.Size = new Size(121, 25);
            cboClas.TabIndex = 7;
            cboClas.SelectedIndexChanged += cboClas_SelectedIndexChanged;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(12, 276);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(766, 150);
            dataGridView1.TabIndex = 8;
            // 
            // Student
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dataGridView1);
            Controls.Add(cboClas);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnInsert);
            Controls.Add(txtClass);
            Controls.Add(txtName);
            Controls.Add(txtStudentCode);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label5);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Student";
            Text = "Student";
            this.Load += new System.EventHandler(this.StudentForm_Load);
            this.dataGridView1.CellClick += new DataGridViewCellEventHandler(this.dgvStudent_CellClick);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private TextBox txtStudentCode;
        private TextBox txtName;
        private TextBox txtClass;
        private Button btnInsert;
        private Button btnUpdate;
        private Button btnDelete;
        private Label label5;
        private ComboBox cboClas;
        private DataGridView dataGridView1;
    }
}