using Application.DTOs.Common;
using Application.DTOs.Visit;
using Application.Interfaces;
using Application.Interfaces.Services;
using Domain.Common;
using Domain.Entities;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Application.Services
{
    public class VisitService : IVisitService
    {
        private readonly ApplicationDbContext _context;
        private readonly IDocumentService _documentService;

        public VisitService(ApplicationDbContext context, IDocumentService documentService)
        {
            _context = context;
            _documentService = documentService;
        }
        public async Task<ApiResponse<int>> CreateVisitAsync(CreateVisitDto dto)
        {
            var appointment = await _context.Appointments
                .Include(a => a.Patient)
                .ThenInclude(p => p.User) 
                .Include(a => a.DoctorSchedule)
                    .ThenInclude(ds => ds.Doctor) 
                .FirstOrDefaultAsync(a => a.Id == dto.AppointmentId);

            if (appointment == null)
                return new ApiResponse<int>("Appointment not found.", 404);

            var existingVisit = await _context.Visits.AnyAsync(v => v.AppointmentId == dto.AppointmentId);
            if (existingVisit)
                return new ApiResponse<int>("A visit for this appointment already exists.", 400);

            string patientName = appointment.Patient?.User.FullName ?? "Unknown Patient";

            string doctorName = appointment.DoctorSchedule?.Doctor?.Name ?? "Dr. Unknown";
            string? savedImageUrl = null;

            if (dto.PrescriptionImageFile != null)
            {
                savedImageUrl = await _documentService.UploadAsync(dto.PrescriptionImageFile, "Prescriptions");
            }

            var visit = new Visit
            {
                AppointmentId = dto.AppointmentId,
                PatientName = patientName,
                DoctorName = doctorName,
                Diagnosis = dto.Diagnosis,
                PrescriptionImageUrl = savedImageUrl,
                VisitDate = DateTime.UtcNow
            };

            appointment.Status = Domain.Enums.AppointmentStatus.Completed;

            _context.Visits.Add(visit);
            await _context.SaveChangesAsync();

            return new ApiResponse<int>(visit.Id, "Visit created successfully from appointment.", 201);
        }

        public async Task<ApiResponse<bool>> UpdateVisitAsync(int visitId, UpdateVisitDto dto)
        {
            var visit = await _context.Visits.FindAsync(visitId);
            if (visit == null)
                return new ApiResponse<bool>(false, "Visit not found.", 404, false);

            visit.Diagnosis = dto.Diagnosis;

            if (dto.PrescriptionImageFile != null)
            {
                if (!string.IsNullOrEmpty(visit.PrescriptionImageUrl))
                {
                    _documentService.DeleteFile(visit.PrescriptionImageUrl, "Prescriptions");
                }

                string savedFileName = await _documentService.UploadAsync(dto.PrescriptionImageFile, "Prescriptions");
                visit.PrescriptionImageUrl = savedFileName;
            }

            _context.Visits.Update(visit);
            await _context.SaveChangesAsync();

            return new ApiResponse<bool>(true, "Visit updated successfully.", 200);
        }
        public async Task<ApiResponse<VisitDetailsDto>> GetVisitDetailsAsync(int visitId)
        {
            var visit = await _context.Visits
                .Include(v => v.Appointment)
                .Include(v => v.RadiologyRequests).ThenInclude(r => r.RadiologyTest)
                .Include(v => v.LabRequests).ThenInclude(l => l.LabTest)
                .Include(v => v.Prescription).ThenInclude(p => p.PrescriptionItems).ThenInclude(pi => pi.Medicine)
                .AsNoTracking()
                .FirstOrDefaultAsync(v => v.Id == visitId);

            if (visit == null)
                return new ApiResponse<VisitDetailsDto>("Visit not found.", 404);

            var visitDto = new VisitDetailsDto
            {

                Id = visit.Id,
                AppointmentId = visit.AppointmentId,
                PatientName = visit.PatientName,
                DoctorName = visit.DoctorName,
                Diagnosis = visit.Diagnosis,
                PrescriptionImageUrl=visit.PrescriptionImageUrl,
                VisitDate = visit.VisitDate,

                RadiologyRequests = visit.RadiologyRequests.Select(r => new RadiologyRequestDto
                {
                    Id = r.Id,
                    TestName = r.RadiologyTest?.Name ?? string.Empty,
                    TestCode = r.RadiologyTest?.Code ?? string.Empty,
                    NotesFromDoctor = r.NotesFromDoctor,
                    Status = r.Status.ToString(),
                    ReportText = r.ReportText,
                    ImageUrl = r.ImageUrl
                }).ToList(),

                LabRequests = visit.LabRequests.Select(l => new LabRequestDto
                {
                    Id = l.Id,
                    TestName = l.LabTest?.Name ?? string.Empty,
                    TestCode = l.LabTest?.Code ?? string.Empty,
                    NotesFromDoctor = l.NotesFromDoctor,
                    Status = l.Status.ToString(),
                    ResultText = l.ResultText,
                    AttachmentUrl = l.AttachmentUrl
                }).ToList(),

                Prescription = visit.Prescription == null ? null : new PrescriptionDetailsDto
                {

                    Id = visit.Prescription.Id,
                    Date = visit.Prescription.Date,
                    Notes = visit.Prescription.Notes,
                    Items = visit.Prescription.PrescriptionItems.Select(pi => new PrescriptionItemDto
                    {
                        Id = pi.Id,
                        MedicineName = pi.Medicine?.Name ?? string.Empty,
                        Dosage = pi.Dosage.ToString(),
                        Frequency = pi.Frequency.ToString(),
                        Duration = pi.Duration.ToString(),
                        Instruction = pi.Instruction.ToString(),
                        Quantity = pi.Quantity
                    }).ToList()
                }
            };

            return new ApiResponse<VisitDetailsDto>(visitDto, "Visit details retrieved successfully.", 200);
        }

        // --- إدارة الأشعة ---
        public async Task<ApiResponse<int>> AddRadiologyRequestAsync(int visitId, CreateRadiologyRequestDto dto)
        {
            var visitExists = await _context.Visits.AnyAsync(v => v.Id == visitId);
            if (!visitExists)
                return new ApiResponse<int>("Visit not found.", 404);

            var testExists = await _context.RadiologyTests.AnyAsync(t => t.Id == dto.RadiologyTestId);
            if (!testExists)
                return new ApiResponse<int>("Radiology test not found.", 404);

            var request = new RadiologyRequest
            {
                VisitId = visitId,
                RadiologyTestId = dto.RadiologyTestId,
                NotesFromDoctor = dto.NotesFromDoctor,
                Status = Domain.Enums.RadiologyRequestStatus.Pending
            };

            _context.RadiologyRequests.Add(request);
            await _context.SaveChangesAsync();

            return new ApiResponse<int>(request.Id, "Radiology request added successfully.", 201);
        }

        public async Task<ApiResponse<bool>> DeleteRadiologyRequestAsync(int requestId)
        {
            var request = await _context.RadiologyRequests.FindAsync(requestId);
            if (request == null)
                return new ApiResponse<bool>("Radiology request not found.", 404);

            _context.RadiologyRequests.Remove(request);
            await _context.SaveChangesAsync();

            return new ApiResponse<bool>(true, "Radiology request deleted successfully.", 200);
        }

        // --- إدارة التحاليل ---
        public async Task<ApiResponse<int>> AddLabRequestAsync(int visitId, CreateLabRequestDto dto)
        {
            var visitExists = await _context.Visits.AnyAsync(v => v.Id == visitId);
            if (!visitExists)
                return new ApiResponse<int>("Visit not found.", 404);

            var testExists = await _context.LabTest.AnyAsync(t => t.Id == dto.LabTestId);
            if (!testExists)
                return new ApiResponse<int>("Lab test not found.", 404);

            var request = new LabRequest
            {
                VisitId = visitId,
                LabTestId = dto.LabTestId,
                NotesFromDoctor = dto.NotesFromDoctor,
                Status = Domain.Enums.LabRequestStatus.Pending
            };

            _context.LabRequest.Add(request);
            await _context.SaveChangesAsync();

            return new ApiResponse<int>(request.Id, "Lab request added successfully.", 201);
        }

        public async Task<ApiResponse<bool>> DeleteLabRequestAsync(int requestId)
        {
            var request = await _context.LabRequest.FindAsync(requestId);
            if (request == null)
                return new ApiResponse<bool>("Lab request not found.", 404);

            _context.LabRequest.Remove(request);
            await _context.SaveChangesAsync();

            return new ApiResponse<bool>(true, "Lab request deleted successfully.", 200);
        }

        public async Task<ApiResponse<int>> CreatePrescriptionForVisitAsync(int visitId, CreateVisitPrescriptionDto dto)
        {
            var visit = await _context.Visits
                .Include(v => v.Prescription)
                .FirstOrDefaultAsync(v => v.Id == visitId);

            if (visit == null)
                return new ApiResponse<int>("Visit not found.", 404);

            if (visit.Prescription != null)
                return new ApiResponse<int>("This visit already has a prescription.", 400);

            

            var prescription = new Prescription
            {
                VisitId = visitId,
                Notes = dto.Notes, 
                Date = DateTime.UtcNow,
                PrescriptionItems = dto.Items.Select(i => new PrescriptionItem
                {
                    MedicineId = i.MedicineId,
                    Dosage = i.Dosage,
                    Frequency = i.Frequency,
                    Duration = i.Duration,
                    Instruction = i.Instruction,
                    Quantity = i.Quantity
                }).ToList()
            };

            _context.Prescriptions.Add(prescription);
            await _context.SaveChangesAsync();

            return new ApiResponse<int>(prescription.Id, "Prescription created successfully for the visit.", 201);
        }
        public async Task<ApiResponse<bool>> DeletePrescriptionAsync(int prescriptionId)
        {
            var prescription = await _context.Prescriptions
                .Include(p => p.PrescriptionItems)
                .FirstOrDefaultAsync(p => p.Id == prescriptionId);

            if (prescription == null)
                return new ApiResponse<bool>(false, "Prescription not found.", 404, false);

            
            _context.PrescriptionItems.RemoveRange(prescription.PrescriptionItems);
            _context.Prescriptions.Remove(prescription);
            await _context.SaveChangesAsync();

            
            return new ApiResponse<bool>(true, "Prescription deleted successfully.", 200);
        }
    }
}