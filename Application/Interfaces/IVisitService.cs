using Application.DTOs.Common;
using Application.DTOs.LabTechnician;
using Application.DTOs.Pharmacist;
using Application.DTOs.Radiology;
using Application.DTOs.Visit;
using Domain.Common;
using Microsoft.AspNetCore.Http;

namespace Application.Interfaces.Services
{
    public interface IVisitService
    {
        // 1. إدارة الزيارة نفسها
        Task<ApiResponse<int>> CreateVisitAsync(int Id);

        Task<ApiResponse<int>> GetVisitIdByAppointmentIdAsync(int appointmentId);
        Task<ApiResponse<bool>> UpdateVisitDiagnosisAsync(int visitId, string diagnosis);

        Task<ApiResponse<bool>> UpdateVisitPrescriptionImageAsync(int visitId, IFormFile imageFile);
       
        Task<ApiResponse<VisitDetailsDto>> GetVisitDetailsAsync(int visitId);

        // 2. طلبات الأشعة (إضافة وحذف)
        Task<ApiResponse<int>> AddRadiologyRequestAsync(int visitId, DTOs.Radiology.CreateRadiologyRequestDto dto);
        Task<ApiResponse<bool>> DeleteRadiologyRequestAsync(int requestId);

        // 3. طلبات التحاليل (إضافة وحذف)
        Task<ApiResponse<int>> AddLabRequestAsync(int visitId, CreateLabRequestDto dto);
        Task<ApiResponse<bool>> DeleteLabRequestAsync(int requestId);

        // 4. الروشتة وملحقاتها (إنشاء، تعديل، حذف)
        Task<ApiResponse<int>> CreatePrescriptionForVisitAsync(int visitId, CreateVisitPrescriptionDto dto);
        Task<ApiResponse<bool>> DeletePrescriptionAsync(int prescriptionId);
        Task<ApiResponse<Pagination<PharmacistVisitResponseDto>>> GetVisitsForPharmacistAsync(PaginationParams param, bool? isDispensed);

        Task<ApiResponse<Pagination<RadiologistVisitResponseDto>>> GetVisitsForRadiologistAsync(PaginationParams param);

        Task<ApiResponse<Pagination<LabTechVisitResponseDto>>> GetVisitsForLabTechnicianAsync(PaginationParams param);
        Task<ApiResponse<Pagination<ComprehensiveVisitResponseDto>>> GetComprehensiveVisitsAsync(ComprehensiveFilterParams param);
    }
}