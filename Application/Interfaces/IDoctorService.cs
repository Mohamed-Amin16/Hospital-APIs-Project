using Application.DTOs.Doctor;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


using Application.DTOs;
using Domain.Common;

namespace Application.Interfaces
{
    public interface IDoctorService
    {
        Task<ApiResponse<List<DoctorDto>>> GetAllAsync(DoctorFilterDto filter);
        Task<ApiResponse<DoctorDto>> GetByIdAsync(int id);
        Task<ApiResponse<DoctorDto>> UpdateAsync(int id, UpdateDoctorDto dto);
        Task<ApiResponse<bool>> DeleteAsync(int id);
        Task<ApiResponse<List<DoctorCardDto>>> GetDoctorCardsForPatientsAsync(DoctorFilterDto filter);
    }
}