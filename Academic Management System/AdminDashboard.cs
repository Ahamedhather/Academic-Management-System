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
    public partial class AdminDashboard : Form
    {
        public AdminDashboard()
        {
            InitializeComponent();
        }

        public void loadform(object Form)
        {
            if (this.childpanal.Controls.Count > 0)
                this.childpanal.Controls.RemoveAt(0);
            Form f = Form as Form;
            f.TopLevel = false;
            f.Dock = DockStyle.Fill;
            this.childpanal.Controls.Add(f);
            this.childpanal.Tag = f;
            f.Show();
        }

        

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            loadform(new Sstudent_Managment());
        }

        private void guna2Button2_Click(object sender, EventArgs e)
        {
            loadform(new GradeEntryForm());
        }

        private void guna2Button4_Click(object sender, EventArgs e)
        {
            loadform(new report());
        }

        private void guna2Button5_Click(object sender, EventArgs e)
        {
            loadform(new user_managment());
        }

        private void guna2Button7_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Do you want to log out?", "Confirm Logout", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                this.Hide(); // Hide current form
                login login = new login(); // Create a new login form
                login.Show(); // Show login form
            }
        }

        private void guna2Button6_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void guna2Button3_Click(object sender, EventArgs e)
        {
             loadform(new subject());
        }
    }
}
