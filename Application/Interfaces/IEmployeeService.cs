using Application.DTOs;
using Application.DTOs.Employee;
using Domain.Common;

namespace Application.Interfaces
{
    public interface IEmployeeService
    {
        Task<ApiResponse<List<EmployeeDto>>> GetAllAsync(EmployeeFilterDto filter);
        Task<ApiResponse<EmployeeDto>> GetByIdAsync(int id);
        Task<ApiResponse<EmployeeDto>> UpdateAsync(int id, UpdateEmployeeDto dto);
        Task<ApiResponse<bool>> DeleteAsync(int id);
    }
}