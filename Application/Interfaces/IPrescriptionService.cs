using Application.DTOs.Common;
using Application.DTOs.Prescription;
using Domain.Common;

namespace Application.Interfaces.Services
{
    public interface IPrescriptionService
    {
        Task<ApiResponse<List<PatientPrescriptionDetailsDto>>> GetAllPrescriptionsByPatientIdAsync(int patientId);
        Task<ApiResponse<PatientPrescriptionDetailsDto>> GetLatestPrescriptionByPatientIdAsync(int patientId);
        Task<ApiResponse<Pagination<PrescriptionResponseDto>>> GetAllAsync(PaginationParams param);
        Task<ApiResponse<PrescriptionResponseDto>> GetByIdAsync(int id);
    }
}