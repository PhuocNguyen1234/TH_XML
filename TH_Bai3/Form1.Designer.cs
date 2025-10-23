namespace TH_Bai3
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            lklRDB2GRID = new LinkLabel();
            dgvRDB = new DataGridView();
            lkl3XML_1 = new LinkLabel();
            lkl3XML_2 = new LinkLabel();
            lklViewXML = new LinkLabel();
            dgvXML = new DataGridView();
            label3 = new Label();
            lklxml2sqlserver = new LinkLabel();
            ((System.ComponentModel.ISupportInitialize)dgvRDB).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvXML).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            label1.ForeColor = Color.Blue;
            label1.Location = new Point(92, 20);
            label1.Name = "label1";
            label1.Size = new Size(249, 20);
            label1.TabIndex = 0;
            label1.Text = "CONVERT RDB DATA TO XML FILE";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.ForeColor = Color.Red;
            label2.Location = new Point(92, 50);
            label2.Name = "label2";
            label2.Size = new Size(398, 15);
            label2.TabIndex = 0;
            label2.Text = "USING ADO.NET and SQL: SELECT FOR XML AUTO, ELEMENTS, ROOT('ute')";
            // 
            // lklRDB2GRID
            // 
            lklRDB2GRID.AutoSize = true;
            lklRDB2GRID.Location = new Point(92, 85);
            lklRDB2GRID.Name = "lklRDB2GRID";
            lklRDB2GRID.Size = new Size(116, 15);
            lklRDB2GRID.TabIndex = 1;
            lklRDB2GRID.TabStop = true;
            lklRDB2GRID.Text = "SQL SERVER TO GRID";
            lklRDB2GRID.LinkClicked += lklRDB2GRID_LinkClicked;
            // 
            // dgvRDB
            // 
            dgvRDB.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRDB.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvRDB.Location = new Point(92, 110);
            dgvRDB.Name = "dgvRDB";
            dgvRDB.Size = new Size(600, 150);
            dgvRDB.TabIndex = 2;
            // 
            // lkl3XML_1
            // 
            lkl3XML_1.AutoSize = true;
            lkl3XML_1.Location = new Point(92, 280);
            lkl3XML_1.Name = "lkl3XML_1";
            lkl3XML_1.Size = new Size(90, 15);
            lkl3XML_1.TabIndex = 3;
            lkl3XML_1.TabStop = true;
            lkl3XML_1.Text = "2 - RDB TO XML";
            lkl3XML_1.LinkClicked += lkl3XML_1_LinkClicked;
            // 
            // lkl3XML_2
            // 
            lkl3XML_2.AutoSize = true;
            lkl3XML_2.Location = new Point(230, 280);
            lkl3XML_2.Name = "lkl3XML_2";
            lkl3XML_2.Size = new Size(96, 15);
            lkl3XML_2.TabIndex = 4;
            lkl3XML_2.TabStop = true;
            lkl3XML_2.Text = "3 - XML TO GRID";
            lkl3XML_2.LinkClicked += lkl3XML_2_LinkClicked;
            // 
            // dgvXML
            // 
            dgvXML.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvXML.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvXML.Location = new Point(92, 310);
            dgvXML.Name = "dgvXML";
            dgvXML.Size = new Size(600, 150);
            dgvXML.TabIndex = 6;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            label3.Location = new Point(359, 20);
            label3.Name = "label3";
            label3.Size = new Size(286, 20);
            label3.TabIndex = 0;
            label3.Text = "Nguyễn Hữu Phước - 23115053122132\r\n";
            // 
            // lklxml2sqlserver
            // 
            lklxml2sqlserver.AutoSize = true;
            lklxml2sqlserver.Location = new Point(575, 280);
            lklxml2sqlserver.Name = "lklxml2sqlserver";
            lklxml2sqlserver.Size = new Size(131, 15);
            lklxml2sqlserver.TabIndex = 5;
            lklxml2sqlserver.TabStop = true;
            lklxml2sqlserver.Text = "5 - XML TO SQL SERVER";
            lklxml2sqlserver.LinkClicked += capnhatxml_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 500);
            Controls.Add(dgvXML);
            Controls.Add(dgvRDB);
            Controls.Add(lklxml2sqlserver);
            Controls.Add(lklViewXML);
            Controls.Add(lkl3XML_2);
            Controls.Add(lkl3XML_1);
            Controls.Add(lklRDB2GRID);
            Controls.Add(label2);
            Controls.Add(label3);
            Controls.Add(label1);
            Name = "Form1";
            Text = "SQL Server to XML Converter";
            ((System.ComponentModel.ISupportInitialize)dgvRDB).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvXML).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private LinkLabel lklRDB2GRID;
        private DataGridView dgvRDB;
        private LinkLabel lkl3XML_1;
        private LinkLabel lkl3XML_2;
        private LinkLabel lklViewXML;
        private DataGridView dgvXML;
        private Label label3;
        private LinkLabel lklxml2sqlserver;
    }
}