using System;

namespace Application.DTOs.Employee
{
    public class EmployeeDto
    {
        public int Id { get; set; }
        public string UserId { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string? Email { get; set; }
        public string? PhoneNumber { get; set; }
        public string? NationalId { get; set; }
        public DateTime? BirthDate { get; set; }
        public string? Picture { get; set; }
        public bool IsActive { get; set; }

    }
}