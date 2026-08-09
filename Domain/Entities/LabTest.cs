namespace Domain.Entities
{
    public class LabTest
    {
        public int Id { get; set; }
        public string Code { get; set; } = string.Empty;      
        public string Name { get; set; } = string.Empty;      
        public string SampleType { get; set; } = string.Empty; 
        public decimal Price { get; set; }
        public string Description { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;

        // Navigation Properties
        public ICollection<LabRequest> LabRequests { get; set; } = new List<LabRequest>();
    }
}