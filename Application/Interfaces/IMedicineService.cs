using Application.DTOs.Common;
using Application.DTOs.Medicine;
using Domain.Common;

namespace Application.Interfaces.Services
{
    public interface IMedicineService
    {
        Task<ApiResponse<Pagination<MedicineResponseDto>>> GetAllAsync(PaginationParams param);
        Task<ApiResponse<MedicineResponseDto>> GetByIdAsync(int id);
        Task<ApiResponse<MedicineResponseDto>> CreateAsync(CreateMedicineDto dto);
        Task<ApiResponse<bool>> UpdateAsync(int id, CreateMedicineDto dto);
        Task<ApiResponse<bool>> DeleteAsync(int id);
    }
}