using Application.DTOs.Common;
using Application.DTOs.Visit;
using Domain.Common;

namespace Application.Interfaces.Services
{
    public interface IVisitService
    {
        // 1. إدارة الزيارة نفسها
        Task<ApiResponse<int>> CreateVisitAsync(CreateVisitDto dto);
        Task<ApiResponse<bool>> UpdateVisitAsync(int visitId, UpdateVisitDto dto);
        Task<ApiResponse<VisitDetailsDto>> GetVisitDetailsAsync(int visitId);

        // 2. طلبات الأشعة (إضافة وحذف)
        Task<ApiResponse<int>> AddRadiologyRequestAsync(int visitId, CreateRadiologyRequestDto dto);
        Task<ApiResponse<bool>> DeleteRadiologyRequestAsync(int requestId);

        // 3. طلبات التحاليل (إضافة وحذف)
        Task<ApiResponse<int>> AddLabRequestAsync(int visitId, CreateLabRequestDto dto);
        Task<ApiResponse<bool>> DeleteLabRequestAsync(int requestId);

        // 4. الروشتة وملحقاتها (إنشاء، تعديل، حذف)
        Task<ApiResponse<int>> CreatePrescriptionForVisitAsync(int visitId, CreateVisitPrescriptionDto dto);
        Task<ApiResponse<bool>> DeletePrescriptionAsync(int prescriptionId);
    }
}