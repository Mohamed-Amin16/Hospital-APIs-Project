using Application.DTOs;
using Application.DTOs.Common;
using Application.DTOs.Prescription;
using Domain.Common;

namespace Application.Interfaces.Services
{
    public interface IPrescriptionService
    {
        Task<ApiResponse<List<PatientPrescriptionDetailsDto>>> GetAllPrescriptionsByPatientIdAsync(int patientId);
        Task<ApiResponse<PatientPrescriptionDetailsDto>> GetLatestPrescriptionByPatientIdAsync(int patientId);
        Task<ApiResponse<PrescriptionPreviewDto>> GetPrescriptionPreview(int prescriptionId);
        Task<ApiResponse<bool>> HandleAsync(int prescriptionId);
        Task<ApiResponse<PrescriptionDispenseDetailsDto>> GetDispenseDetailsAsync(int id);
        Task<ApiResponse<Pagination<PrescriptionResponseDto>>> GetAllAsync(PaginationParams param);
        Task<ApiResponse<PrescriptionResponseDto>> GetByIdAsync(int id);
    }
}