using Application.DTOs.Common;
using Application.DTOs.Medicine;
using Application.Interfaces.Services;
using Domain.Common;
using Domain.Entities;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Application.Services
{
    public class MedicineService : IMedicineService
    {
        private readonly ApplicationDbContext _context;

        public MedicineService(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<ApiResponse<Pagination<MedicineResponseDto>>> GetAllAsync(PaginationParams param)
        {
            var query = _context.Medicines.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(param.SearchTerm))
            {
                var term = param.SearchTerm.Trim().ToLower();
                query = query.Where(m => m.Name.ToLower().Contains(term) ||
                                         m.ActiveIngredient.ToLower().Contains(term));
            }

            var totalCount = await query.CountAsync();

            // 1. إضافة الترتيب هنا (مثلاً الأحدث أو حسب الـ Id) لضمان ثبات النتائج
            query = query.OrderBy(m => m.Id); // أو OrderByDescending(m => m.Id)

            var data = await query
                .Skip((param.PageIndex - 1) * param.PageSize)
                .Take(param.PageSize)
                .Select(m => new MedicineResponseDto
                {
                    Id = m.Id,
                    Name = m.Name,
                    ActiveIngredient = m.ActiveIngredient,
                    Form = m.Form,
                    IsActive = m.IsActive
                })
                .ToListAsync();

            var paginationData = new Pagination<MedicineResponseDto>(
                param.PageIndex,
                param.PageSize,
                totalCount,
                data
            );

            return new ApiResponse<Pagination<MedicineResponseDto>>(paginationData, "Data retrieved successfully.", 200);
        }
        public async Task<ApiResponse<MedicineResponseDto>> GetByIdAsync(int id)
        {
            var medicine = await _context.Medicines.FindAsync(id);

            if (medicine == null)
                return new ApiResponse<MedicineResponseDto>("Medicine not found.", 404);

            var dto = new MedicineResponseDto
            {
                Id = medicine.Id,
                Name = medicine.Name,
                ActiveIngredient = medicine.ActiveIngredient,
                Form = medicine.Form,
                IsActive = medicine.IsActive
            };

            return new ApiResponse<MedicineResponseDto>(dto, "Medicine retrieved successfully.", 200);
        }

        
        public async Task<ApiResponse<MedicineResponseDto>> CreateAsync(CreateMedicineDto dto)
        {
            var medicine = new Medicine
            {
                Name = dto.Name,
                ActiveIngredient = dto.ActiveIngredient,
                Form = dto.Form,
                IsActive = dto.IsActive
            };

            _context.Medicines.Add(medicine);
            await _context.SaveChangesAsync();

            var responseDto = new MedicineResponseDto
            {
                Id = medicine.Id,
                Name = medicine.Name,
                ActiveIngredient = medicine.ActiveIngredient,
                Form = medicine.Form,
                IsActive = medicine.IsActive
            };

            return new ApiResponse<MedicineResponseDto>(responseDto, "Medicine created successfully.", 201);
        }

        public async Task<ApiResponse<bool>> UpdateAsync(int id, CreateMedicineDto dto)
        {
            var medicine = await _context.Medicines.FindAsync(id);
            if (medicine == null)
                return new ApiResponse<bool>("Medicine not found to update.", 404);

            medicine.Name = dto.Name;
            medicine.ActiveIngredient = dto.ActiveIngredient;
            medicine.Form = dto.Form;
            medicine.IsActive = dto.IsActive;

            await _context.SaveChangesAsync();
            return new ApiResponse<bool>(true, "Medicine updated successfully.", 200);
        }

        public async Task<ApiResponse<bool>> DeleteAsync(int id)
        {
            var medicine = await _context.Medicines.FindAsync(id);
            if (medicine == null)
                return new ApiResponse<bool>("Medicine not found to delete.", 404);

            var hasPrescriptions = await _context.PrescriptionItems.AnyAsync(pi => pi.MedicineId == id);
            if (hasPrescriptions)
            {
                return new ApiResponse<bool>(
                    "Cannot delete this medicine because it is linked to existing prescriptions. Consider deactivating it instead.",
                    400
                );
            }

            _context.Medicines.Remove(medicine);
            await _context.SaveChangesAsync();
            return new ApiResponse<bool>(true, "Medicine deleted successfully.", 200);
        }
    }
}