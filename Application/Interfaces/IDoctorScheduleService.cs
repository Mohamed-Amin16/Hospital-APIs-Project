using Application.DTOs.DoctorSchedule;
using Domain.Common;

namespace Application.Interfaces
{
    public interface IDoctorScheduleService
    {
        Task<ApiResponse<DoctorScheduleDto>> CreateAsync(CreateDoctorScheduleDto dto);
        Task<ApiResponse<List<DoctorScheduleDto>>> GetAllAsync(DoctorScheduleFilterDto filter);
        Task<ApiResponse<DoctorScheduleDto>> GetByIdAsync(int id);
        Task<ApiResponse<DoctorScheduleDto>> UpdateAsync(int id, UpdateDoctorScheduleDto dto);
        Task<ApiResponse<bool>> DeleteAsync(int id);
        Task<ApiResponse<List<DoctorAvailableSlotsDto>>> GetAvailableSlotsByMonthAsync(int month, int doctorId);
        Task<ApiResponse<List<DoctorDaySlotsDto>>> GetAvailableSlotsByDayAsync(int doctorId, DateOnly date);
    }
}