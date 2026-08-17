using Application.DTOs;
using Application.DTOs.Common;
using Application.DTOs.Prescription;
using Application.Interfaces.Services;
using Domain.Common;
using Domain.Entities;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Application.Services
{
    public class PrescriptionService : IPrescriptionService
    {
        private readonly ApplicationDbContext _context;

        public PrescriptionService(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<ApiResponse<List<PatientPrescriptionDetailsDto>>> GetAllPrescriptionsByPatientIdAsync(int patientId)
        {
            var patientExists = await _context.Patients.AnyAsync(p => p.Id == patientId);
            if (!patientExists)
            {
                return new ApiResponse<List<PatientPrescriptionDetailsDto>>(null, "Patient not found.", 404, false);
            }

            var visits = await _context.Visits
                .AsNoTracking()
                .Include(v => v.Prescription)
                    .ThenInclude(p => p.PrescriptionItems)
                        .ThenInclude(pi => pi.Medicine)
                .Where(v => v.PatientId == patientId && (v.PrescriptionImageUrl != null || v.Prescription != null))
                .OrderByDescending(v => v.VisitDate)
                .Select(v => new PatientPrescriptionDetailsDto
                {
                    VisitId = v.Id,
                    VisitDate = v.VisitDate,
                    DoctorName = v.DoctorName,
                    Diagnosis = v.Diagnosis,
                    PrescriptionImageUrl = v.PrescriptionImageUrl,
                    PrescriptionId = v.Prescription != null ? v.Prescription.Id : (int?)null,
                    PrescriptionNotes = v.Prescription != null ? v.Prescription.Notes : string.Empty,
                    PrescriptionItems = v.Prescription != null
                        ? v.Prescription.PrescriptionItems.Select(pi => new PrescriptionItemDto
                        {
                            MedicineName = pi.Medicine.Name,
                            ActiveIngredient = pi.Medicine.ActiveIngredient,
                            Form = pi.Medicine.Form.ToString(),
                            Dosage = pi.Dosage.ToString(),
                            Frequency = pi.Frequency.ToString(),
                            Duration = pi.Duration.ToString(),
                            Instruction = pi.Instruction.ToString(),
                            Quantity = pi.Quantity
                        }).ToList()
                        : new List<PrescriptionItemDto>()
                })
                .ToListAsync();

            return new ApiResponse<List<PatientPrescriptionDetailsDto>>(visits, "Patient prescriptions retrieved successfully.", 200);
        }

        public async Task<ApiResponse<PatientPrescriptionDetailsDto>> GetLatestPrescriptionByPatientIdAsync(int patientId)
        {
            var patientExists = await _context.Patients.AnyAsync(p => p.Id == patientId);
            if (!patientExists)
            {
                return new ApiResponse<PatientPrescriptionDetailsDto>(null, "Patient not found.", 404, false);
            }

            var latestVisit = await _context.Visits
                .AsNoTracking()
                .Include(v => v.Prescription)
                    .ThenInclude(p => p.PrescriptionItems)
                        .ThenInclude(pi => pi.Medicine)
                .Where(v => v.PatientId == patientId && (v.PrescriptionImageUrl != null || v.Prescription != null))
                .OrderByDescending(v => v.VisitDate)
                .Select(v => new PatientPrescriptionDetailsDto
                {
                    VisitId = v.Id,
                    VisitDate = v.VisitDate,
                    DoctorName = v.DoctorName,
                    Diagnosis = v.Diagnosis,
                    PrescriptionImageUrl = v.PrescriptionImageUrl,
                    PrescriptionId = v.Prescription != null ? v.Prescription.Id : (int?)null,
                    PrescriptionNotes = v.Prescription != null ? v.Prescription.Notes : string.Empty,
                    PrescriptionItems = v.Prescription != null
                        ? v.Prescription.PrescriptionItems.Select(pi => new PrescriptionItemDto
                        {
                            MedicineName = pi.Medicine.Name,
                            ActiveIngredient = pi.Medicine.ActiveIngredient,
                            Form = pi.Medicine.Form.ToString(),
                            Dosage = pi.Dosage.ToString(),
                            Frequency = pi.Frequency.ToString(),
                            Duration = pi.Duration.ToString(),
                            Instruction = pi.Instruction.ToString(),
                            Quantity = pi.Quantity
                        }).ToList()
                        : new List<PrescriptionItemDto>()
                })
                .FirstOrDefaultAsync();

            if (latestVisit == null)
            {
                return new ApiResponse<PatientPrescriptionDetailsDto>(null, "No prescriptions found for this patient.", 404, false);
            }

            return new ApiResponse<PatientPrescriptionDetailsDto>(latestVisit, "Latest prescription retrieved successfully.", 200);
        }

        public async Task<ApiResponse<PrescriptionDispenseDetailsDto>> GetDispenseDetailsAsync(int id)
        {
            var prescription = await _context.Prescriptions
                .AsNoTracking()
                .Include(p => p.PrescriptionItems)
                    .ThenInclude(pi => pi.Medicine)
                        .ThenInclude(m => m.PharmacyInventory)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (prescription == null)
                return new ApiResponse<PrescriptionDispenseDetailsDto>("الروشتة غير موجودة", 404);

            var response = new PrescriptionDispenseDetailsDto
            {
                PrescriptionId = prescription.Id,
                PrescriptionDate = prescription.Date,
                IsDispensed = prescription.IsDispensed,
                Notes = prescription.Notes,
                Items = prescription.PrescriptionItems.Select(item => new PrescriptionDispenseItemDto
                {
                    MedicineId = item.MedicineId,
                    MedicineName = item.Medicine?.Name ?? string.Empty,
                    ActiveIngredient = item.Medicine?.ActiveIngredient ?? string.Empty,
                    RequiredQuantity = item.Quantity,
                    InstructionsSummary = $"{item.Dosage} - {item.Frequency} - {item.Duration} - {item.Instruction}",
                    UnitPrice = item.Medicine?.PharmacyInventory?.UnitPrice ?? 0,
                    AvailableQuantity = item.Medicine?.PharmacyInventory?.QuantityInStock ?? 0,
                    IsAvailable = (item.Medicine?.PharmacyInventory?.QuantityInStock ?? 0) >= item.Quantity
                }).ToList()
            };
            
            return new ApiResponse<PrescriptionDispenseDetailsDto>(response, "تم استرجاع تفاصيل الصرف بنجاح", 200);
        }


        public async Task<ApiResponse<Pagination<PrescriptionResponseDto>>> GetAllAsync(PaginationParams param)
        {
            var query = _context.Prescriptions
                .Include(p => p.Visit)
                    .ThenInclude(v => v.Appointment)
                .Include(p => p.Visit)
                    .ThenInclude(v => v.Appointment)
                .Include(p => p.PrescriptionItems)
                    .ThenInclude(pi => pi.Medicine)
                        .ThenInclude(m => m.PharmacyInventory)
                .AsNoTracking();

            var totalCount = await query.CountAsync();

            var prescriptions = await query
                .OrderByDescending(p => p.Date)
                .Skip((param.PageIndex - 1) * param.PageSize)
                .Take(param.PageSize)
                .ToListAsync();

            var data = prescriptions.Select(MapToResponseDto).ToList();

            var paginationData = new Pagination<PrescriptionResponseDto>(
                param.PageIndex, param.PageSize, totalCount, data);

            return new ApiResponse<Pagination<PrescriptionResponseDto>>(paginationData, "Prescriptions retrieved successfully.", 200);
        }

        public async Task<ApiResponse<PrescriptionResponseDto>> GetByIdAsync(int id)
        {
            var prescription = await _context.Prescriptions
                .Include(p => p.Visit)
                    .ThenInclude(v => v.Appointment)
                        .ThenInclude(a => a.Patient)
                .Include(p => p.Visit)
                    .ThenInclude(v => v.Appointment)
                        .ThenInclude(a => a.DoctorSchedule)
                            .ThenInclude(ds => ds.Doctor)
                .Include(p => p.PrescriptionItems)
                    .ThenInclude(pi => pi.Medicine)
                        .ThenInclude(m => m.PharmacyInventory)
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == id);

            if (prescription == null)
                return new ApiResponse<PrescriptionResponseDto>("Prescription not found.", 404);

            return new ApiResponse<PrescriptionResponseDto>(MapToResponseDto(prescription), "Prescription retrieved successfully.", 200);
        }


        private static PrescriptionResponseDto MapToResponseDto(Prescription p)
        {
            var items = p.PrescriptionItems.Select(item => new PrescriptionItemResponseDto
            {
                Id = item.Id,
                MedicineId = item.MedicineId,
                MedicineName = item.Medicine?.Name ?? string.Empty,
                Dosage = item.Dosage,
                Frequency = item.Frequency,
                Duration = item.Duration,
                Instruction = item.Instruction,
                Quantity = item.Quantity,
                UnitPrice = item.Medicine?.PharmacyInventory?.UnitPrice ?? 0

            }).ToList();

            string patientName = !string.IsNullOrWhiteSpace(p.Visit?.PatientName)
                ? p.Visit.PatientName
                : (p.Visit?.Appointment?.Patient != null
                    ? $"{p.Visit.Appointment.Patient.User.FullName}"
                    : string.Empty);

            string doctorName = !string.IsNullOrWhiteSpace(p.Visit?.DoctorName)
                ? p.Visit.DoctorName
                : (p.Visit?.Appointment?.DoctorSchedule?.Doctor != null
                    ? $"Dr. {p.Visit.Appointment.DoctorSchedule.Doctor.Name}"
                    : string.Empty);

            return new PrescriptionResponseDto
            {
                Id = p.Id,
                VisitId = p.VisitId,
                PatientName = patientName,
                DoctorName = doctorName,
                Date = p.Date,
                Notes = p.Notes,
                TotalAmount = items.Sum(i => i.TotalPrice),
                
                Items = items
                
            };
        }
    }
}