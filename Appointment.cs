using System;

namespace MedicalClinic
{
    public class Appointment
    {
        public Patient Patient { get; set; }
        public string AppointmentTime { get; set; }
        public DateTime AppointmentDate { get; set; }
        public int AppointmentId { get; set; }

        private static int nextId = 1;

        public Appointment()
        {
            AppointmentId = nextId++;
            AppointmentDate = DateTime.Now;
        }

        public Appointment(Patient patient, string appointmentTime)
        {
            AppointmentId = nextId++;
            Patient = patient;
            AppointmentTime = appointmentTime;
            AppointmentDate = DateTime.Now;
        }

        public string GetConfirmationMessage()
        {
            return $"APPOINTMENT CONFIRMATION\n\n" +
                   $"Appointment ID: {AppointmentId}\n" +
                   $"Date: {AppointmentDate:dddd, MMMM dd, yyyy}\n" +
                   $"Time: {AppointmentTime}\n\n" +
                   $"Patient Details:\n" +
                   $"Name: {Patient.Name}\n" +
                   $"Age: {Patient.Age}\n" +
                   $"Phone: {Patient.Phone}\n" +
                   $"Gender: {Patient.Gender}\n" +
                   $"Blood Type: {Patient.BloodType}\n\n" +
                   $"Thank you for choosing our clinic!";
        }
    }
}

