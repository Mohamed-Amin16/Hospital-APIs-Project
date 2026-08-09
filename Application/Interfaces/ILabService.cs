using Application.DTOs.Lab;
using Domain.Common;
using Domain.Enums;

namespace Application.Interfaces
{
    public interface ILabService
    {
        Task<ApiResponse<LabTestDto>> CreateTestAsync(CreateLabTestDto dto);
        Task<ApiResponse<IEnumerable<LabTestDto>>> GetAllActiveTestsAsync(string? search = null);
        Task<ApiResponse<LabTestDto>> GetTestByIdAsync(int id);
        Task<ApiResponse<LabTestDto>> UpdateTestAsync(int id, UpdateLabTestDto dto);
        Task<ApiResponse<bool>> DeleteTestAsync(int id);

        Task<ApiResponse<bool>> RequestTestAsync(CreateLabRequestDto dto);
        Task<ApiResponse<IEnumerable<PendingLabRequestDto>>> GetRequestsAsync(LabRequestStatus? status = null, string? search = null);
        Task<ApiResponse<PendingLabRequestDto>> GetRequestByIdAsync(int requestId);
        Task<ApiResponse<bool>> SubmitResultAsync(int requestId, SubmitLabResultDto dto);
    }
}