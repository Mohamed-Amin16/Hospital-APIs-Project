using Application.DTOs.Clinic;
using Domain.Common;
using Domain.Entities;

namespace Application.Interfaces
{
    public interface IClinicServices
    {
        Task<List<ClinicDto>> GetAllAsync(string? name);
        Task<ClinicDto> GetByIdAsync(int id);
        Task<ClinicDto> AddAsync(CreateClinicDto createClinicDto);

        Task<ClinicDto?> UpdateAsync(int id, UpdateClinicDto updateClinicDto);
        Task<List<ClinicNameDto>> GetClinicNameAsync(string? name = null);
        Task<bool> DeleteAsync(int id);
    }
}
