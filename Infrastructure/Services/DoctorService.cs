using Application.DTOs;
using Application.DTOs.Doctor;
using Application.Interfaces;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using Domain.Common; 
using Domain.Entities;
using Infrastructure.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Services
{
    public class DoctorService : IDoctorService
    {
        private readonly ApplicationDbContext _context;
        private readonly IMapper _mapper;
        private readonly IDocumentService _documentService;
        private readonly UserManager<User> _userManager;

        public DoctorService(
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

        public async Task<ApiResponse<List<DoctorDto>>> GetAllAsync(DoctorFilterDto filter)
        {
            var query = _context.Doctors
                .Include(d => d.User)
                .Include(d => d.Clinic)
                .AsNoTracking();

            if (filter.ClinicId.HasValue)
            {
                query = query.Where(d => d.ClinicId == filter.ClinicId.Value);
            }

            if (!string.IsNullOrWhiteSpace(filter.Name))
            {
                var searchName = filter.Name.ToLower().Trim();
                query = query.Where(d => d.User.FullName.ToLower().Contains(searchName) ||
                                         (d.Name != null && d.Name.ToLower().Contains(searchName)));
            }

            if (filter.IsActive.HasValue)
            {
                query = query.Where(d => d.IsActive == filter.IsActive.Value);
            }

            var doctors = await query.ToListAsync();
            var dtos = _mapper.Map<List<DoctorDto>>(doctors);

            return new ApiResponse<List<DoctorDto>>(dtos, "Doctors retrieved successfully", 200);
        }

        public async Task<ApiResponse<List<DoctorCardDto>>> GetDoctorCardsForPatientsAsync(DoctorFilterDto filter)
        {
            var query = _context.Doctors.AsNoTracking();

            if (filter.ClinicId.HasValue)
            {
                query = query.Where(d => d.ClinicId == filter.ClinicId.Value);
            }

            if (!string.IsNullOrWhiteSpace(filter.Name))
            {
                var searchName = filter.Name.ToLower().Trim();
                query = query.Where(d => (d.Name != null && d.Name.ToLower().Contains(searchName)) ||
                                         (d.User != null && d.User.FullName.ToLower().Contains(searchName)));
            }

             if (filter.IsActive.HasValue)
            {
                query = query.Where(d => d.IsActive == filter.IsActive.Value);
            }
            else
            {
                query = query.Where(d => d.IsActive == true); 
            }

            var dtos = await query
                .ProjectTo<DoctorCardDto>(_mapper.ConfigurationProvider)
                .ToListAsync();

            return new ApiResponse<List<DoctorCardDto>>(dtos, "Doctor cards filtered and retrieved successfully.", 200);
        }

        // 2️⃣ Get Doctor By ID

        public async Task<ApiResponse<DoctorDto>> GetByIdAsync(int id)
        {
            var doctor = await _context.Doctors
                .Include(d => d.User)
                .Include(d => d.Clinic)
                .AsNoTracking()
                .FirstOrDefaultAsync(d => d.Id == id);

            if (doctor == null)
            {
                return new ApiResponse<DoctorDto>(null, "Doctor not found", 404, false);
            }

            var dto = _mapper.Map<DoctorDto>(doctor);
            return new ApiResponse<DoctorDto>(dto, "Doctor details retrieved successfully", 200);
        }

        public async Task<ApiResponse<DoctorDto>> UpdateAsync(int id, UpdateDoctorDto dto)
        {
            var doctor = await _context.Doctors
                .Include(d => d.User)
                .FirstOrDefaultAsync(d => d.Id == id);

            if (doctor == null)
            {
                return new ApiResponse<DoctorDto>(null, "Doctor not found", 404, false);
            }

            _mapper.Map(dto, doctor);

            if (doctor.User != null)
            {
                if (!string.IsNullOrEmpty(dto.FullName))
                {
                    doctor.User.FullName = dto.FullName;
                    doctor.Name = dto.FullName;
                }

                if (!string.IsNullOrEmpty(dto.PhoneNumber))
                {
                    doctor.User.PhoneNumber = dto.PhoneNumber;
                }

                if (dto.Picture != null)
                {
                    if (!string.IsNullOrEmpty(doctor.User.Picture))
                    {
                        _documentService.DeleteFile(doctor.User.Picture, "Doctors");
                    }

                    string savedFileName = await _documentService.UploadAsync(dto.Picture, "Doctors");
                    doctor.User.Picture = savedFileName;
                }

                await _userManager.UpdateAsync(doctor.User);
            }

            _context.Doctors.Update(doctor);
            await _context.SaveChangesAsync();

            var updatedDoctor = await _context.Doctors
                .Include(d => d.User)
                .Include(d => d.Clinic)
                .FirstOrDefaultAsync(d => d.Id == id);

            var resultDto = _mapper.Map<DoctorDto>(updatedDoctor);
            return new ApiResponse<DoctorDto>(resultDto, "Doctor updated successfully", 200);
        }

        public async Task<ApiResponse<bool>> DeleteAsync(int id)
        {
            var doctor = await _context.Doctors
                .Include(d => d.User)
                .Include(d => d.Schedules)   
                .Include(d => d.Appointments)
                .FirstOrDefaultAsync(d => d.Id == id);

            if (doctor == null)
            {
                return new ApiResponse<bool>(false, "Doctor not found", 404, false);
            }

            bool hasRelatedData = doctor.Schedules.Any() || doctor.Appointments.Any();

            if (hasRelatedData)
            {
                doctor.IsActive = false;

                _context.Doctors.Update(doctor);
                await _context.SaveChangesAsync();

                return new ApiResponse<bool>(true, "Doctor has related data (appointments/schedules). State changed to Inactive successfully.", 200);
            }
            else
            {
                if (doctor.User != null && !string.IsNullOrEmpty(doctor.User.Picture))
                {
                    _documentService.DeleteFile(doctor.User.Picture, "Doctors");
                }

                _context.Doctors.Remove(doctor);

                if (doctor.User != null)
                {
                    await _userManager.DeleteAsync(doctor.User);
                }

                await _context.SaveChangesAsync();
                return new ApiResponse<bool>(true, "Doctor deleted permanently from database successfully.", 200);
            }
        }
    }
}