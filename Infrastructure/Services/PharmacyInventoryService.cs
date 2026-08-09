using Application.DTOs.Common;
using Application.DTOs.PharmacyInventory;
using Application.Interfaces.Services;
using Domain.Common;
using Domain.Entities;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Application.Services
{
    public class PharmacyInventoryService : IPharmacyInventoryService
    {
        private readonly ApplicationDbContext _context;

        public PharmacyInventoryService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<ApiResponse<Pagination<PharmacyInventoryResponseDto>>> GetAllAsync(PaginationParams param)
        {
            var query = _context.PharmacyInventories
                .Include(pi => pi.Medicine)
                .AsNoTracking()
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(param.SearchTerm))
            {
                var term = param.SearchTerm.Trim().ToLower();
                query = query.Where(pi => pi.Medicine.Name.ToLower().Contains(term) ||
                                         pi.BatchNumber.ToLower().Contains(term));
            }

            var totalCount = await query.CountAsync();

            var data = await query
                .Skip((param.PageIndex - 1) * param.PageSize)
                .Take(param.PageSize)
                .Select(pi => MapToResponseDto(pi, pi.Medicine.Name))
                .ToListAsync();

            var paginationData = new Pagination<PharmacyInventoryResponseDto>(
                param.PageIndex, param.PageSize, totalCount, data);

            return new ApiResponse<Pagination<PharmacyInventoryResponseDto>>(paginationData, "Inventory data retrieved successfully.", 200);
        }

        public async Task<ApiResponse<PharmacyInventoryResponseDto>> GetByIdAsync(int id)
        {
            var inventory = await _context.PharmacyInventories
                .Include(pi => pi.Medicine)
                .AsNoTracking()
                .FirstOrDefaultAsync(pi => pi.Id == id);

            if (inventory == null)
                return new ApiResponse<PharmacyInventoryResponseDto>("Inventory record not found.", 404);

            var dto = MapToResponseDto(inventory, inventory.Medicine?.Name);
            return new ApiResponse<PharmacyInventoryResponseDto>(dto, "Inventory record retrieved successfully.", 200);
        }

        public async Task<ApiResponse<IEnumerable<PharmacyInventoryResponseDto>>> GetNearExpiryBatchesAsync(int daysThreshold = 30)
        {
            var targetDate = DateTime.UtcNow.AddDays(daysThreshold);

            var nearExpiryData = await _context.PharmacyInventories
                .Include(pi => pi.Medicine)
                .AsNoTracking()
                .Where(pi => pi.ExpiryDate <= targetDate && pi.QuantityInStock > 0)
                .Select(pi => MapToResponseDto(pi, pi.Medicine.Name))
                .ToListAsync();

            return new ApiResponse<IEnumerable<PharmacyInventoryResponseDto>>(nearExpiryData, "Near expiry items retrieved successfully.", 200);
        }

        public async Task<ApiResponse<PharmacyInventoryResponseDto>> CreateAsync(CreatePharmacyInventoryDto dto)
        {
            var medicine = await _context.Medicines.FindAsync(dto.MedicineId);
            if (medicine == null)
                return new ApiResponse<PharmacyInventoryResponseDto>("Specified MedicineId does not exist.", 400);

            // التأكد من عدم وجود سجل مخزون سابق لنفس الدواء (علاقة 1:1)
            var existingInventory = await _context.PharmacyInventories
                .AnyAsync(pi => pi.MedicineId == dto.MedicineId);

            if (existingInventory)
                return new ApiResponse<PharmacyInventoryResponseDto>("Inventory record already exists for this medicine. Use Update endpoint instead.", 400);

            var inventory = new PharmacyInventory
            {
                MedicineId = dto.MedicineId,
                BatchNumber = dto.BatchNumber,
                QuantityInStock = dto.QuantityInStock,
                UnitPrice = dto.UnitPrice,
                ExpiryDate = dto.ExpiryDate,
                CreatedAt = DateTime.UtcNow
            };

            _context.PharmacyInventories.Add(inventory);
            await _context.SaveChangesAsync();

            var responseDto = MapToResponseDto(inventory, medicine.Name);
            return new ApiResponse<PharmacyInventoryResponseDto>(responseDto, "Inventory record created successfully.", 201);
        }

        public async Task<ApiResponse<bool>> UpdateAsync(int id, UpdatePharmacyInventoryDto dto)
        {
            var inventory = await _context.PharmacyInventories.FindAsync(id);
            if (inventory == null)
                return new ApiResponse<bool>("Inventory record not found to update.", 404);

            inventory.BatchNumber = dto.BatchNumber;
            inventory.QuantityInStock = dto.QuantityInStock;
            inventory.UnitPrice = dto.UnitPrice;
            inventory.ExpiryDate = dto.ExpiryDate;

            await _context.SaveChangesAsync();
            return new ApiResponse<bool>(true, "Inventory record updated successfully.", 200);
        }

        public async Task<ApiResponse<bool>> DeleteAsync(int id)
        {
            var inventory = await _context.PharmacyInventories.FindAsync(id);
            if (inventory == null)
                return new ApiResponse<bool>("Inventory record not found to delete.", 404);

            _context.PharmacyInventories.Remove(inventory);
            await _context.SaveChangesAsync();
            return new ApiResponse<bool>(true, "Inventory record deleted successfully.", 200);
        }

        private static PharmacyInventoryResponseDto MapToResponseDto(PharmacyInventory pi, string? medicineName = null)
        {
            return new PharmacyInventoryResponseDto
            {
                Id = pi.Id,
                MedicineId = pi.MedicineId,
                MedicineName = medicineName ?? pi.Medicine?.Name ?? string.Empty,
                BatchNumber = pi.BatchNumber,
                QuantityInStock = pi.QuantityInStock,
                UnitPrice = pi.UnitPrice,
                ExpiryDate = pi.ExpiryDate,
                CreatedAt = pi.CreatedAt
            };
        }
    }
}