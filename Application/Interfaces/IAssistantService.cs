using Application.DTOs.Doctor;
using Application.DTOs.Employee;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces
{
    public interface IAssistantService
    {
        Task<bool> AssignAssistantToDoctorAsync(int doctorId, int employeeId);
        Task<bool> RemoveAssistantFromDoctorAsync(int doctorId);
        Task<IReadOnlyList<DoctorDto>> GetDoctorsByAssistantAsync(int employeeId);
        Task<IReadOnlyList<EmployeeAssist>> GetEmployeesByRoleAssistantAsync();
        Task<IReadOnlyList<DoctorWithAssistantDto>> GetAllDoctorsWithFilterAsync(bool? hasAssistant);



    }
}
