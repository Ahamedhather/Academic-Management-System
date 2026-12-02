using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Windows.Forms;

namespace Academic_Management_System
{
    public partial class user_managment : Form
    {
        MySqlConnection con = new MySqlConnection("server=localhost;user=root;password=;database=academicdb;");

        public user_managment()
        {
            InitializeComponent();
            LoadUsers();
        }

        private void LoadUsers()
        {
            using (MySqlDataAdapter da = new MySqlDataAdapter("SELECT user_id, username, password, fullname, role FROM users", con))
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvUsers.DataSource = dt;

                // Hide the user_id column in UI
                if (dgvUsers.Columns["user_id"] != null)
                    dgvUsers.Columns["user_id"].Visible = false;
            }
        }

        private void bntadd_Click(object sender, EventArgs e)
        {
            try
            {
                if (con.State != ConnectionState.Open)
                    con.Open();

                string query = "INSERT INTO users (username, password, fullname, role) VALUES (@u, @p, @f, @r)";
                MySqlCommand cmd = new MySqlCommand(query, con);
                cmd.Parameters.AddWithValue("@u", txtUsername.Text);
                cmd.Parameters.AddWithValue("@p", txtPassword.Text);
                cmd.Parameters.AddWithValue("@f", txtFullName.Text);
                cmd.Parameters.AddWithValue("@r", cmbRole.Text);
                cmd.ExecuteNonQuery();
                MessageBox.Show("User added!");
                LoadUsers();
                ClearFields();
            }
            finally
            {
                con.Close();
            }
        }

        private void bntupdate_Click(object sender, EventArgs e)
        {
            if (dgvUsers.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a user to update.");
                return;
            }

            int id = Convert.ToInt32(dgvUsers.SelectedRows[0].Cells["user_id"].Value);

            try
            {
                if (con.State != ConnectionState.Open)
                    con.Open();

                string query = "UPDATE users SET username=@u, password=@p, fullname=@f, role=@r WHERE user_id=@id";
                MySqlCommand cmd = new MySqlCommand(query, con);
                cmd.Parameters.AddWithValue("@u", txtUsername.Text);
                cmd.Parameters.AddWithValue("@p", txtPassword.Text);
                cmd.Parameters.AddWithValue("@f", txtFullName.Text);
                cmd.Parameters.AddWithValue("@r", cmbRole.Text);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
                MessageBox.Show("User updated!");
                LoadUsers();
                ClearFields();
            }
            finally
            {
                con.Close();
            }
        }

        private void bntdelete_Click(object sender, EventArgs e)
        {
            if (dgvUsers.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a user to delete.");
                return;
            }

            int id = Convert.ToInt32(dgvUsers.SelectedRows[0].Cells["user_id"].Value);

            try
            {
                if (con.State != ConnectionState.Open)
                    con.Open();

                string query = "DELETE FROM users WHERE user_id=@id";
                MySqlCommand cmd = new MySqlCommand(query, con);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
                MessageBox.Show("User deleted!");
                LoadUsers();
                ClearFields();
            }
            finally
            {
                con.Close();
            }
        }

        private void dgvUsers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                txtUsername.Text = dgvUsers.Rows[e.RowIndex].Cells["username"].Value.ToString();
                txtPassword.Text = dgvUsers.Rows[e.RowIndex].Cells["password"].Value.ToString();
                txtFullName.Text = dgvUsers.Rows[e.RowIndex].Cells["fullname"].Value.ToString();
                cmbRole.Text = dgvUsers.Rows[e.RowIndex].Cells["role"].Value.ToString();
            }
        }

        private void ClearFields()
        {
            txtUsername.Clear();
            txtPassword.Clear();
            txtFullName.Clear();
            cmbRole.SelectedIndex = -1;
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (con.State != ConnectionState.Open)
                    con.Open();

                string query = "SELECT user_id, username, password, fullname, role FROM users WHERE username LIKE @search OR role LIKE @search";
                MySqlCommand cmd = new MySqlCommand(query, con);
                cmd.Parameters.AddWithValue("@search", "%" + txtSearch.Text + "%");
                MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvUsers.DataSource = dt;

                // Hide user_id again after search
                if (dgvUsers.Columns["user_id"] != null)
                    dgvUsers.Columns["user_id"].Visible = false;
            }
            finally
            {
                con.Close();
            }
        }

        private void bntclear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }
    }
}
