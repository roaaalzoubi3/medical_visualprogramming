using System;
using System.Windows.Forms;

namespace MedicalClinic
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            // Simple authentication - Receptionist and Doctor credentials
            if ((username == "receptionist" && password == "receptionist123") ||
                (username == "doctor" && password == "doctor123"))
            {
                this.Hide();
                DashboardForm dashboard = new DashboardForm(username);
                dashboard.Show();
            }
            else
            {
                MessageBox.Show("Invalid username or password. Please try again.", 
                    "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtPassword.Clear();
                txtUsername.Focus();
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}

