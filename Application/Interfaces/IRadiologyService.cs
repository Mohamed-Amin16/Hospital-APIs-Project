using Application.DTOs.Radiology;
using Domain.Common;
using Domain.Enums;

namespace Application.Interfaces
{
    public interface IRadiologyService
    {
        Task<ApiResponse<RadiologyTestDto>> CreateTestAsync(CreateRadiologyTestDto dto);
        Task<ApiResponse<IEnumerable<RadiologyTestDto>>> GetAllActiveTestsAsync(string? search = null);

        Task<ApiResponse<RadiologyTestDto>> GetTestByIdAsync(int id);
        Task<ApiResponse<RadiologyTestDto>> UpdateTestAsync(int id, UpdateRadiologyTestDto dto);
        Task<ApiResponse<bool>> DeleteTestAsync(int id);
        Task<ApiResponse<IEnumerable<PendingRadiologyRequestDto>>> GetRequestsAsync(RadiologyRequestStatus? status = null, string? search = null);
        Task<ApiResponse<bool>> SubmitResultAsync(int requestId, SubmitRadiologyResultDto dto);
        Task<ApiResponse<PendingRadiologyRequestDto>> GetRequestByIdAsync(int requestId);
    }
}