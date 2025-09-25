namespace studentPortal.Models
{
    public class Student
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string StudentId { get; set; } = string.Empty; // Carte generated from date and time
        public DateTime CarteDate { get; set; } = DateTime.Now; // Auto-generated carte date
        public string FullName { get; set; } = string.Empty;
        public DateTime DateOfBirth { get; set; }
        public string Gender { get; set; } = string.Empty;
        public string Nationality { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string ParentGuardianName { get; set; } = string.Empty;
        public string ParentGuardianContactNumber { get; set; } = string.Empty;
        public string GradeClassApplyingFor { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;
    }
}
