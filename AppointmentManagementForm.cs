using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace MedicalClinic
{
    public partial class AppointmentManagementForm : Form
    {
        public static List<Appointment> Appointments = new List<Appointment>();

        public AppointmentManagementForm()
        {
            InitializeComponent();
            LoadPatients();
            LoadAppointmentTimes();
        }

        private void LoadPatients()
        {
            lstPatients.Items.Clear();
            foreach (Patient patient in PatientRegistrationForm.Patients)
            {
                lstPatients.Items.Add(patient);
            }

            if (lstPatients.Items.Count == 0)
            {
                MessageBox.Show("No patients registered. Please register a patient first.", 
                    "No Patients", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void LoadAppointmentTimes()
        {
            cmbAppointmentTime.Items.Clear();
            string[] times = {
                "08:00 AM", "08:30 AM", "09:00 AM", "09:30 AM",
                "10:00 AM", "10:30 AM", "11:00 AM", "11:30 AM",
                "12:00 PM", "12:30 PM", "01:00 PM", "01:30 PM",
                "02:00 PM", "02:30 PM", "03:00 PM", "03:30 PM",
                "04:00 PM", "04:30 PM", "05:00 PM"
            };
            cmbAppointmentTime.Items.AddRange(times);
        }

        private void btnBookAppointment_Click(object sender, EventArgs e)
        {
            // Validate selection
            if (lstPatients.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a patient.", "Validation Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cmbAppointmentTime.SelectedIndex == -1)
            {
                MessageBox.Show("Please select an appointment time.", "Validation Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Create appointment
            Patient selectedPatient = (Patient)lstPatients.SelectedItem;
            string selectedTime = cmbAppointmentTime.SelectedItem.ToString();
            Appointment appointment = new Appointment(selectedPatient, selectedTime);
            Appointments.Add(appointment);

            // Display confirmation
            txtConfirmation.Text = appointment.GetConfirmationMessage();
            MessageBox.Show("Appointment booked successfully!", "Success", 
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnPrintShow_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtConfirmation.Text))
            {
                MessageBox.Show("No appointment details to display. Please book an appointment first.", 
                    "No Details", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Show appointment details in a message box
            MessageBox.Show(txtConfirmation.Text, "Appointment Details", 
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadPatients();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

