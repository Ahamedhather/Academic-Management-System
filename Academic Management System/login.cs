using MySql.Data.MySqlClient;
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

namespace Academic_Management_System
{
    public partial class login : Form
    {
        MySqlConnection con = new MySqlConnection("server=localhost;userid=root;password=;database=academicdb");

        public login()
        {
            InitializeComponent();

            
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            con.Open();
            MySqlCommand cmd = new MySqlCommand("SELECT * FROM Users WHERE Username=@username AND Password=@password AND Role=@role", con);
            cmd.Parameters.AddWithValue("@username", txtUsername.Text);
            cmd.Parameters.AddWithValue("@password", txtPassword.Text);
            cmd.Parameters.AddWithValue("@role", cmbRole.SelectedItem.ToString());

            MySqlDataReader dr = cmd.ExecuteReader();
            if (dr.HasRows)
            {
                dr.Read();
                string role = dr["Role"].ToString();
                MessageBox.Show("Login Successful!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Hide();

                if (role == "Admin")
                    new AdminDashboard().Show();
                else if (role == "Teacher")
                    new TeacherDashboard().Show();
                else if (role == "Student")
                    new StudentDashboard().Show();
            }
            else
            {
                MessageBox.Show("Invalid Login!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            con.Close();
            
            
            
        }

        private void btnClear_Click(object sender, EventArgs e)
        {

            txtUsername.Clear();
            txtPassword.Clear();
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
