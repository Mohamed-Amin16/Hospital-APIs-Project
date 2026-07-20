namespace Application.DTOs.Doctor
{
    public class DoctorCardDto
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;
        public string? Picture { get; set; }
        public string? SpecializationDetail { get; set; } 
        public decimal ConsultationFee { get; set; } 
    }
}