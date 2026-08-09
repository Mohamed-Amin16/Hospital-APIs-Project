using Microsoft.AspNetCore.Http;

namespace Application.DTOs.Visit
{
    public class CreateVisitDto
    {
        public int AppointmentId { get; set; }

        public IFormFile? PrescriptionImageFile { get; set; }
        public string Diagnosis { get; set; } = string.Empty;
    }

    public class UpdateVisitDto
    {
        public IFormFile? PrescriptionImageFile { get; set; }

        public string Diagnosis { get; set; } = string.Empty;
    }

    // 3. طلب أشعة
    public class CreateRadiologyRequestDto
    {
        public int RadiologyTestId { get; set; }
        public string NotesFromDoctor { get; set; } = string.Empty;
    }

    // 4. طلب تحليل
    public class CreateLabRequestDto
    {
        public int LabTestId { get; set; }
        public string NotesFromDoctor { get; set; } = string.Empty;
    }

    // 5. إنشاء روشتة جديدة داخل الزيارة
    public class CreateVisitPrescriptionDto
    {
        public string Notes { get; set; } = string.Empty;
        public List<CreatePrescriptionItemDto> Items { get; set; } = new();
    }

    public class CreatePrescriptionItemDto
    {
        public int MedicineId { get; set; }
        public Domain.Enums.Dosage Dosage { get; set; }
        public Domain.Enums.Frequency Frequency { get; set; }
        public Domain.Enums.Duration Duration { get; set; }
        public Domain.Enums.Instruction Instruction { get; set; }
        public int Quantity { get; set; } = 1;
    }
}