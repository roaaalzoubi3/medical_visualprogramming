using System;
using System.Windows.Forms;

namespace MedicalClinic
{
    public partial class DashboardForm : Form
    {
        private string currentUser;

        public DashboardForm(string username)
        {
            InitializeComponent();
            currentUser = username;
            lblWelcome.Text = $"Welcome, {username.ToUpper()}!";
            DrawLogo();
        }

        private void DrawLogo()
        {
            System.Drawing.Bitmap bmp = new System.Drawing.Bitmap(picLogo.Width, picLogo.Height);
            System.Drawing.Graphics g = System.Drawing.Graphics.FromImage(bmp);
            g.Clear(System.Drawing.Color.White);
            System.Drawing.Font font = new System.Drawing.Font("Arial", 16, System.Drawing.FontStyle.Bold);
            System.Drawing.Brush brush = new System.Drawing.SolidBrush(System.Drawing.Color.DarkBlue);
            g.DrawString("MEDICAL\nCLINIC", font, brush, 30, 25);
            picLogo.Image = bmp;
        }

        private void btnPatientRegistration_Click(object sender, EventArgs e)
        {
            PatientRegistrationForm patientForm = new PatientRegistrationForm();
            patientForm.ShowDialog();
        }

        private void btnAppointmentManagement_Click(object sender, EventArgs e)
        {
            AppointmentManagementForm appointmentForm = new AppointmentManagementForm();
            appointmentForm.ShowDialog();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure you want to logout?", 
                "Logout Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            
            if (result == DialogResult.Yes)
            {
                this.Hide();
                LoginForm loginForm = new LoginForm();
                loginForm.Show();
            }
        }

        private void DashboardForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }
    }
}

