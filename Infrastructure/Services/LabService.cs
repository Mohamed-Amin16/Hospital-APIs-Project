using Application.DTOs.Common;
using Application.DTOs.Lab;
using Application.DTOs.LabTechnician;
using Application.Interfaces;
using Domain.Common;
using Domain.Entities;
using Domain.Enums;
using Infrastructure.Data;
using Infrastructure.Hubs;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Services
{
    public class LabService : ILabService
    {
        private readonly ApplicationDbContext _context;
        private readonly IDocumentService _documentService;

        private readonly UserManager<User> _userManager;
        private readonly IHubContext<QueueHub> _hubContext;
        private readonly IEmailSservicee _emailService;
        public LabService(ApplicationDbContext context, IDocumentService documentService, UserManager<User> UserManager
          , IHubContext<QueueHub> hubContext, IEmailSservicee emailService)
        {
            _context = context;
            _documentService = documentService;
            _userManager = UserManager;
            _emailService = emailService;
            _hubContext = hubContext;
        }

        public async Task<ApiResponse<LabTestDto>> CreateTestAsync(CreateLabTestDto dto)
        {
            var test = new LabTest
            {
                Code = dto.Code,
                Name = dto.Name,
                SampleType = dto.SampleType,
                Price = dto.Price,
                Description = dto.Description,
                IsActive = true
            };

            _context.LabTest.Add(test);
            await _context.SaveChangesAsync();

            var result = new LabTestDto
            {
                Id = test.Id,
                Code = test.Code,
                Name = test.Name,
                SampleType = test.SampleType,
                Price = test.Price,
                Description = test.Description,
                IsActive = test.IsActive
            };

            return new ApiResponse<LabTestDto>(result, "Lab test created successfully.", 201);
        }

        public async Task<ApiResponse<Pagination<LabTestDto>>> GetAllActiveTestsAsync(PaginationParams param, string? search = null)
        {
            var query = _context.LabTest.Where(t => t.IsActive).AsQueryable();

            if (!string.IsNullOrWhiteSpace(param.SearchTerm))
            {
                var searchTrimmed = param.SearchTerm.Trim();
                query = query.Where(t => t.Name.Contains(searchTrimmed) || t.Code.Contains(searchTrimmed));
            }

            // 1. حساب العدد الإجمالي لاختبارات المعمل النشطة المطابقة للبحث
            var totalCount = await query.CountAsync();

            // 2. تطبيق الترتيب، الـ Skip، والـ Take ثم الـ Select
            var tests = await query
                .OrderBy(t => t.Name) // ترتيب أبجدي أو حسب رغبتك
                .Skip((param.PageIndex - 1) * param.PageSize)
                .Take(param.PageSize)
                .Select(t => new LabTestDto
                {
                    Id = t.Id,
                    Code = t.Code,
                    Name = t.Name,
                    SampleType = t.SampleType,
                    Price = t.Price,
                    Description = t.Description,
                    IsActive = t.IsActive
                })
                .ToListAsync();

            // 3. تغليف النتائج في كلاس الـ Pagination
            var paginationData = new Pagination<LabTestDto>(
                param.PageIndex, param.PageSize, totalCount, tests);

            return new ApiResponse<Pagination<LabTestDto>>(paginationData, "Active lab tests retrieved successfully.", 200);
        }
        public async Task<ApiResponse<LabTestDto>> GetTestByIdAsync(int id)
        {
            var test = await _context.LabTest
                .Where(t => t.Id == id)
                .Select(t => new LabTestDto
                {
                    Id = t.Id,
                    Code = t.Code,
                    Name = t.Name,
                    SampleType = t.SampleType,
                    Price = t.Price,
                    Description = t.Description,
                    IsActive = t.IsActive
                })
                .FirstOrDefaultAsync();

            if (test == null)
            {
                return new ApiResponse<LabTestDto>("Lab test not found.", 404, false);
            }

            return new ApiResponse<LabTestDto>(test, "Lab test details retrieved successfully.", 200);
        }

        public async Task<ApiResponse<LabTestDto>> UpdateTestAsync(int id, UpdateLabTestDto dto)
        {
            var test = await _context.LabTest.FindAsync(id);
            if (test == null)
            {
                return new ApiResponse<LabTestDto>(null, "Lab test not found.", 404, false);
            }

            test.Code = dto.Code.Trim();
            test.Name = dto.Name.Trim();
            test.SampleType = dto.SampleType.Trim();
            test.Price = dto.Price;
            test.Description = dto.Description;

            _context.LabTest.Update(test);
            await _context.SaveChangesAsync();

            var result = new LabTestDto
            {
                Id = test.Id,
                Code = test.Code,
                Name = test.Name,
                SampleType = test.SampleType,
                Price = test.Price,
                Description = test.Description,
                IsActive = test.IsActive
            };

            return new ApiResponse<LabTestDto>(result, "Lab test updated successfully.", 200);
        }

        public async Task<ApiResponse<bool>> DeleteTestAsync(int id)
        {
            var test = await _context.LabTest.FindAsync(id);
            if (test == null)
            {
                return new ApiResponse<bool>(false, "Lab test not found.", 404, false);
            }

            bool hasRelatedRequests = await _context.LabRequest.AnyAsync(r => r.LabTestId == id);

            if (hasRelatedRequests)
            {
                test.IsActive = false;
                _context.LabTest.Update(test);
                await _context.SaveChangesAsync();

                return new ApiResponse<bool>(true, "Lab test is linked to existing requests. It has been deactivated instead of deleted.", 200);
            }

            _context.LabTest.Remove(test);
            await _context.SaveChangesAsync();

            return new ApiResponse<bool>(true, "Lab test deleted successfully.", 200);
        }

        public async Task<ApiResponse<bool>> RequestTestAsync(CreateLabRequestDto dto)
        {
            var visitExists = await _context.Visits.AnyAsync(v => v.Id == dto.VisitId);
            if (!visitExists)
            {
                return new ApiResponse<bool>(false, "Visit not found.", 404, false);
            }

            var testExists = await _context.LabTest.AnyAsync(t => t.Id == dto.LabTestId && t.IsActive);
            if (!testExists)
            {
                return new ApiResponse<bool>(false, "Lab test not found or inactive.", 404, false);
            }

            var labRequest = new LabRequest
            {
                VisitId = dto.VisitId,
                LabTestId = dto.LabTestId,
                NotesFromDoctor = dto.NotesFromDoctor,
                Status = LabRequestStatus.Pending
            };

            _context.LabRequest.Add(labRequest);
            await _context.SaveChangesAsync();

            return new ApiResponse<bool>(true, "Lab request created successfully.", 201);
        }

        public async Task<ApiResponse<Pagination<PendingLabRequestDto>>> GetRequestsAsync(PaginationParams param, LabRequestStatus? status = null, string? search = null)
        {
            var query = _context.LabRequest.AsQueryable();

            if (status.HasValue)
            {
                query = query.Where(r => r.Status == status.Value);
            }

            if (!string.IsNullOrWhiteSpace(param.SearchTerm))
            {
                var searchTrimmed = param.SearchTerm.Trim();
                query = query.Where(r => r.Visit.PatientName.Contains(searchTrimmed)
                                      || r.Visit.DoctorName.Contains(searchTrimmed));
            }

            // 1. حساب العدد الإجمالي للطلبات المطابقة قبل الباجنيشن
            var totalCount = await query.CountAsync();

            // 2. تطبيق الترتيب، الـ Skip، والـ Take ثم الـ Select
            var requests = await query
                .OrderByDescending(r => r.Visit.VisitDate)
                .Skip((param.PageIndex - 1) * param.PageSize)
                .Take(param.PageSize)
                .Select(r => new PendingLabRequestDto
                {
                    RequestId = r.Id,
                    VisitId = r.VisitId,
                    PatientName = r.Visit.PatientName,
                    DoctorName = r.Visit.DoctorName,
                    TestName = r.LabTest.Name,
                    SampleType = r.LabTest.SampleType,
                    NotesFromDoctor = r.NotesFromDoctor,
                    Status = r.Status.ToString(),
                    RequestedAt = r.Visit.VisitDate,
                    ResultText = r.ResultText ?? string.Empty,
                    AttachmentUrl = r.AttachmentUrl ?? string.Empty
                })
                .ToListAsync();

            // 3. تغليف النتائج داخل كلاس الـ Pagination
            var paginationData = new Pagination<PendingLabRequestDto>(
                param.PageIndex, param.PageSize, totalCount, requests);

            return new ApiResponse<Pagination<PendingLabRequestDto>>(paginationData, "Lab requests retrieved successfully.", 200);
        }
        public async Task<ApiResponse<PendingLabRequestDto>> GetRequestByIdAsync(int requestId)
        {
            var request = await _context.LabRequest
                .Where(r => r.Id == requestId)
                .Select(r => new PendingLabRequestDto
                {
                    RequestId = r.Id,
                    VisitId = r.VisitId,
                    PatientName = r.Visit.PatientName,
                    DoctorName = r.Visit.DoctorName,
                    TestName = r.LabTest.Name,
                    SampleType = r.LabTest.SampleType,
                    NotesFromDoctor = r.NotesFromDoctor,
                    Status = r.Status.ToString(),
                    RequestedAt = r.Visit.VisitDate,
                    ResultText = r.ResultText ?? string.Empty,
                    AttachmentUrl = r.AttachmentUrl ?? string.Empty
                })
                .FirstOrDefaultAsync();

            if (request == null)
            {
                return new ApiResponse<PendingLabRequestDto>(null, "Lab request not found.", 404, false);
            }

            return new ApiResponse<PendingLabRequestDto>(request, "Lab request details retrieved successfully.", 200);
        }

        public async Task<ApiResponse<bool>> SubmitResultAsync(int requestId, SubmitLabResultDto dto)
        {
            var request = await _context.LabRequest
         .Include(r => r.LabTest)
                .Include(r => r.Visit)
             .ThenInclude(v => v.Patient)
                 .ThenInclude(p => p.User)
         .FirstOrDefaultAsync(r => r.Id == requestId);
            if (request == null)
            {
                return new ApiResponse<bool>(false, "Lab request not found.", 404, false);
            }

            var employee = await _context.Employees
                .Include(e => e.User)
                .FirstOrDefaultAsync(e => e.Id == dto.PerformedByLabTechnicianId);

            if (employee == null)
            {
                return new ApiResponse<bool>(false, "The specified employee was not found.", 404, false);
            }

            if (!employee.IsActive)
            {
                return new ApiResponse<bool>(false, "The specified employee is inactive.", 400, false);
            }

            if (employee.User != null)
            {
                var isInRole = await _userManager.IsInRoleAsync(employee.User, "LabTechnician");
                if (!isInRole)
                {
                    return new ApiResponse<bool>(false, "The specified employee does not have the LabTechnician role.", 400, false);
                }
            }
            else
            {
                return new ApiResponse<bool>(false, "The employee is not linked to a valid user account.", 400, false);
            }

            if (dto.Attachment != null)
            {
                if (!string.IsNullOrEmpty(request.AttachmentUrl))
                {
                    _documentService.DeleteFile(request.AttachmentUrl, "Lab");
                }

                string savedFileName = await _documentService.UploadAsync(dto.Attachment, "Lab");
                request.AttachmentUrl = savedFileName;
            }

            request.ResultText = dto.ResultText;
            request.PerformedByLabTechnicianId = dto.PerformedByLabTechnicianId;
            request.PerformedAt = DateTime.UtcNow;
            request.Status = LabRequestStatus.Completed;

            _context.LabRequest.Update(request);
            await _context.SaveChangesAsync();
            var patientUser = request.Visit?.Patient?.User;
            if (patientUser != null)
            {
                string testName = request.LabTest?.Name ?? "التحليل المطلوب";
                string message = $"تم رفع نتيجة تحليل ({testName}) الخاص بك بنجاح. يمكنك الاطلاع على النتيجة والتقرير الآن.";

                // 1. إنشاء الحفظ والاشعار اللحظي عبر SignalR
                await CreateNotificationAsync(patientUser.Id, message);

                // 2. إرسال الإيميل للمريض مع زر الانتقال للمنصة
                if (!string.IsNullOrEmpty(patientUser.Email))
                {
                    string websiteUrl = "https://hospital-syetem.vercel.app/";
                    string emailSubject = $"جاهزية نتيجة التحاليل الطبية: {testName}";

                    string htmlBody = $@"
            <div dir='rtl' style='font-family: Arial, sans-serif; padding: 20px; border: 1px solid #ddd; border-radius: 8px; background-color: #f9f9f9;'>
                <h2 style='color: #2c3e50; text-align: center;'>مستشفى Full Health</h2>
                <hr style='border: none; border-top: 1px solid #ddd; margin-bottom: 20px;' />
                
                <p>مرحباً <b>{patientUser.FullName ?? "عزيزنا المريض"}</b>،</p>
                <p style='font-size: 16px; color: #333;'>{message}</p>
                
                <div style='text-align: center; margin: 30px 0;'>
                    <a href='{websiteUrl}' style='background-color: #007bff; color: white; padding: 12px 25px; text-decoration: none; border-radius: 5px; font-size: 16px; font-weight: bold; display: inline-block;'>
                        عرض النتيجة على المنصة
                    </a>
                </div>
                
                <p style='color: #555; font-size: 14px;'>أو يمكنك نسخ الرابط التالي ولصقه في متصفحك:</p>
                <p style='word-break: break-all; color: #007bff; font-size: 12px;'>{websiteUrl}</p>
                
                <hr style='border: none; border-top: 1px solid #eee; margin-top: 20px;' />
                <p style='font-size: 12px; color: #888; text-align: center;'>هذه رسالة تلقائية من مستشفى Full Health، يرجى عدم الرد مباشرة على هذا البريد.</p>
            </div>";

                    await _emailService.SendEmailAsync(patientUser.Email, emailSubject, htmlBody);
                }
            }
            return new ApiResponse<bool>(true, "Lab result submitted successfully.", 200);
        }
        public async Task<ApiResponse<List<PatientLabRequestsDto>>> GetAllLabRequestsByPatientIdAsync(int patientId)
        {
            var patientExists = await _context.Patients.AnyAsync(p => p.Id == patientId);
            if (!patientExists)
            {
                return new ApiResponse<List<PatientLabRequestsDto>>(null, "Patient not found.", 404, false);
            }

            var labRequests = await _context.LabRequest
                .AsNoTracking()
                .Include(lr => lr.LabTest)
                .Include(lr => lr.Visit)
                .Where(lr => lr.Visit.PatientId == patientId)
                .OrderByDescending(lr => lr.Visit.VisitDate)
                .Select(lr => new PatientLabRequestsDto
                {
                    LabRequestId = lr.Id,
                    TestCode = lr.LabTest.Code,
                    TestName = lr.LabTest.Name,
                    SampleType = lr.LabTest.SampleType,
                    Price = lr.LabTest.Price,
                    Status = lr.Status.ToString(),
                    ResultText = lr.ResultText,       
                    AttachmentUrl = lr.AttachmentUrl, 
                    NotesFromDoctor = lr.NotesFromDoctor,
                    VisitDate = lr.Visit.VisitDate
                })
                .ToListAsync();

            return new ApiResponse<List<PatientLabRequestsDto>>(labRequests, "Patient lab requests retrieved successfully.", 200);
        }
       
        public async Task<ApiResponse<PatientLabRequestsDto>> GetLatestLabResultByPatientIdAsync(int patientId)
        {
            var patientExists = await _context.Patients.AnyAsync(p => p.Id == patientId);
            if (!patientExists)
            {
                return new ApiResponse<PatientLabRequestsDto>(null, "Patient not found.", 404, false);
            }

            var latestLab = await _context.LabRequest
                .AsNoTracking()
                .Include(lr => lr.LabTest)
                .Include(lr => lr.Visit)
                .Where(lr => lr.Visit.PatientId == patientId)
                .OrderByDescending(lr => lr.Visit.VisitDate) 
                .ThenByDescending(lr => lr.Id)        
                .Select(lr => new PatientLabRequestsDto
                {
                    LabRequestId = lr.Id,
                    TestCode = lr.LabTest.Code,
                    TestName = lr.LabTest.Name,
                    SampleType = lr.LabTest.SampleType,
                    Price = lr.LabTest.Price,
                    Status = lr.Status.ToString(),
                    ResultText = lr.ResultText,       
                    AttachmentUrl = lr.AttachmentUrl, 
                    NotesFromDoctor = lr.NotesFromDoctor,
                    VisitDate = lr.Visit.VisitDate
                })
                .FirstOrDefaultAsync();

            if (latestLab == null)
            {
                return new ApiResponse<PatientLabRequestsDto>(null, "No lab requests found for this patient.", 404, false);
            }

            return new ApiResponse<PatientLabRequestsDto>(latestLab, "Latest lab result retrieved successfully.", 200);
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
            await _context.SaveChangesAsync();
            await _hubContext.Clients.Group($"user_{userId}")
        .SendAsync("ReceiveNotification", notification);
        }

    }
}