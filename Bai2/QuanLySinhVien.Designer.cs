namespace Bai2
{
    partial class QuanLySinhVien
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
            linkStudent = new LinkLabel();
            linkLabel2 = new LinkLabel();
            linkLabel3 = new LinkLabel();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            label1.Location = new Point(249, 24);
            label1.Name = "label1";
            label1.Size = new Size(275, 37);
            label1.TabIndex = 0;
            label1.Text = "QUẢN LÝ SINH VIÊN";
            // 
            // linkStudent
            // 
            linkStudent.AutoSize = true;
            linkStudent.Font = new Font("Segoe UI", 13F);
            linkStudent.Location = new Point(377, 115);
            linkStudent.Name = "linkStudent";
            linkStudent.Size = new Size(168, 25);
            linkStudent.TabIndex = 1;
            linkStudent.TabStop = true;
            linkStudent.Text = "Danh sách sinh viên";
            linkStudent.LinkClicked += linkLabel1_LinkClicked;
            // 
            // linkLabel2
            // 
            linkLabel2.AutoSize = true;
            linkLabel2.Font = new Font("Segoe UI", 13F);
            linkLabel2.Location = new Point(374, 164);
            linkLabel2.Name = "linkLabel2";
            linkLabel2.Size = new Size(176, 25);
            linkLabel2.TabIndex = 1;
            linkLabel2.TabStop = true;
            linkLabel2.Text = "Bảng điểm học phần";
            // 
            // linkLabel3
            // 
            linkLabel3.AutoSize = true;
            linkLabel3.Font = new Font("Segoe UI", 13F);
            linkLabel3.Location = new Point(374, 216);
            linkLabel3.Name = "linkLabel3";
            linkLabel3.Size = new Size(171, 25);
            linkLabel3.TabIndex = 1;
            linkLabel3.TabStop = true;
            linkLabel3.Text = "Bảng điểm sinh viên";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.z4851236891356_34316cb549b996a940b27bd1c3cc401b;
            pictureBox1.Location = new Point(218, 92);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(129, 177);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 2;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // QuanLySinhVien
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(pictureBox1);
            Controls.Add(linkLabel3);
            Controls.Add(linkLabel2);
            Controls.Add(linkStudent);
            Controls.Add(label1);
            Name = "QuanLySinhVien";
            Text = "QuanLySinhVien";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private LinkLabel linkStudent;
        private LinkLabel linkLabel2;
        private LinkLabel linkLabel3;
        private PictureBox pictureBox1;
    }
}