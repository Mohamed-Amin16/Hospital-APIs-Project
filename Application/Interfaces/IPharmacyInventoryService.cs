using Application.DTOs.Common;
using Application.DTOs.PharmacyInventory;
using Domain.Common;

namespace Application.Interfaces.Services
{
    public interface IPharmacyInventoryService
    {
        Task<ApiResponse<Pagination<PharmacyInventoryResponseDto>>> GetAllAsync(PaginationParams param);
        Task<ApiResponse<PharmacyInventoryResponseDto>> GetByIdAsync(int id);
        Task<ApiResponse<IEnumerable<PharmacyInventoryResponseDto>>> GetNearExpiryBatchesAsync(int daysThreshold);
        Task<ApiResponse<PharmacyInventoryResponseDto>> CreateAsync(CreatePharmacyInventoryDto dto);
        Task<ApiResponse<bool>> UpdateAsync(int id, UpdatePharmacyInventoryDto dto);
        Task<ApiResponse<bool>> DeleteAsync(int id);
    }
}