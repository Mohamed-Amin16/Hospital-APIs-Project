using Microsoft.AspNetCore.Http;
using System;

namespace Application.DTOs.Employee
{
    public class UpdateEmployeeDto
    {
        public string? FullName { get; set; }
        public string? PhoneNumber { get; set; }
        public string? NationalId { get; set; }
        public DateTime? BirthDate { get; set; }
        public IFormFile? Picture { get; set; } 

    }
}