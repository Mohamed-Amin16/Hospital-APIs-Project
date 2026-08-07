namespace Application.DTOs.Radiology
{
    public class CreateRadiologyTestDto
    {
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string ScanType { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string Description { get; set; } = string.Empty;
    }

    public class RadiologyTestDto : CreateRadiologyTestDto
    {
        public int Id { get; set; }
        public bool IsActive { get; set; }
    }
    public class UpdateRadiologyTestDto : CreateRadiologyTestDto
    {
    }
}