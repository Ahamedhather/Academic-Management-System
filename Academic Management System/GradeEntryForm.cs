using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Academic_Management_System
{
    public partial class GradeEntryForm : Form
    {
        MySqlConnection con = new MySqlConnection("server=localhost;user=root;password=;database=academicdb;");
        public GradeEntryForm()
        {
            InitializeComponent();
            LoadStudents();
            LoadSubjects();
            LoadGrades();
        }


        private void LoadStudents()
        {
            con.Open();
            MySqlCommand cmd = new MySqlCommand("SELECT student_id, fullname FROM students", con);
            MySqlDataAdapter da = new MySqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            cmbStudent.DataSource = dt;
            cmbStudent.DisplayMember = "fullname";
            cmbStudent.ValueMember = "student_id";
            con.Close();
        }

        private void LoadSubjects()
        {
            con.Open();
            MySqlCommand cmd = new MySqlCommand("SELECT subject_id, subject_name FROM subjects", con);
            MySqlDataAdapter da = new MySqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            cmbSubject.DataSource = dt;
            cmbSubject.DisplayMember = "subject_name";
            cmbSubject.ValueMember = "subject_id";
            con.Close();
        }

        private void LoadGrades()
        {
            con.Open();
            string query = @"SELECT g.grade_id, s.fullname, sub.subject_name, g.exam_name, g.marks, g.exam_date 
                             FROM grades g
                             JOIN students s ON g.student_id = s.student_id
                             JOIN subjects sub ON g.subject_id = sub.subject_id";
            MySqlDataAdapter da = new MySqlDataAdapter(query, con);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dgvGrades.DataSource = dt;
            con.Close();
        }



        private void bntadd_Click(object sender, EventArgs e)
        {
            con.Open();
            string query = "INSERT INTO grades (student_id, subject_id, marks, exam_name, exam_date) VALUES (@sid, @subid, @marks, @exam, @date)";
            MySqlCommand cmd = new MySqlCommand(query, con);
            cmd.Parameters.AddWithValue("@sid", cmbStudent.SelectedValue);
            cmd.Parameters.AddWithValue("@subid", cmbSubject.SelectedValue);
            cmd.Parameters.AddWithValue("@marks", int.Parse(txtMarks.Text));
            cmd.Parameters.AddWithValue("@exam", txtExamName.Text);
            cmd.Parameters.AddWithValue("@date", dtExamDate.Value.Date);
            cmd.ExecuteNonQuery();
            con.Close();
            MessageBox.Show("Grade added.");
            LoadGrades();
            ClearFields();
        }

        private void bntupdate_Click(object sender, EventArgs e)
        {
            if (txtGradeID.Text == "") return;
            con.Open();
            string query = "UPDATE grades SET student_id=@sid, subject_id=@subid, marks=@marks, exam_name=@exam, exam_date=@date WHERE grade_id=@id";
            MySqlCommand cmd = new MySqlCommand(query, con);
            cmd.Parameters.AddWithValue("@sid", cmbStudent.SelectedValue);
            cmd.Parameters.AddWithValue("@subid", cmbSubject.SelectedValue);
            cmd.Parameters.AddWithValue("@marks", int.Parse(txtMarks.Text));
            cmd.Parameters.AddWithValue("@exam", txtExamName.Text);
            cmd.Parameters.AddWithValue("@date", dtExamDate.Value.Date);
            cmd.Parameters.AddWithValue("@id", txtGradeID.Text);
            cmd.ExecuteNonQuery();
            con.Close();
            MessageBox.Show("Grade updated.");
            LoadGrades();
            ClearFields();
        }

        private void bntdelete_Click(object sender, EventArgs e)
        {
            if (txtGradeID.Text == "") return;
            con.Open();
            string query = "DELETE FROM grades WHERE grade_id=@id";
            MySqlCommand cmd = new MySqlCommand(query, con);
            cmd.Parameters.AddWithValue("@id", txtGradeID.Text);
            cmd.ExecuteNonQuery();
            con.Close();
            MessageBox.Show("Grade deleted.");
            LoadGrades();
            ClearFields();
        }
        private void ClearFields()
        {
          
            
            txtMarks.Clear();
        }

        private void dgvGrades_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                txtGradeID.Text = dgvGrades.Rows[e.RowIndex].Cells["grade_id"].Value.ToString();
                cmbStudent.Text = dgvGrades.Rows[e.RowIndex].Cells["fullname"].Value.ToString();
                cmbSubject.Text = dgvGrades.Rows[e.RowIndex].Cells["subject_name"].Value.ToString();
                txtExamName.Text = dgvGrades.Rows[e.RowIndex].Cells["exam_name"].Value.ToString();
                txtMarks.Text = dgvGrades.Rows[e.RowIndex].Cells["marks"].Value.ToString();
                dtExamDate.Value = Convert.ToDateTime(dgvGrades.Rows[e.RowIndex].Cells["exam_date"].Value);
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            try
            {
                con.Open();
                string query = @"SELECT g.grade_id, s.fullname, sub.subject_name, g.exam_name, g.marks, g.exam_date 
                         FROM grades g
                         JOIN students s ON g.student_id = s.student_id
                         JOIN subjects sub ON g.subject_id = sub.subject_id
                         WHERE s.fullname LIKE @search";
                MySqlCommand cmd = new MySqlCommand(query, con);
                cmd.Parameters.AddWithValue("@search", "%" + txtSearch.Text + "%");
                MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvGrades.DataSource = dt;
                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Search error: " + ex.Message);
                con.Close();
            }
        }
    }
}
