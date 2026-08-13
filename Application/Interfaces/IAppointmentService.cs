using Application.DTOs.Appointment;
using Domain.Common;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Application.Interfaces
{
    public interface IAppointmentService
    {
        Task<ApiResponse<AppointmentDto>> CreateAppointmentAsync(CreateAppointmentDto dto);
        Task<ApiResponse<AppointmentDto>> CreateAppointmentByEmployeeAsync(CreateAppointmentByEmployeeDto dto);
        Task<ApiResponse<AppointmentDto>> GetByIdAsync(int id);
        //Task<ApiResponse<IEnumerable<AppointmentDto>>> GetAllAsync(AppointmentSpecParams specParams);
        Task<ApiResponse<Pagination<AppointmentDto>>> GetAllAsync(AppointmentSpecParams specParams);
        Task<ApiResponse<bool>> DeleteAppointmentAsync(int appointmentId);
        Task<ApiResponse<LatestAppointmentDetailsDto>> GetLatestAppointmentByPatientIdAsync(int patientId);
    }
}