namespace studentPortal.Models
{
    public class Teacher
    {
        public Guid Id { get; set; } = Guid.NewGuid();



        public string TeacherId { get; set; } = string.Empty; // Carte generated from date and time
        public DateTime CarteDate { get; set; } = DateTime.Now; // Auto-generated carte date
        public string FullName { get; set; } = string.Empty;
        public DateTime DateOfBirth { get; set; }
        public string Gender { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Qualifications { get; set; } = string.Empty;
        public string SubjectsSpecialization { get; set; } = string.Empty;
        public int YearsOfExperience { get; set; }
        public int Salary { get; set; } = 0;
        public DateTime EmploymentStartDate { get; set; }

    }
}
