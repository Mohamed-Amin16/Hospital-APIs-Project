namespace Application.DTOs.Radiology
{
    public class CreateRadiologyRequestDto
    {
        public int RadiologyTestId { get; set; }
        public string NotesFromDoctor { get; set; } = string.Empty;
    }

}