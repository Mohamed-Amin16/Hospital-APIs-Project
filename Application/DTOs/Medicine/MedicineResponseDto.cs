using Domain.Enums;

namespace Application.DTOs.Medicine
{
    public class MedicineResponseDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string ActiveIngredient { get; set; } = string.Empty;
        public MedicineForm Form { get; set; }
        public string FormName => Form.ToString(); // سهولة العرض في الـ Frontend
        public bool IsActive { get; set; }
    }
}