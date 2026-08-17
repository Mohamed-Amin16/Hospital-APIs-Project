using Application.DTOs.Appointment;
using Application.DTOs.Common;
using Application.DTOs.Queue;
using Domain.Common;

namespace Application.Interfaces
{
    public interface IQueueService
    {
        Task<ApiResponse<Pagination<QueueDto>>> GetQueueByScheduleIdAsync(int doctorScheduleId, PaginationParams param);
        Task<ApiResponse<QueueDto>> GetCurrentPatientInQueueAsync(int doctorScheduleId);
        Task<ApiResponse<PatientQueueTrackingDto>> GetPatientQueueTrackingAsync(int appointmentId);
        Task<ApiResponse<bool>> StartPatientSessionAsync(int appointmentId);
        Task<ApiResponse<bool>> DelayPatientInQueueAsync(int appointmentId);
        Task<ApiResponse<bool>> CompletePatientSessionAsync(int appointmentId);
    }
}