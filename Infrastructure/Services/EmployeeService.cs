using Application.DTOs.Employee;
using Application.Interfaces;
using AutoMapper;
using Domain.Common;
using Domain.Entities;
using Infrastructure.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly ApplicationDbContext _context;
        private readonly IMapper _mapper;
        private readonly IDocumentService _documentService;
        private readonly UserManager<User> _userManager;

        public EmployeeService(
            ApplicationDbContext context,
            IMapper mapper,
            IDocumentService documentService,
            UserManager<User> userManager)
        {
            _context = context;
            _mapper = mapper;
            _documentService = documentService;
            _userManager = userManager;
        }

        public async Task<ApiResponse<List<EmployeeDto>>> GetAllAsync(EmployeeFilterDto filter)
        {
            var query = _context.Employees
                .Include(e => e.User)
                .AsNoTracking();
            if (filter.Name != null && !string.IsNullOrWhiteSpace(filter.Name))
            {
                var searchName = filter.Name.ToLower().Trim();
                query = query.Where(e => e.User.FullName.ToLower().Contains(searchName));
            }

            if (filter.IsActive.HasValue)
            {
                query = query.Where(e => e.IsActive == filter.IsActive.Value);
            }

            var employees = await query.ToListAsync();
            var dtos = _mapper.Map<List<EmployeeDto>>(employees);

            return new ApiResponse<List<EmployeeDto>>(dtos, "Employees retrieved successfully.", 200);
        }

        public async Task<ApiResponse<EmployeeDto>> GetByIdAsync(int id)
        {
            var employee = await _context.Employees
                .Include(e => e.User)
                .AsNoTracking()
                .FirstOrDefaultAsync(e => e.Id == id);

            if (employee == null)
            {
                return new ApiResponse<EmployeeDto>(null, "Employee not found.", 404, false);
            }

            var dto = _mapper.Map<EmployeeDto>(employee);
            return new ApiResponse<EmployeeDto>(dto, "Employee details retrieved successfully.", 200);
        }

        public async Task<ApiResponse<EmployeeDto>> UpdateAsync(int id, UpdateEmployeeDto dto)
        {
            var employee = await _context.Employees
                .Include(e => e.User)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (employee == null)
            {
                return new ApiResponse<EmployeeDto>(null, "Employee not found.", 404, false);
            }

            if (!string.IsNullOrEmpty(dto.PhoneNumber))
            {
                var isPhoneNumberTaken = await _userManager.Users
                    .AnyAsync(u => u.PhoneNumber == dto.PhoneNumber && u.Id != employee.UserId);

                if (isPhoneNumberTaken)
                {
                    return new ApiResponse<EmployeeDto>(null, "This phone number is already registered with another user.", 400, false);
                }
            }

            _mapper.Map(dto, employee);

            if (employee.User != null)
            {
                if (!string.IsNullOrEmpty(dto.FullName))
                {
                    employee.User.FullName = dto.FullName;
                }

                if (!string.IsNullOrEmpty(dto.PhoneNumber))
                {
                    employee.User.PhoneNumber = dto.PhoneNumber;
                }

                if (dto.Picture != null)
                {
                    if (!string.IsNullOrEmpty(employee.User.Picture))
                    {
                        _documentService.DeleteFile(employee.User.Picture, "Employees");
                    }

                    string savedFileName = await _documentService.UploadAsync(dto.Picture, "Employees");
                    employee.User.Picture = savedFileName;
                }

                var updateResult = await _userManager.UpdateAsync(employee.User);
                if (!updateResult.Succeeded)
                {
                    var errors = string.Join(", ", updateResult.Errors.Select(e => e.Description));
                    return new ApiResponse<EmployeeDto>(null, $"Failed to update identity fields: {errors}", 400, false);
                }
            }

            _context.Employees.Update(employee);
            await _context.SaveChangesAsync();

            var updatedEmployee = await _context.Employees
                .Include(e => e.User)
                .FirstOrDefaultAsync(e => e.Id == id);

            var resultDto = _mapper.Map<EmployeeDto>(updatedEmployee);
            return new ApiResponse<EmployeeDto>(resultDto, "Employee updated successfully.", 200);
        }

        public async Task<ApiResponse<bool>> DeleteAsync(int id)
        {
            var employee = await _context.Employees
                .Include(e => e.User)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (employee == null)
            {
                return new ApiResponse<bool>(false, "Employee not found.", 404, false);
            }

            if (employee.User != null && !string.IsNullOrEmpty(employee.User.Picture))
            {
                _documentService.DeleteFile(employee.User.Picture, "Employees");
            }

            if (employee.User != null)
            {
                var result = await _userManager.DeleteAsync(employee.User);
                if (!result.Succeeded)
                {
                    var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                    return new ApiResponse<bool>(false, $"Failed to delete associated user: {errors}", 400, false);
                }
            }
            else
            {
                _context.Employees.Remove(employee);
                await _context.SaveChangesAsync();
            }

            return new ApiResponse<bool>(true, "Employee and associated user deleted permanently from database successfully.", 200);
        }
    }
}