using Application.DTOs.Patient;
using Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces
{
    public interface IPatientService
    {
        Task<ApiResponse<List<PatientDto>>> GetAllAsync(PatientFilterDto filter);
        Task<ApiResponse<PatientDto>> GetByIdAsync(int id);
        Task<ApiResponse<PatientDto>> UpdateAsync(int id, UpdatePatientDto dto);
        Task<ApiResponse<bool>> DeleteAsync(int id);
    }
}
