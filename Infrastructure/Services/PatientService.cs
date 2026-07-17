using Application.DTOs.Patient;
using Application.Interfaces;
using AutoMapper;
using Domain.Common;
using Domain.Entities;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Services
{
    public class PatientService : IPatientService
    {
        private readonly ApplicationDbContext _context;
        private readonly IMapper _mapper;
        private readonly IDocumentService _documentService; 

        public PatientService(ApplicationDbContext context, IMapper mapper, IDocumentService documentService)
        {
            _context = context;
            _mapper = mapper;
            _documentService = documentService;
        }

        public async Task<ApiResponse<List<PatientDto>>> GetAllAsync(PatientFilterDto filter)
        {
            var query = _context.Patients
                .Include(p => p.User)
                .AsNoTracking(); 

            if (!string.IsNullOrEmpty(filter.SearchTerm))
            {
                var term = filter.SearchTerm.Trim().ToLower();

                query = query.Where(p => p.User.FullName.ToLower().Contains(term)
                                      || p.User.PhoneNumber.Contains(term)
                                      || (p.User.NationalId != null && p.User.NationalId.Contains(term)));
            }

            var patients = await query.ToListAsync();
            var dtos = _mapper.Map<List<PatientDto>>(patients);

            return new ApiResponse<List<PatientDto>>(dtos, "Patients retrieved successfully.", 200);
        }
        public async Task<ApiResponse<PatientDto>> GetByIdAsync(int id)
        {
            var patient = await _context.Patients
                .Include(p => p.User)
                .AsNoTracking()      
                .FirstOrDefaultAsync(p => p.Id == id);

            if (patient == null)
            {
                return new ApiResponse<PatientDto>(null, "Patient not found", 404, false);
            }

            var dto = _mapper.Map<PatientDto>(patient);

            return new ApiResponse<PatientDto>(dto, "Patient details retrieved successfully", 200);
        }
        public async Task<ApiResponse<PatientDto>> UpdateAsync(int id, UpdatePatientDto dto)
        {
            var patient = await _context.Patients
                .Include(p => p.User)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (patient == null)
                return new ApiResponse<PatientDto>(null, "Patient not found.", 404, false);

            if (!string.IsNullOrWhiteSpace(dto.PhoneNumber))
            {
                var phoneTrimmed = dto.PhoneNumber.Trim();

                var isPhoneTaken = await _context.Users
                    .AnyAsync(u => u.PhoneNumber == phoneTrimmed && u.Id != patient.UserId);

                if (isPhoneTaken)
                {
                    return new ApiResponse<PatientDto>(null, "This phone number is already registered by another user.", 400, false);
                }
            }

            _mapper.Map(dto, patient);

            if (patient.User != null)
            {
                if (!string.IsNullOrWhiteSpace(dto.FullName)) patient.User.FullName = dto.FullName.Trim();
                if (!string.IsNullOrWhiteSpace(dto.PhoneNumber)) patient.User.PhoneNumber = dto.PhoneNumber.Trim();
                if (!string.IsNullOrWhiteSpace(dto.NationalId)) patient.User.NationalId = dto.NationalId.Trim();
                if (dto.BirthDate.HasValue) patient.User.BirthDate = dto.BirthDate;

                if (dto.Picture != null)
                {
                    if (!string.IsNullOrEmpty(patient.User.Picture))
                    {
                        _documentService.DeleteFile(patient.User.Picture, "Patients");
                    }

                    string savedFileName = await _documentService.UploadAsync(dto.Picture, "Patients");
                    patient.User.Picture = savedFileName;
                }

                _context.Users.Update(patient.User);
            }

            _context.Patients.Update(patient);
            await _context.SaveChangesAsync();

            var updatedPatient = await _context.Patients
                .Include(p => p.User)
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == id);

            var resultDto = _mapper.Map<PatientDto>(updatedPatient);
            return new ApiResponse<PatientDto>(resultDto, "Patient profile updated successfully.", 200);
        }

        public async Task<ApiResponse<bool>> DeleteAsync(int id)
        {
            var patient = await _context.Patients
                .Include(p => p.User)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (patient == null)
                return new ApiResponse<bool>(false, "Patient not found.", 404, false);

            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var user = patient.User;
                string? pictureToDelete = user?.Picture;

                _context.Patients.Remove(patient);
                if (user != null)
                {
                    _context.Users.Remove(user);
                }

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                if (!string.IsNullOrEmpty(pictureToDelete))
                {
                    _documentService.DeleteFile(pictureToDelete, "Patients");
                }

                return new ApiResponse<bool>(true, "Patient and associated user account deleted successfully.", 200);
            }
            catch (DbUpdateException)
            {
                await transaction.RollbackAsync();
                return new ApiResponse<bool>(false, "Cannot delete patient because they have related appointment history.", 400, false);
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return new ApiResponse<bool>(false, $"An error occurred: {ex.Message}", 500, false);
            }
        }
    }
}