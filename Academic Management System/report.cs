using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace Academic_Management_System
{
    public partial class report : Form
    {
        MySqlConnection con = new MySqlConnection("server=localhost;user=root;password=;database=academicdb;");
        public report()
        {
            InitializeComponent();
            LoadStudents();
        }

        private void LoadStudents()
        {
            con.Open();
            MySqlCommand cmd = new MySqlCommand("SELECT student_id, fullname FROM students", con);
            MySqlDataAdapter da = new MySqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            cmbStudents.DataSource = dt;
            cmbStudents.DisplayMember = "fullname";
            cmbStudents.ValueMember = "student_id";
            con.Close();
        }


        private void btnGenerate_Click(object sender, EventArgs e)
        {
            con.Open();
            string query = @"SELECT sub.subject_name, g.exam_name, g.marks, g.exam_date
                             FROM grades g
                             JOIN subjects sub ON g.subject_id = sub.subject_id
                             WHERE g.student_id = @sid";
            MySqlCommand cmd = new MySqlCommand(query, con);
            cmd.Parameters.AddWithValue("@sid", cmbStudents.SelectedValue);
            MySqlDataAdapter da = new MySqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dgvReport.DataSource = dt;
            con.Close();
        }

        private void btnExportExcel_Click(object sender, EventArgs e)
        {
            PrintDocument doc = new PrintDocument();
            doc.PrintPage += new PrintPageEventHandler(PrintPage);
            PrintPreviewDialog previewDialog = new PrintPreviewDialog { Document = doc };
            previewDialog.ShowDialog();
        }

        private void PrintPage(object sender, PrintPageEventArgs e)
        {

            // Draw heading
            e.Graphics.DrawString("Student Performance Report", new Font("Arial", 16, FontStyle.Bold), Brushes.Black, new PointF(250, 20));

            // Draw student name
            e.Graphics.DrawString("Student: " + cmbStudents.Text,
                new Font("Arial", 12, FontStyle.Bold), Brushes.Black, new PointF(10, 60));

            

            // Draw DataGridView
            Bitmap bmp = new Bitmap(this.dgvReport.Width, this.dgvReport.Height);
            dgvReport.DrawToBitmap(bmp, new Rectangle(0, 0, this.dgvReport.Width, this.dgvReport.Height));
            e.Graphics.DrawImage(bmp, 10, 100);
        }


        private void btnExportPDF_Click(object sender, EventArgs e)
        {
           
        }
    }
}
