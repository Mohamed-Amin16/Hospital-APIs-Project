using Domain.Common;
using Domain.Entities;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using AutoMapper;
using Application.DTOs.Clinic;
using Application.Interfaces;

namespace Infrastructure.Services
{
    public class ClinicServices : IClinicServices
    {
        private readonly ApplicationDbContext _context;
        private readonly IMapper _mapper;
        private readonly IDocumentService _documentService;

        public ClinicServices(ApplicationDbContext context, IMapper mapper, IDocumentService documentService)
        {
            _context = context;
            _mapper = mapper;
            _documentService = documentService;
        }

        public async Task<List<ClinicDto>> GetAllAsync(string? name = null)
        {
            var query = _context.Clinics
                .Include(c => c.Doctors)
                .AsNoTracking();

            if (!string.IsNullOrWhiteSpace(name))
            {
                query = query.Where(c => c.Name.ToLower().Contains(name.ToLower().Trim()));
            }

            var clinics = await query.ToListAsync();

            var clinicDtos = _mapper.Map<List<ClinicDto>>(clinics);

            foreach (var dto in clinicDtos)
            {
                var clinicEntity = clinics.FirstOrDefault(c => c.Id == dto.Id);

                var minDoctorPrice = clinicEntity?.Doctors
                    .Where(d => d.IsActive && d.ConsultationFee.HasValue)
                    .Min(d => (decimal?)d.ConsultationFee.Value);

                dto.DefaultPrice = minDoctorPrice ?? 100;
            }

            return clinicDtos;
        }
        public async Task<List<ClinicNameDto>> GetClinicNameAsync(string? name = null)
        {
            var query = _context.Clinics
                .Include(c => c.Doctors)
                .AsNoTracking();

            if (!string.IsNullOrWhiteSpace(name))
            {
                query = query.Where(c => c.Name.ToLower().Contains(name.ToLower().Trim()));
            }

            var clinics = await query.ToListAsync();

            return _mapper.Map<List<ClinicNameDto>>(clinics);
        }
        public async Task<ClinicDto> GetByIdAsync(int id)
        {
            var clinic = await _context.Clinics
                .Include(c => c.Doctors)
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.Id == id);

            if (clinic == null)
            {
                return null;
            }

            var clinicDto = _mapper.Map<ClinicDto>(clinic);

            var minDoctorPrice = clinic.Doctors
                .Where(d => d.IsActive && d.ConsultationFee.HasValue)
                .Min(d => (decimal?)d.ConsultationFee.Value);

            clinicDto.DefaultPrice = minDoctorPrice ?? 100;

            return clinicDto;
        }
        public async Task<ClinicDto> AddAsync(CreateClinicDto createClinicDto)
        {
            var clinic = _mapper.Map<Clinic>(createClinicDto);
            
            clinic.DefaultPrice = 100;

            if (createClinicDto.Picture != null)
            {
                string savedFileName = await _documentService.UploadAsync(createClinicDto.Picture, "Clinics");
                clinic.Picture = savedFileName;
            }

            await _context.Clinics.AddAsync(clinic);
            await _context.SaveChangesAsync();

            var clinicDto = _mapper.Map<ClinicDto>(clinic);
            clinicDto.DefaultPrice = 100;
            return clinicDto;
        }

        public async Task<ClinicDto?> UpdateAsync(int id, UpdateClinicDto updateClinicDto)
        {
            var clinic = await _context.Clinics
                .Include(c => c.Doctors)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (clinic == null) return null;

            string? oldPictureName = clinic.Picture;

            _mapper.Map(updateClinicDto, clinic);

            if (updateClinicDto.Picture != null)
            {
                if (!string.IsNullOrEmpty(oldPictureName))
                {
                    _documentService.DeleteFile(oldPictureName, "Clinics");
                }

                string savedFileName = await _documentService.UploadAsync(updateClinicDto.Picture, "Clinics");
                clinic.Picture = savedFileName;
            }
            else
            {
                clinic.Picture = oldPictureName;
            }

            _context.Clinics.Update(clinic);
            await _context.SaveChangesAsync();

            var clinicDto = _mapper.Map<ClinicDto>(clinic);

            var minDoctorPrice = clinic.Doctors
                .Where(d => d.IsActive && d.ConsultationFee.HasValue)
                .Min(d => (decimal?)d.ConsultationFee.Value);

            clinicDto.DefaultPrice = minDoctorPrice ?? 100;
            return clinicDto;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var clinic = await _context.Clinics.FindAsync(id);
            if (clinic == null) return false;

            if (!string.IsNullOrEmpty(clinic.Picture))
            {
                _documentService.DeleteFile(clinic.Picture, "Clinics");
            }

            _context.Clinics.Remove(clinic);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}