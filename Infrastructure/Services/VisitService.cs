using Application.DTOs.Common;
using Application.DTOs.LabTechnician;
using Application.DTOs.Pharmacist;
using Application.DTOs.Radiology;
using Application.DTOs.Visit;
using Application.Interfaces;
using Application.Interfaces.Services;
using Domain.Common;
using Domain.Entities;
using Infrastructure.Data;
using Infrastructure.Hubs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;

namespace Application.Services
{
    public class VisitService : IVisitService
    {
        private readonly ApplicationDbContext _context;
        private readonly IDocumentService _documentService;
        private readonly IHubContext<QueueHub> _hubContext;

        public VisitService(ApplicationDbContext context, IDocumentService documentService, IHubContext<QueueHub> hubContext)
        {
            _context = context;
            _documentService = documentService;

            _hubContext = hubContext;
        }
        public async Task<ApiResponse<int>> CreateVisitAsync(int Id)
        {
            var appointment = await _context.Appointments
                .Include(a => a.Patient)
                .ThenInclude(p => p.User) 
                .Include(a => a.DoctorSchedule)
                    .ThenInclude(ds => ds.Doctor) 
                .FirstOrDefaultAsync(a => a.Id == Id);

            if (appointment == null)
                return new ApiResponse<int>("Appointment not found.", 404);

            var existingVisit = await _context.Visits.AnyAsync(v => v.AppointmentId == Id);
            if (existingVisit)
                return new ApiResponse<int>("A visit for this appointment already exists.", 400);

            string patientName = appointment.Patient?.User.FullName ?? "Unknown Patient";

            string doctorName = appointment.DoctorSchedule?.Doctor?.Name ?? "Dr. Unknown";
            

            var visit = new Visit
            {
                AppointmentId = Id,
                PatientId = appointment.PatientId,
                PatientName = patientName,
                DoctorName = doctorName,
                VisitDate = DateTime.UtcNow
            };

            appointment.Status = Domain.Enums.AppointmentStatus.pending;

            _context.Visits.Add(visit);
            await _context.SaveChangesAsync();

            return new ApiResponse<int>(visit.Id, "Visit created successfully from appointment.", 201);
        }

        public async Task<ApiResponse<int>> GetVisitIdByAppointmentIdAsync(int appointmentId)
        {
            var visit = await _context.Visits
                .AsNoTracking()
                .FirstOrDefaultAsync(v => v.AppointmentId == appointmentId);

            if (visit == null)
            {
                return new ApiResponse<int>(default, "No visit found for this appointment ID.", 404, false);
            }

            return new ApiResponse<int>(visit.Id, "Visit ID retrieved successfully.", 200, true);
        }

        public async Task<ApiResponse<bool>> UpdateVisitDiagnosisAsync(int visitId, string diagnosis)
        {
            var visit = await _context.Visits.FindAsync(visitId);
            if (visit == null)
                return new ApiResponse<bool>(false, "Visit not found.", 404, false);

            visit.Diagnosis = diagnosis?.Trim() ?? string.Empty;

            _context.Visits.Update(visit);
            await _context.SaveChangesAsync();

            return new ApiResponse<bool>(true, "Visit diagnosis updated successfully.", 200);
        }

        public async Task<ApiResponse<bool>> UpdateVisitPrescriptionImageAsync(int visitId, IFormFile imageFile)
        {
            var visit = await _context.Visits.FindAsync(visitId);
            if (visit == null)
                return new ApiResponse<bool>(false, "Visit not found.", 404, false);

            if (imageFile == null || imageFile.Length == 0)
                return new ApiResponse<bool>(false, "No image file provided.", 400, false);

            if (!string.IsNullOrEmpty(visit.PrescriptionImageUrl))
            {
                _documentService.DeleteFile(visit.PrescriptionImageUrl, "Prescriptions");
            }

            string savedFileName = await _documentService.UploadAsync(imageFile, "Prescriptions");
            visit.PrescriptionImageUrl = savedFileName;

            _context.Visits.Update(visit);
            await _context.SaveChangesAsync();

            return new ApiResponse<bool>(true, "Prescription image updated successfully.", 200);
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

        public async Task<ApiResponse<int>> AddRadiologyRequestAsync(int visitId, DTOs.Radiology.CreateRadiologyRequestDto dto)
        {
            var visit = await _context.Visits
                .Include(v => v.Patient)
                    .ThenInclude(p => p.User)
                .FirstOrDefaultAsync(v => v.Id == visitId);

            if (visit == null)
                return new ApiResponse<int>("Visit not found.", 404);

            var test = await _context.RadiologyTests.FindAsync(dto.RadiologyTestId);
            if (test == null)
                return new ApiResponse<int>("Radiology test not found.", 404);
            var request = new RadiologyRequest
            {
                VisitId = visitId,
                RadiologyTestId = dto.RadiologyTestId,
                NotesFromDoctor = dto.NotesFromDoctor,
                Status = Domain.Enums.RadiologyRequestStatus.Pending,
                Price = test.Price
            };

            _context.RadiologyRequests.Add(request);
            await _context.SaveChangesAsync();
            if (visit.Patient?.User != null)
            {
                string message = $"قام الطبيب بطلب أشعة جديدة لك ({test.Name ?? "أشعة"}). يمكنك متابعتها من قسم الأشعة.";
                await CreateNotificationAsync(visit.Patient.User.Id, message);
            }
            return new ApiResponse<int>(request.Id, "Radiology request added successfully.", 201);
        }

        public async Task<ApiResponse<bool>> DeleteRadiologyRequestAsync(int requestId)
        {
            var request = await _context.RadiologyRequests.FindAsync(requestId);
            if (request == null)
                return new ApiResponse<bool>("Radiology request not found.", 404);
            if (request.Status == Domain.Enums.RadiologyRequestStatus.Completed)
            {
                return new ApiResponse<bool>(false, "Cannot delete a completed radiology request.", 400);
            }
            _context.RadiologyRequests.Remove(request);
            await _context.SaveChangesAsync();

            return new ApiResponse<bool>(true, "Radiology request deleted successfully.", 200);
        }

        public async Task<ApiResponse<int>> AddLabRequestAsync(int visitId, CreateLabRequestDto dto)
        {
            var visit = await _context.Visits
         .Include(v => v.Patient)
             .ThenInclude(p => p.User)
         .FirstOrDefaultAsync(v => v.Id == visitId);

            if (visit == null)
                return new ApiResponse<int>("Visit not found.", 404);
            var test = await _context.LabTest.FindAsync(dto.LabTestId);
            if (test == null)
                return new ApiResponse<int>("Lab test not found.", 404);

            var request = new LabRequest
            {
                VisitId = visitId,
                LabTestId = dto.LabTestId,
                NotesFromDoctor = dto.NotesFromDoctor,
                Status = Domain.Enums.LabRequestStatus.Pending,
                Price = test.Price
            };

            _context.LabRequest.Add(request);
            await _context.SaveChangesAsync();
            if (visit.Patient?.User != null)
            {
                string message = $"قام الطبيب بطلب تحليل جديد لك ({test.Name ?? "مختبر"}). يمكنك متابعته من قسم التحاليل.";
                await CreateNotificationAsync(visit.Patient.User.Id, message);
            }
            return new ApiResponse<int>(request.Id, "Lab request added successfully.", 201);
        }

        public async Task<ApiResponse<bool>> DeleteLabRequestAsync(int requestId)
        {
            var request = await _context.LabRequest.FindAsync(requestId);
            if (request == null)
                return new ApiResponse<bool>("Lab request not found.", 404);
            
            if (request.Status == Domain.Enums.LabRequestStatus.Completed)
            {
                return new ApiResponse<bool>(false, "Cannot delete a completed lab request.", 400);
            }
            _context.LabRequest.Remove(request);
            await _context.SaveChangesAsync();

            return new ApiResponse<bool>(true, "Lab request deleted successfully.", 200);
        }

        public async Task<ApiResponse<int>> CreatePrescriptionForVisitAsync(int visitId, CreateVisitPrescriptionDto dto)
        {
            var visit = await _context.Visits
                      .Include(v => v.Prescription)
                        .Include(v => v.Patient)
                        .ThenInclude(p => p.User)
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
            if (visit.Patient?.User != null)
            {
                string message = "قام الطبيب بكتابة روشتة جديدة لك. يمكنك الاطلاع عليها والأدوية المطلوبة الآن.";
                await CreateNotificationAsync(visit.Patient.User.Id, message);
            }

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

        public async Task<ApiResponse<Pagination<PharmacistVisitResponseDto>>> GetVisitsForPharmacistAsync(PaginationParams param, bool? isDispensed)
        {
            var query = _context.Visits
                .Include(v => v.Prescription)
                    .ThenInclude(p => p.PrescriptionItems)
                        .ThenInclude(pi => pi.Medicine)
                .Where(v => v.Prescription != null || !string.IsNullOrEmpty(v.PrescriptionImageUrl))
                .AsNoTracking();

            if (!string.IsNullOrEmpty(param.SearchTerm))
            {
                var term = param.SearchTerm.Trim().ToLower();
                query = query.Where(v => v.PatientName.ToLower().Contains(term) ||
                                         v.DoctorName.ToLower().Contains(term));
            }

            // إضافة فلتر الـ isDispensed المرتبط بالروشتة فقط
            if (isDispensed.HasValue)
            {
                if (isDispensed.Value == true)
                {
                    // لو عايز المصروفة: لازم يكون عنده روشتة و IsDispensed بـ true
                    query = query.Where(v => v.Prescription != null && v.Prescription.IsDispensed == true);
                }
                else
                {
                    // لو عايز غير المصروفة: تشمل اللي عنده روشتة غير مصروفة (false) 
                    // أو اللي عنده صورة روشتة بس (Prescription == null) لأنها تعتبر لم تُصرف بعد أو تحت المراجعة
                    query = query.Where(v => (v.Prescription != null && v.Prescription.IsDispensed == false) ||
                                             (v.Prescription == null && !string.IsNullOrEmpty(v.PrescriptionImageUrl)));
                }
            }

            var totalCount = await query.CountAsync();

            var visits = await query
                .OrderByDescending(v => v.VisitDate)
                .Skip((param.PageIndex - 1) * param.PageSize)
                .Take(param.PageSize)
                .ToListAsync();

            var data = visits.Select(v => new PharmacistVisitResponseDto
            {
                VisitId = v.Id,
                VisitDate = v.VisitDate,
                PatientName = v.PatientName,
                DoctorName = v.DoctorName,
                PrescriptionImageUrl = v.PrescriptionImageUrl,
                Prescription = v.Prescription != null ? new PrescriptionDetailsForPharmacistDto
                {
                    Id = v.Prescription.Id,
                    Date = v.Prescription.Date,
                    Notes = v.Prescription.Notes,
                    IsDispensed = v.Prescription.IsDispensed, // تأكد من إضافتها للـ Dto لو محتاجها تظهر
                    DispensedAt = v.Prescription.DispensedAt,
                    Items = v.Prescription.PrescriptionItems.Select(pi => new PharmacistPrescriptionItemDto
                    {
                        Id = pi.Id,
                        MedicineName = pi.Medicine?.Name ?? string.Empty,
                        Dosage = pi.Dosage.ToString(),
                        Frequency = pi.Frequency.ToString(),
                        Duration = pi.Duration.ToString(),
                        Instruction = pi.Instruction.ToString(),
                        Quantity = pi.Quantity
                    }).ToList()
                } : null
            }).ToList();

            var paginationData = new Pagination<PharmacistVisitResponseDto>(
                param.PageIndex, param.PageSize, totalCount, data);

            return new ApiResponse<Pagination<PharmacistVisitResponseDto>>(paginationData, "Prescriptions for pharmacist retrieved successfully.", 200);
        }










        private async Task CreateNotificationAsync(string userId, string message)
        {
            if (string.IsNullOrEmpty(userId)) return;

            var notification = new Notification
            {
                UserId = userId,
                Message = message,
                CreatedAt = DateTime.UtcNow,
                IsRead = false
            };

            await _context.Notifications.AddAsync(notification);
            await _hubContext.Clients.Group($"user_{userId}")
        .SendAsync("ReceiveNotification", notification);
        }



        public async Task<ApiResponse<Pagination<RadiologistVisitResponseDto>>> GetVisitsForRadiologistAsync(PaginationParams param)
        {
            // بنفلتر الزيارات اللي فيها طلبات أشعة فقط
            var query = _context.Visits
                .Include(v => v.RadiologyRequests)
                    .ThenInclude(r => r.RadiologyTest)
                .Where(v => v.RadiologyRequests.Any())
                .AsNoTracking();

            if (!string.IsNullOrEmpty(param.SearchTerm))
            {
                var term = param.SearchTerm.Trim().ToLower();
                query = query.Where(v => v.PatientName.ToLower().Contains(term) ||
                                         v.DoctorName.ToLower().Contains(term));
            }

            var totalCount = await query.CountAsync();

            var visits = await query
                .OrderByDescending(v => v.VisitDate)
                .Skip((param.PageIndex - 1) * param.PageSize)
                .Take(param.PageSize)
                .ToListAsync();

            var data = visits.Select(v => new RadiologistVisitResponseDto
            {
                VisitId = v.Id,
                VisitDate = v.VisitDate,
                PatientName = v.PatientName,
                DoctorName = v.DoctorName,
                RadiologyRequests = v.RadiologyRequests.Select(r => new RadiologistRequestItemDto
                {
                    RequestId = r.Id,
                    TestName = r.RadiologyTest?.Name ?? string.Empty,
                    ScanType = r.RadiologyTest?.ScanType ?? string.Empty,
                    NotesFromDoctor = r.NotesFromDoctor,
                    Status = r.Status.ToString(),
                    ReportText = r.ReportText,
                    ImageUrl = r.ImageUrl
                }).ToList()
            }).ToList();

            var paginationData = new Pagination<RadiologistVisitResponseDto>(
                param.PageIndex, param.PageSize, totalCount, data);

            return new ApiResponse<Pagination<RadiologistVisitResponseDto>>(paginationData, "Radiology requests retrieved successfully.", 200);
        }
        public async Task<ApiResponse<Pagination<LabTechVisitResponseDto>>> GetVisitsForLabTechnicianAsync(PaginationParams param)
        {
            // بنفلتر الزيارات اللي فيها طلبات تحاليل فقط
            var query = _context.Visits
                .Include(v => v.LabRequests)
                    .ThenInclude(l => l.LabTest)
                .Where(v => v.LabRequests.Any())
                .AsNoTracking();

            if (!string.IsNullOrEmpty(param.SearchTerm))
            {
                var term = param.SearchTerm.Trim().ToLower();
                query = query.Where(v => v.PatientName.ToLower().Contains(term) ||
                                         v.DoctorName.ToLower().Contains(term));
            }

            var totalCount = await query.CountAsync();

            var visits = await query
                .OrderByDescending(v => v.VisitDate)
                .Skip((param.PageIndex - 1) * param.PageSize)
                .Take(param.PageSize)
                .ToListAsync();

            var data = visits.Select(v => new LabTechVisitResponseDto
            {
                VisitId = v.Id,
                VisitDate = v.VisitDate,
                PatientName = v.PatientName,
                DoctorName = v.DoctorName,
                LabRequests = v.LabRequests.Select(l => new LabTechRequestItemDto
                {
                    RequestId = l.Id,
                    TestName = l.LabTest?.Name ?? string.Empty,
                    SampleType = l.LabTest?.SampleType ?? string.Empty,
                    NotesFromDoctor = l.NotesFromDoctor,
                    Status = l.Status.ToString(),
                    ResultText = l.ResultText,
                    AttachmentUrl = l.AttachmentUrl
                }).ToList()
            }).ToList();

            var paginationData = new Pagination<LabTechVisitResponseDto>(
                param.PageIndex, param.PageSize, totalCount, data);

            return new ApiResponse<Pagination<LabTechVisitResponseDto>>(paginationData, "Lab requests retrieved successfully.", 200);
        }

        public async Task<ApiResponse<Pagination<ComprehensiveVisitResponseDto>>> GetComprehensiveVisitsAsync(ComprehensiveFilterParams param)
        {
            var query = _context.Visits
                .Include(v => v.Prescription)
                    .ThenInclude(p => p.PrescriptionItems)
                        .ThenInclude(pi => pi.Medicine)
                .Include(v => v.RadiologyRequests)
                    .ThenInclude(r => r.RadiologyTest)
                .Include(v => v.LabRequests)
                    .ThenInclude(l => l.LabTest)
                .AsNoTracking();

            // 1. الفلترة بالبحث النصي (اسم المريض أو اسم الدكتور أو التشخيص)
            if (!string.IsNullOrEmpty(param.SearchTerm))
            {
                var term = param.SearchTerm.Trim().ToLower();
                query = query.Where(v => v.PatientName.ToLower().Contains(term) ||
                                         v.DoctorName.ToLower().Contains(term) ||
                                         v.Diagnosis.ToLower().Contains(term));
            }

            // 2. الفلترة بنطاق التاريخ (من تاريخ ... إلى تاريخ ...)
            if (param.FromDate.HasValue)
            {
                query = query.Where(v => v.VisitDate >= param.FromDate.Value);
            }
            if (param.ToDate.HasValue)
            {
                query = query.Where(v => v.VisitDate <= param.ToDate.Value);
            }

            // 3. فلاتر الأقسام (تحديد هل الزيارة لازم يكون فيها روشتة، أشعة، أو تحاليل)
            if (param.HasPrescription.HasValue)
            {
                if (param.HasPrescription.Value)
                    query = query.Where(v => v.Prescription != null || !string.IsNullOrEmpty(v.PrescriptionImageUrl));
                else
                    query = query.Where(v => v.Prescription == null && string.IsNullOrEmpty(v.PrescriptionImageUrl));
            }

            if (param.HasRadiology.HasValue)
            {
                if (param.HasRadiology.Value)
                    query = query.Where(v => v.RadiologyRequests.Any());
                else
                    query = query.Where(v => !v.RadiologyRequests.Any());
            }

            if (param.HasLab.HasValue)
            {
                if (param.HasLab.Value)
                    query = query.Where(v => v.LabRequests.Any());
                else
                    query = query.Where(v => !v.LabRequests.Any());
            }

            var totalCount = await query.CountAsync();

            var visits = await query
                .OrderByDescending(v => v.VisitDate)
                .Skip((param.PageIndex - 1) * param.PageSize)
                .Take(param.PageSize)
                .ToListAsync();

            // Mapping إلى الـ DTO الشامل
            var data = visits.Select(v => new ComprehensiveVisitResponseDto
            {
                VisitId = v.Id,
                AppointmentId = v.AppointmentId,
                VisitDate = v.VisitDate,
                PatientName = v.PatientName,
                DoctorName = v.DoctorName,
                Diagnosis = v.Diagnosis,
                PrescriptionImageUrl = v.PrescriptionImageUrl,
                Prescription = v.Prescription != null ? new ComprehensivePrescriptionDto
                {
                    Id = v.Prescription.Id,
                    Date = v.Prescription.Date,
                    Notes = v.Prescription.Notes,
                    TotalAmount = v.Prescription.PrescriptionItems.Sum(pi => (pi.Medicine?.PharmacyInventory?.UnitPrice ?? 0) * pi.Quantity),
                    Items = v.Prescription.PrescriptionItems.Select(pi => new ComprehensivePrescriptionItemDto
                    {
                        Id = pi.Id,
                        MedicineName = pi.Medicine?.Name ?? string.Empty,
                        Dosage = pi.Dosage.ToString(),
                        Frequency = pi.Frequency.ToString(),
                        Duration = pi.Duration.ToString(),
                        Instruction = pi.Instruction.ToString(),
                        Quantity = pi.Quantity
                    }).ToList()
                } : null,
                RadiologyRequests = v.RadiologyRequests.Select(r => new ComprehensiveRadiologyDto
                {
                    RequestId = r.Id,
                    TestName = r.RadiologyTest?.Name ?? string.Empty,
                    ScanType = r.RadiologyTest?.ScanType ?? string.Empty,
                    NotesFromDoctor = r.NotesFromDoctor,
                    Status = r.Status.ToString(),
                    ReportText = r.ReportText,
                    ImageUrl = r.ImageUrl
                }).ToList(),
                LabRequests = v.LabRequests.Select(l => new ComprehensiveLabDto
                {
                    RequestId = l.Id,
                    TestName = l.LabTest?.Name ?? string.Empty,
                    SampleType = l.LabTest?.SampleType ?? string.Empty,
                    NotesFromDoctor = l.NotesFromDoctor,
                    Status = l.Status.ToString(),
                    ResultText = l.ResultText,
                    AttachmentUrl = l.AttachmentUrl
                }).ToList()
            }).ToList();

            var paginationData = new Pagination<ComprehensiveVisitResponseDto>(
                param.PageIndex, param.PageSize, totalCount, data);

            return new ApiResponse<Pagination<ComprehensiveVisitResponseDto>>(paginationData, "Comprehensive visits retrieved successfully.", 200);
        }
    }
}