using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace MedicalClinic
{
    public partial class PatientRegistrationForm : Form
    {
        public static List<Patient> Patients = new List<Patient>();

        public PatientRegistrationForm()
        {
            InitializeComponent();
            LoadBloodTypes();
        }

        private void LoadBloodTypes()
        {
            cmbBloodType.Items.AddRange(new string[] { "A+", "A-", "B+", "B-", "AB+", "AB-", "O+", "O-" });
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            // Validate input
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Please enter patient name.", "Validation Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtName.Focus();
                return;
            }

            if (!int.TryParse(txtAge.Text, out int age) || age <= 0 || age > 150)
            {
                MessageBox.Show("Please enter a valid age (1-150).", "Validation Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtAge.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtPhone.Text))
            {
                MessageBox.Show("Please enter patient phone number.", "Validation Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPhone.Focus();
                return;
            }

            if (!(radMale.Checked || radFemale.Checked))
            {
                MessageBox.Show("Please select patient gender.", "Validation Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cmbBloodType.SelectedIndex == -1)
            {
                MessageBox.Show("Please select blood type.", "Validation Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbBloodType.Focus();
                return;
            }

            // Create patient object
            string gender = radMale.Checked ? "Male" : "Female";
            Patient patient = new Patient(
                txtName.Text.Trim(),
                age,
                txtPhone.Text.Trim(),
                gender,
                cmbBloodType.SelectedItem.ToString(),
                txtMedicalNotes.Text.Trim()
            );

            // Add to list
            Patients.Add(patient);

            // Display patient information
            MessageBox.Show(patient.GetDisplayInfo(), "Patient Registered Successfully", 
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            // Clear form
            ClearForm();
        }

        private void ClearForm()
        {
            txtName.Clear();
            txtAge.Clear();
            txtPhone.Clear();
            txtMedicalNotes.Clear();
            radMale.Checked = false;
            radFemale.Checked = false;
            cmbBloodType.SelectedIndex = -1;
            txtName.Focus();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

