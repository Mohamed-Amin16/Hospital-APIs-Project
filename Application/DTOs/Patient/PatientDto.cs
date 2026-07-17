namespace Application.DTOs.Patient
{
    public class PatientDto
    {
        public int Id { get; set; }
        public string UserId { get; set; }
        public string? BloodType { get; set; }
        public string? ChronicDiseases { get; set; }
        public string? EmergencyContact { get; set; }
        public string? Notes { get; set; }

        public string FullName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string? NationalId { get; set; }
        public DateTime? BirthDate { get; set; }
        public string? Picture { get; set; }
    }
}