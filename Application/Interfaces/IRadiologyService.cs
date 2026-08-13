using Application.DTOs.Common;
using Application.DTOs.Radiology;
using Domain.Common;
using Domain.Enums;

namespace Application.Interfaces
{
    public interface IRadiologyService
    {
        Task<ApiResponse<RadiologyTestDto>> CreateTestAsync(CreateRadiologyTestDto dto);
        Task<ApiResponse<Pagination<RadiologyTestDto>>> GetAllActiveTestsAsync(PaginationParams param, string? search = null);
        Task<ApiResponse<RadiologyTestDto>> GetTestByIdAsync(int id);
        Task<ApiResponse<RadiologyTestDto>> UpdateTestAsync(int id, UpdateRadiologyTestDto dto);
        Task<ApiResponse<bool>> DeleteTestAsync(int id);
        Task<ApiResponse<Pagination<PendingRadiologyRequestDto>>> GetRequestsAsync(PaginationParams param, RadiologyRequestStatus? status = null, string? search = null);
        Task<ApiResponse<bool>> SubmitResultAsync(int requestId, SubmitRadiologyResultDto dto);
        Task<ApiResponse<PendingRadiologyRequestDto>> GetRequestByIdAsync(int requestId);
        Task<ApiResponse<PatientRadiologyRequestsDto>> GetLatestRadiologyResultByPatientIdAsync(int patientId);
        Task<ApiResponse<List<PatientRadiologyRequestsDto>>> GetAllRadiologyRequestsByPatientIdAsync(int patientId);
}
}