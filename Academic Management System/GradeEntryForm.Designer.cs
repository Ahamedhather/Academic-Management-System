namespace Academic_Management_System
{
    partial class GradeEntryForm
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.dgvGrades = new Guna.UI2.WinForms.Guna2DataGridView();
            this.guna2Panel1 = new Guna.UI2.WinForms.Guna2Panel();
            this.txtGradeID = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.dtExamDate = new Guna.UI2.WinForms.Guna2DateTimePicker();
            this.bntclear = new Guna.UI2.WinForms.Guna2Button();
            this.bntdelete = new Guna.UI2.WinForms.Guna2Button();
            this.bntupdate = new Guna.UI2.WinForms.Guna2Button();
            this.bntadd = new Guna.UI2.WinForms.Guna2Button();
            this.cmbSubject = new Guna.UI2.WinForms.Guna2ComboBox();
            this.txtSearch = new Guna.UI2.WinForms.Guna2TextBox();
            this.txtMarks = new Guna.UI2.WinForms.Guna2TextBox();
            this.guna2HtmlLabel1 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.cmbStudent = new Guna.UI2.WinForms.Guna2ComboBox();
            this.txtExamName = new Guna.UI2.WinForms.Guna2ComboBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgvGrades)).BeginInit();
            this.guna2Panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgvGrades
            // 
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.White;
            this.dgvGrades.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvGrades.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvGrades.ColumnHeadersHeight = 20;
            this.dgvGrades.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvGrades.DefaultCellStyle = dataGridViewCellStyle3;
            this.dgvGrades.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.dgvGrades.Location = new System.Drawing.Point(242, 94);
            this.dgvGrades.Name = "dgvGrades";
            this.dgvGrades.RowHeadersVisible = false;
            this.dgvGrades.Size = new System.Drawing.Size(436, 287);
            this.dgvGrades.TabIndex = 1;
            this.dgvGrades.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.White;
            this.dgvGrades.ThemeStyle.AlternatingRowsStyle.Font = null;
            this.dgvGrades.ThemeStyle.AlternatingRowsStyle.ForeColor = System.Drawing.Color.Empty;
            this.dgvGrades.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = System.Drawing.Color.Empty;
            this.dgvGrades.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = System.Drawing.Color.Empty;
            this.dgvGrades.ThemeStyle.BackColor = System.Drawing.Color.White;
            this.dgvGrades.ThemeStyle.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.dgvGrades.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            this.dgvGrades.ThemeStyle.HeaderStyle.BorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvGrades.ThemeStyle.HeaderStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvGrades.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.White;
            this.dgvGrades.ThemeStyle.HeaderStyle.HeaightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            this.dgvGrades.ThemeStyle.HeaderStyle.Height = 20;
            this.dgvGrades.ThemeStyle.ReadOnly = false;
            this.dgvGrades.ThemeStyle.RowsStyle.BackColor = System.Drawing.Color.White;
            this.dgvGrades.ThemeStyle.RowsStyle.BorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvGrades.ThemeStyle.RowsStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvGrades.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            this.dgvGrades.ThemeStyle.RowsStyle.Height = 22;
            this.dgvGrades.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.dgvGrades.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            this.dgvGrades.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvGrades_CellClick);
            // 
            // guna2Panel1
            // 
            this.guna2Panel1.BorderRadius = 20;
            this.guna2Panel1.Controls.Add(this.txtExamName);
            this.guna2Panel1.Controls.Add(this.txtGradeID);
            this.guna2Panel1.Controls.Add(this.dtExamDate);
            this.guna2Panel1.Controls.Add(this.bntclear);
            this.guna2Panel1.Controls.Add(this.bntdelete);
            this.guna2Panel1.Controls.Add(this.bntupdate);
            this.guna2Panel1.Controls.Add(this.bntadd);
            this.guna2Panel1.Controls.Add(this.cmbSubject);
            this.guna2Panel1.Controls.Add(this.txtSearch);
            this.guna2Panel1.Controls.Add(this.txtMarks);
            this.guna2Panel1.Controls.Add(this.guna2HtmlLabel1);
            this.guna2Panel1.Controls.Add(this.cmbStudent);
            this.guna2Panel1.Controls.Add(this.dgvGrades);
            this.guna2Panel1.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.guna2Panel1.Location = new System.Drawing.Point(0, 0);
            this.guna2Panel1.Name = "guna2Panel1";
            this.guna2Panel1.Size = new System.Drawing.Size(690, 393);
            this.guna2Panel1.TabIndex = 1;
            // 
            // txtGradeID
            // 
            this.txtGradeID.BackColor = System.Drawing.Color.Transparent;
            this.txtGradeID.Font = new System.Drawing.Font("Monotype Corsiva", 15.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtGradeID.Location = new System.Drawing.Point(12, 38);
            this.txtGradeID.Name = "txtGradeID";
            this.txtGradeID.Size = new System.Drawing.Size(3, 2);
            this.txtGradeID.TabIndex = 15;
            this.txtGradeID.Text = null;
            // 
            // dtExamDate
            // 
            this.dtExamDate.BorderRadius = 15;
            this.dtExamDate.BorderThickness = 1;
            this.dtExamDate.Checked = true;
            this.dtExamDate.FillColor = System.Drawing.Color.White;
            this.dtExamDate.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dtExamDate.Format = System.Windows.Forms.DateTimePickerFormat.Long;
            this.dtExamDate.Location = new System.Drawing.Point(21, 254);
            this.dtExamDate.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.dtExamDate.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.dtExamDate.Name = "dtExamDate";
            this.dtExamDate.Size = new System.Drawing.Size(200, 36);
            this.dtExamDate.TabIndex = 14;
            this.dtExamDate.Value = new System.DateTime(2025, 4, 20, 20, 52, 1, 130);
            // 
            // bntclear
            // 
            this.bntclear.BackColor = System.Drawing.Color.Transparent;
            this.bntclear.BorderRadius = 15;
            this.bntclear.BorderThickness = 1;
            this.bntclear.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.bntclear.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.bntclear.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.bntclear.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.bntclear.FillColor = System.Drawing.Color.Navy;
            this.bntclear.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.bntclear.ForeColor = System.Drawing.Color.White;
            this.bntclear.Location = new System.Drawing.Point(131, 341);
            this.bntclear.Name = "bntclear";
            this.bntclear.Size = new System.Drawing.Size(90, 34);
            this.bntclear.TabIndex = 13;
            this.bntclear.Text = "Clear";
            // 
            // bntdelete
            // 
            this.bntdelete.BackColor = System.Drawing.Color.Transparent;
            this.bntdelete.BorderRadius = 15;
            this.bntdelete.BorderThickness = 1;
            this.bntdelete.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.bntdelete.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.bntdelete.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.bntdelete.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.bntdelete.FillColor = System.Drawing.Color.Navy;
            this.bntdelete.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.bntdelete.ForeColor = System.Drawing.Color.White;
            this.bntdelete.Location = new System.Drawing.Point(21, 341);
            this.bntdelete.Name = "bntdelete";
            this.bntdelete.Size = new System.Drawing.Size(90, 34);
            this.bntdelete.TabIndex = 12;
            this.bntdelete.Text = "Delete";
            this.bntdelete.Click += new System.EventHandler(this.bntdelete_Click);
            // 
            // bntupdate
            // 
            this.bntupdate.BackColor = System.Drawing.Color.Transparent;
            this.bntupdate.BorderRadius = 15;
            this.bntupdate.BorderThickness = 1;
            this.bntupdate.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.bntupdate.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.bntupdate.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.bntupdate.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.bntupdate.FillColor = System.Drawing.Color.Navy;
            this.bntupdate.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.bntupdate.ForeColor = System.Drawing.Color.White;
            this.bntupdate.Location = new System.Drawing.Point(131, 296);
            this.bntupdate.Name = "bntupdate";
            this.bntupdate.Size = new System.Drawing.Size(90, 35);
            this.bntupdate.TabIndex = 11;
            this.bntupdate.Text = "Update";
            this.bntupdate.Click += new System.EventHandler(this.bntupdate_Click);
            // 
            // bntadd
            // 
            this.bntadd.BackColor = System.Drawing.Color.Transparent;
            this.bntadd.BorderRadius = 15;
            this.bntadd.BorderThickness = 1;
            this.bntadd.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.bntadd.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.bntadd.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.bntadd.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.bntadd.FillColor = System.Drawing.Color.Navy;
            this.bntadd.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.bntadd.ForeColor = System.Drawing.Color.White;
            this.bntadd.Location = new System.Drawing.Point(21, 296);
            this.bntadd.Name = "bntadd";
            this.bntadd.Size = new System.Drawing.Size(90, 35);
            this.bntadd.TabIndex = 10;
            this.bntadd.Text = "Add";
            this.bntadd.Click += new System.EventHandler(this.bntadd_Click);
            // 
            // cmbSubject
            // 
            this.cmbSubject.BackColor = System.Drawing.Color.Transparent;
            this.cmbSubject.BorderColor = System.Drawing.Color.Maroon;
            this.cmbSubject.BorderRadius = 15;
            this.cmbSubject.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmbSubject.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSubject.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cmbSubject.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cmbSubject.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbSubject.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
            this.cmbSubject.ItemHeight = 30;
            this.cmbSubject.Items.AddRange(new object[] {
            "1st Term",
            "2nd Term",
            "3rd Term"});
            this.cmbSubject.Location = new System.Drawing.Point(21, 125);
            this.cmbSubject.Name = "cmbSubject";
            this.cmbSubject.Size = new System.Drawing.Size(200, 36);
            this.cmbSubject.TabIndex = 8;
            // 
            // txtSearch
            // 
            this.txtSearch.BackColor = System.Drawing.Color.Transparent;
            this.txtSearch.BorderColor = System.Drawing.Color.Maroon;
            this.txtSearch.BorderRadius = 15;
            this.txtSearch.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtSearch.DefaultText = "";
            this.txtSearch.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtSearch.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtSearch.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtSearch.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtSearch.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtSearch.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtSearch.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtSearch.Location = new System.Drawing.Point(330, 46);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.PlaceholderText = "Search";
            this.txtSearch.SelectedText = "";
            this.txtSearch.Size = new System.Drawing.Size(345, 36);
            this.txtSearch.TabIndex = 7;
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);
            // 
            // txtMarks
            // 
            this.txtMarks.BackColor = System.Drawing.Color.Transparent;
            this.txtMarks.BorderColor = System.Drawing.Color.Maroon;
            this.txtMarks.BorderRadius = 15;
            this.txtMarks.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtMarks.DefaultText = "";
            this.txtMarks.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtMarks.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtMarks.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtMarks.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtMarks.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtMarks.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtMarks.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtMarks.Location = new System.Drawing.Point(21, 168);
            this.txtMarks.Name = "txtMarks";
            this.txtMarks.PlaceholderForeColor = System.Drawing.Color.Maroon;
            this.txtMarks.PlaceholderText = "Marks";
            this.txtMarks.SelectedText = "";
            this.txtMarks.Size = new System.Drawing.Size(200, 36);
            this.txtMarks.TabIndex = 6;
            // 
            // guna2HtmlLabel1
            // 
            this.guna2HtmlLabel1.BackColor = System.Drawing.Color.Transparent;
            this.guna2HtmlLabel1.Font = new System.Drawing.Font("Monotype Corsiva", 20.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.guna2HtmlLabel1.Location = new System.Drawing.Point(201, 5);
            this.guna2HtmlLabel1.Name = "guna2HtmlLabel1";
            this.guna2HtmlLabel1.Size = new System.Drawing.Size(265, 35);
            this.guna2HtmlLabel1.TabIndex = 4;
            this.guna2HtmlLabel1.Text = "Grade Entry Managment";
            // 
            // cmbStudent
            // 
            this.cmbStudent.BackColor = System.Drawing.Color.Transparent;
            this.cmbStudent.BorderColor = System.Drawing.Color.Maroon;
            this.cmbStudent.BorderRadius = 15;
            this.cmbStudent.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmbStudent.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStudent.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cmbStudent.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cmbStudent.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbStudent.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
            this.cmbStudent.ItemHeight = 30;
            this.cmbStudent.Location = new System.Drawing.Point(21, 79);
            this.cmbStudent.Name = "cmbStudent";
            this.cmbStudent.Size = new System.Drawing.Size(200, 36);
            this.cmbStudent.TabIndex = 3;
            // 
            // txtExamName
            // 
            this.txtExamName.BackColor = System.Drawing.Color.Transparent;
            this.txtExamName.BorderColor = System.Drawing.Color.Maroon;
            this.txtExamName.BorderRadius = 15;
            this.txtExamName.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.txtExamName.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.txtExamName.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtExamName.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtExamName.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtExamName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
            this.txtExamName.ItemHeight = 30;
            this.txtExamName.Items.AddRange(new object[] {
            "Term 1",
            "Term 2",
            "Term 3"});
            this.txtExamName.Location = new System.Drawing.Point(21, 212);
            this.txtExamName.Name = "txtExamName";
            this.txtExamName.Size = new System.Drawing.Size(200, 36);
            this.txtExamName.TabIndex = 16;
            // 
            // GradeEntryForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(690, 393);
            this.Controls.Add(this.guna2Panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "GradeEntryForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "GradeEntryForm";
            ((System.ComponentModel.ISupportInitialize)(this.dgvGrades)).EndInit();
            this.guna2Panel1.ResumeLayout(false);
            this.guna2Panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private Guna.UI2.WinForms.Guna2DataGridView dgvGrades;
        private Guna.UI2.WinForms.Guna2Panel guna2Panel1;
        private Guna.UI2.WinForms.Guna2Button bntclear;
        private Guna.UI2.WinForms.Guna2Button bntdelete;
        private Guna.UI2.WinForms.Guna2Button bntupdate;
        private Guna.UI2.WinForms.Guna2Button bntadd;
        private Guna.UI2.WinForms.Guna2ComboBox cmbSubject;
        private Guna.UI2.WinForms.Guna2TextBox txtSearch;
        private Guna.UI2.WinForms.Guna2TextBox txtMarks;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel1;
        private Guna.UI2.WinForms.Guna2ComboBox cmbStudent;
        private Guna.UI2.WinForms.Guna2HtmlLabel txtGradeID;
        private Guna.UI2.WinForms.Guna2DateTimePicker dtExamDate;
        private Guna.UI2.WinForms.Guna2ComboBox txtExamName;
    }
}