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
    public partial class Sstudent_Managment : Form
    {
        MySqlConnection con = new MySqlConnection("server=localhost;user=root;password=;database=academicdb;");
        public Sstudent_Managment()
        {
            InitializeComponent();
            LoadStudents();
        }

        private void LoadStudents()
        {
            try
            {
                con.Open();
                string query = "SELECT * FROM students";
                MySqlDataAdapter da = new MySqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvStudents.DataSource = dt;
                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void bntadd_Click(object sender, EventArgs e)
        {
            try
            {
                con.Open();
                string query = "INSERT INTO students (fullname, contact, course) VALUES (@name, @contact, @course)";
                MySqlCommand cmd = new MySqlCommand(query, con);
                cmd.Parameters.AddWithValue("@name", txtName.Text);
                cmd.Parameters.AddWithValue("@contact", txtContact.Text);
                cmd.Parameters.AddWithValue("@course", txtCourse.Text);
                cmd.ExecuteNonQuery();
                con.Close();
                MessageBox.Show("Student added successfully.");
                LoadStudents();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void bntupdate_Click(object sender, EventArgs e)
        {
            if (txtID.Text == "") return;
            try
            {
                con.Open();
                string query = "UPDATE students SET fullname=@name, contact=@contact, course=@course WHERE student_id=@id";
                MySqlCommand cmd = new MySqlCommand(query, con);
                cmd.Parameters.AddWithValue("@name", txtName.Text);
                cmd.Parameters.AddWithValue("@contact", txtContact.Text);
                cmd.Parameters.AddWithValue("@course", txtCourse.Text);
                cmd.Parameters.AddWithValue("@id", txtID.Text);
                cmd.ExecuteNonQuery();
                con.Close();
                MessageBox.Show("Student updated.");
                LoadStudents();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void bntdelete_Click(object sender, EventArgs e)
        {
            if (txtID.Text == "") return;
            try
            {
                con.Open();
                string query = "DELETE FROM students WHERE student_id=@id";
                MySqlCommand cmd = new MySqlCommand(query, con);
                cmd.Parameters.AddWithValue("@id", txtID.Text);
                cmd.ExecuteNonQuery();
                con.Close();
                MessageBox.Show("Student deleted.");
                LoadStudents();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void ClearFields()
        {
           
            txtName.Clear();
            txtContact.Clear();
            txtCourse.Clear();
        }

        private void dgvStudents_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                txtID.Text = dgvStudents.Rows[e.RowIndex].Cells["student_id"].Value.ToString();
                txtName.Text = dgvStudents.Rows[e.RowIndex].Cells["fullname"].Value.ToString();
                txtContact.Text = dgvStudents.Rows[e.RowIndex].Cells["contact"].Value.ToString();
                txtCourse.Text = dgvStudents.Rows[e.RowIndex].Cells["course"].Value.ToString();
            }
        }

        private void bntclear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            try
            {
                con.Open();
                string query = "SELECT * FROM students WHERE fullname LIKE @search";
                MySqlCommand cmd = new MySqlCommand(query, con);
                cmd.Parameters.AddWithValue("@search", "%" + txtSearch.Text + "%");
                MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvStudents.DataSource = dt;
                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
