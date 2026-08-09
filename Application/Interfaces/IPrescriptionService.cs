using Application.DTOs.Common;
using Application.DTOs.Prescription;
using Domain.Common;

namespace Application.Interfaces.Services
{
    public interface IPrescriptionService
    {
        Task<ApiResponse<Pagination<PrescriptionResponseDto>>> GetAllAsync(PaginationParams param);
        Task<ApiResponse<PrescriptionResponseDto>> GetByIdAsync(int id);
    }
}