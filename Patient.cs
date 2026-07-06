using System;

namespace MedicalClinic
{
    public class Patient
    {
        public string Name { get; set; }
        public int Age { get; set; }
        public string Phone { get; set; }
        public string Gender { get; set; }
        public string BloodType { get; set; }
        public string MedicalNotes { get; set; }
        public int PatientId { get; set; }

        private static int nextId = 1;

        public Patient()
        {
            PatientId = nextId++;
        }

        public Patient(string name, int age, string phone, string gender, string bloodType, string medicalNotes)
        {
            PatientId = nextId++;
            Name = name;
            Age = age;
            Phone = phone;
            Gender = gender;
            BloodType = bloodType;
            MedicalNotes = medicalNotes;
        }

        public override string ToString()
        {
            return $"{Name} (ID: {PatientId})";
        }

        public string GetDisplayInfo()
        {
            return $"Patient Information:\n\n" +
                   $"Name: {Name}\n" +
                   $"Age: {Age}\n" +
                   $"Phone: {Phone}\n" +
                   $"Gender: {Gender}\n" +
                   $"Blood Type: {BloodType}\n" +
                   $"Medical Notes: {MedicalNotes}\n" +
                   $"Patient ID: {PatientId}";
        }
    }
}

