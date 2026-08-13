using Application.DTOs.Common;
using Application.DTOs.Lab;
using Application.DTOs.LabTechnician;
using Domain.Common;
using Domain.Enums;

namespace Application.Interfaces
{
    public interface ILabService
    {
        Task<ApiResponse<LabTestDto>> CreateTestAsync(CreateLabTestDto dto);
        Task<ApiResponse<Pagination<LabTestDto>>> GetAllActiveTestsAsync(PaginationParams param, string? search = null);
       
        Task<ApiResponse<LabTestDto>> GetTestByIdAsync(int id);
        Task<ApiResponse<LabTestDto>> UpdateTestAsync(int id, UpdateLabTestDto dto);
        Task<ApiResponse<bool>> DeleteTestAsync(int id);

        Task<ApiResponse<bool>> RequestTestAsync(CreateLabRequestDto dto);
        Task<ApiResponse<Pagination<PendingLabRequestDto>>> GetRequestsAsync(PaginationParams param, LabRequestStatus? status = null, string? search = null);
        Task<ApiResponse<PendingLabRequestDto>> GetRequestByIdAsync(int requestId);
        Task<ApiResponse<bool>> SubmitResultAsync(int requestId, SubmitLabResultDto dto);
        Task<ApiResponse<List<PatientLabRequestsDto>>> GetAllLabRequestsByPatientIdAsync(int patientId);
        Task<ApiResponse<PatientLabRequestsDto>> GetLatestLabResultByPatientIdAsync(int patientId);
    }
}