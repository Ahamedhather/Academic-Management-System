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
    public partial class subject : Form
    {
        MySqlConnection con = new MySqlConnection("server=localhost;user=root;password=;database=academicdb;");
        public subject()
        {
            InitializeComponent();
            LoadSubjects();
            LoadCourses();
        }

        private void LoadCourses()
        {
            try
            {
                con.Open();
                MySqlCommand cmd = new MySqlCommand("SELECT DISTINCT course FROM subjects", con);
                MySqlDataReader dr = cmd.ExecuteReader();
                cmbCourse.Items.Clear();

                while (dr.Read())
                {
                    cmbCourse.Items.Add(dr["course"].ToString());
                }
                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                con.Close();
            }
        }


        private void LoadSubjects()
        {
            try
            {
                con.Open();
                string query = "SELECT * FROM subjects";
                MySqlDataAdapter da = new MySqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvSubjects.DataSource = dt;
                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }


        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                con.Open();
                string query = "INSERT INTO subjects (subject_name, course) VALUES (@sub, @course)";
                MySqlCommand cmd = new MySqlCommand(query, con);
                cmd.Parameters.AddWithValue("@sub", txtSubject.Text);
                cmd.Parameters.AddWithValue("@course", cmbCourse.Text);
                cmd.ExecuteNonQuery();
                con.Close();
                MessageBox.Show("Subject added!");
                LoadSubjects();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                con.Close();
            }
        }
        private void ClearFields()
        {
            
            txtSubject.Clear();
            
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (txtID.Text == "") return;
            try
            {
                con.Open();
                string query = "UPDATE subjects SET subject_name=@sub, course=@course WHERE subject_id=@id";
                MySqlCommand cmd = new MySqlCommand(query, con);
                cmd.Parameters.AddWithValue("@sub", txtSubject.Text);
                cmd.Parameters.AddWithValue("@course", cmbCourse.Text);
                cmd.Parameters.AddWithValue("@id", txtID.Text);
                cmd.ExecuteNonQuery();
                con.Close();
                MessageBox.Show("Subject updated!");
                LoadSubjects();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                con.Close();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (txtID.Text == "") return;
            try
            {
                con.Open();
                string query = "DELETE FROM subjects WHERE subject_id=@id";
                MySqlCommand cmd = new MySqlCommand(query, con);
                cmd.Parameters.AddWithValue("@id", txtID.Text);
                cmd.ExecuteNonQuery();
                con.Close();
                MessageBox.Show("Subject deleted!");
                LoadSubjects();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                con.Close();
            }
        }

        private void dgvSubjects_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                txtID.Text = dgvSubjects.Rows[e.RowIndex].Cells["subject_id"].Value.ToString();
                txtSubject.Text = dgvSubjects.Rows[e.RowIndex].Cells["subject_name"].Value.ToString();
                cmbCourse.Text = dgvSubjects.Rows[e.RowIndex].Cells["course"].Value.ToString();
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            if (txtSearch.Text.Trim() == "")
            {
                LoadSubjects();
                return;
            }

            try
            {
                con.Open();
                string query = "SELECT * FROM subjects WHERE subject_name LIKE @search OR course LIKE @search";
                MySqlCommand cmd = new MySqlCommand(query, con);
                cmd.Parameters.AddWithValue("@search", "%" + txtSearch.Text.Trim() + "%");
                MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvSubjects.DataSource = dt;
                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                con.Close();
            }
        }

        private void btnclear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }
    }
}
