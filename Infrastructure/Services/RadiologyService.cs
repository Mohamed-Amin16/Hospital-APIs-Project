using Application.DTOs.Common;
using Application.DTOs.Radiology;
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
    public class RadiologyService : IRadiologyService
    {
        private readonly ApplicationDbContext _context;
        private readonly IDocumentService _documentService;
        private readonly IEmailSservicee _emailService;
        private readonly UserManager<User> _userManager;
        private readonly IHubContext<QueueHub> _hubContext;

        public RadiologyService(ApplicationDbContext context, IDocumentService documentService, UserManager<User> UserManager
            , IHubContext<QueueHub> hubContext, IEmailSservicee emailService)
        {
            _context = context;
            _documentService = documentService;
            _userManager = UserManager;

            _hubContext = hubContext;
            _emailService = emailService;
        }
        public async Task<ApiResponse<RadiologyTestDto>> CreateTestAsync(CreateRadiologyTestDto dto)
        {
            var test = new RadiologyTest
            {
                Code = dto.Code,
                Name = dto.Name,
                ScanType = dto.ScanType,
                Price = dto.Price,
                Description = dto.Description,
                IsActive = true
            };

            _context.RadiologyTests.Add(test);
            await _context.SaveChangesAsync();

            var result = new RadiologyTestDto
            {
                Id = test.Id,
                Code = test.Code,
                Name = test.Name,
                ScanType = test.ScanType,
                Price = test.Price,
                Description = test.Description,
                IsActive = test.IsActive
            };

            return new ApiResponse<RadiologyTestDto>(result, "Radiology test created successfully.", 201);
        }

        public async Task<ApiResponse<Pagination<RadiologyTestDto>>> GetAllActiveTestsAsync(PaginationParams param, string? search = null)
        {
            var query = _context.RadiologyTests.Where(t => t.IsActive).AsQueryable();

            if (!string.IsNullOrWhiteSpace(param.SearchTerm))
            {
                var searchTrimmed = param.SearchTerm.Trim();
                query = query.Where(t => t.Name.Contains(searchTrimmed) || t.Code.Contains(searchTrimmed));
            }

            var totalCount = await query.CountAsync();

            var tests = await query
                .Skip((param.PageIndex - 1) * param.PageSize)
                .Take(param.PageSize)
                .Select(t => new RadiologyTestDto
                {
                    Id = t.Id,
                    Code = t.Code,
                    Name = t.Name,
                    ScanType = t.ScanType,
                    Price = t.Price,
                    Description = t.Description,
                    IsActive = t.IsActive
                })
                .ToListAsync();

            var paginationData = new Pagination<RadiologyTestDto>(
                param.PageIndex, param.PageSize, totalCount, tests);

            return new ApiResponse<Pagination<RadiologyTestDto>>(paginationData, "Active radiology tests retrieved successfully.", 200);
        }
        public async Task<ApiResponse<RadiologyTestDto>> GetTestByIdAsync(int id)
        {
            var test = await _context.RadiologyTests
                .Where(t => t.Id == id)
                .Select(t => new RadiologyTestDto
                {
                    Id = t.Id,
                    Code = t.Code,
                    Name = t.Name,
                    ScanType = t.ScanType,
                    Price = t.Price,
                    Description = t.Description,
                    IsActive = t.IsActive
                })
                .FirstOrDefaultAsync();

            if (test == null)
            {
                return new ApiResponse<RadiologyTestDto>("Radiology test not found.", 404, false);
            }

            return new ApiResponse<RadiologyTestDto>(test, "Radiology test details retrieved successfully.", 200);
        }

        public async Task<ApiResponse<Pagination<PendingRadiologyRequestDto>>> GetRequestsAsync(PaginationParams param, RadiologyRequestStatus? status = null, string? search = null)
        {
            var query = _context.RadiologyRequests.AsQueryable();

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

            var totalCount = await query.CountAsync();

            var requests = await query
                .OrderByDescending(r => r.Visit.VisitDate) 
                .Skip((param.PageIndex - 1) * param.PageSize)
                .Take(param.PageSize)
                .Select(r => new PendingRadiologyRequestDto
                {
                    RequestId = r.Id,
                    VisitId = r.VisitId,
                    PatientName = r.Visit.PatientName,
                    DoctorName = r.Visit.DoctorName,
                    TestName = r.RadiologyTest.Name,
                    ScanType = r.RadiologyTest.ScanType,
                    NotesFromDoctor = r.NotesFromDoctor,
                    RequestedAt = r.Visit.VisitDate,
                    Status = r.Status.ToString(),
                    ReportText = r.ReportText ?? string.Empty,
                    ImageUrl = r.ImageUrl ?? string.Empty
                })
                .ToListAsync();

            var paginationData = new Pagination<PendingRadiologyRequestDto>(
                param.PageIndex, param.PageSize, totalCount, requests);

            return new ApiResponse<Pagination<PendingRadiologyRequestDto>>(paginationData, "Radiology requests retrieved successfully.", 200);
        }
        public async Task<ApiResponse<PendingRadiologyRequestDto>> GetRequestByIdAsync(int requestId)
        {
            var request = await _context.RadiologyRequests
                .Where(r => r.Id == requestId)
                .Select(r => new PendingRadiologyRequestDto
                {
                    RequestId = r.Id,
                    VisitId = r.VisitId,
                    PatientName = r.Visit.PatientName,
                    DoctorName = r.Visit.DoctorName,
                    TestName = r.RadiologyTest.Name,
                    ScanType = r.RadiologyTest.ScanType,
                    NotesFromDoctor = r.NotesFromDoctor,
                    RequestedAt = r.Visit.VisitDate,
                    Status = r.Status.ToString(),
                    ReportText = r.ReportText ?? string.Empty,
                    ImageUrl = r.ImageUrl ?? string.Empty
                })
                .FirstOrDefaultAsync();

            if (request == null)
            {
                return new ApiResponse<PendingRadiologyRequestDto>(null, "Radiology request not found.", 404, false);
            }

            return new ApiResponse<PendingRadiologyRequestDto>(request, "Radiology request details retrieved successfully.", 200);
        }

        public async Task<ApiResponse<bool>> SubmitResultAsync(int requestId, SubmitRadiologyResultDto dto)
        {
            var request = await _context.RadiologyRequests
                .Include(r => r.RadiologyTest)
         .Include(r => r.Visit)
             .ThenInclude(v => v.Patient)
                 .ThenInclude(p => p.User)
         .FirstOrDefaultAsync(r => r.Id == requestId);
            if (request == null)
            {
                return new ApiResponse<bool>(false, "Radiology request not found.", 404, false);
            }
            var employee = await _context.Employees
                                .Include(e => e.User) 
                                .FirstOrDefaultAsync(e => e.Id == dto.PerformedByRadiologistId);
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
                var isInRole = await _userManager.IsInRoleAsync(employee.User, "Radiologist");
                if (!isInRole)
                {
                    return new ApiResponse<bool>(false, "The specified employee does not have the Radiology role.", 400, false);
                }
            }
            else
            {
                return new ApiResponse<bool>(false, "The employee is not linked to a valid user account.", 400, false);
            }

            if (dto.Image != null)
            {
                if (!string.IsNullOrEmpty(request.ImageUrl))
                {
                    _documentService.DeleteFile(request.ImageUrl, "Radiology");
                }

                string savedFileName = await _documentService.UploadAsync(dto.Image, "Radiology");
                request.ImageUrl = savedFileName;
            }

            request.ReportText = dto.ReportText;
            request.PerformedByRadiologistId = dto.PerformedByRadiologistId;
            request.PerformedAt = DateTime.UtcNow;
            request.Status = RadiologyRequestStatus.Completed;

            _context.RadiologyRequests.Update(request);
            await _context.SaveChangesAsync();
            var patientUser = request.Visit?.Patient?.User;


            if (patientUser != null)
            {
                string testName = request.RadiologyTest?.Name ?? "الأشعة المطلوبة";
                string message = $"تم رفع نتيجة فحص الأشعة ({testName}) الخاصة بك بنجاح. يمكنك الاطلاع على التقرير والصور الآن.";

                await CreateNotificationAsync(patientUser.Id, message);

                if (!string.IsNullOrEmpty(patientUser.Email))
                {
                    string websiteUrl = "https://hospital-syetem.vercel.app/";
                    string emailSubject = $"جاهزية نتيجة فحص الأشعة: {testName}";

                    string htmlBody = $@"
            <div dir='rtl' style='font-family: Arial, sans-serif; padding: 20px; border: 1px solid #ddd; border-radius: 8px; background-color: #f9f9f9;'>
                <h2 style='color: #2c3e50; text-align: center;'>مستشفى Full Health</h2>
                <hr style='border: none; border-top: 1px solid #ddd; margin-bottom: 20px;' />
                
                <p>مرحباً <b>{patientUser.FullName ?? "عزيزنا المريض"}</b>،</p>
                <p style='font-size: 16px; color: #333;'>{message}</p>
                <p>يمكنك تسجيل الدخول إلى حسابك الشخصي في المنصة للاطلاع على صور وفيديوهات الفحص والتقرير التفصيلي.</p>
                
                <div style='text-align: center; margin: 30px 0;'>
                    <a href='{websiteUrl}' style='background-color: #007bff; color: white; padding: 12px 25px; text-decoration: none; border-radius: 5px; font-size: 16px; font-weight: bold; display: inline-block;'>
                        عرض النتيجة والتقرير على المنصة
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
            return new ApiResponse<bool>(true, "Radiology report submitted successfully.", 200);
        }

        public async Task<ApiResponse<RadiologyTestDto>> UpdateTestAsync(int id, UpdateRadiologyTestDto dto)
        {
            var test = await _context.RadiologyTests.FindAsync(id);
            if (test == null)
            {
                return new ApiResponse<RadiologyTestDto>(null, "Radiology test not found.", 404, false);
            }

            test.Code = dto.Code.Trim();
            test.Name = dto.Name.Trim();
            test.ScanType = dto.ScanType.Trim();
            test.Price = dto.Price;
            test.Description = dto.Description;

            _context.RadiologyTests.Update(test);
            await _context.SaveChangesAsync();

            var result = new RadiologyTestDto
            {
                Id = test.Id,
                Code = test.Code,
                Name = test.Name,
                ScanType = test.ScanType,
                Price = test.Price,
                Description = test.Description,
                IsActive = test.IsActive
            };

            return new ApiResponse<RadiologyTestDto>(result, "Radiology test updated successfully.", 200);
        }

        public async Task<ApiResponse<bool>> DeleteTestAsync(int id)
        {
            var test = await _context.RadiologyTests.FindAsync(id);
            if (test == null)
            {
                return new ApiResponse<bool>(false, "Radiology test not found.", 404, false);
            }

            bool hasRelatedRequests = await _context.RadiologyRequests.AnyAsync(r => r.RadiologyTestId == id);

            if (hasRelatedRequests)
            {
                test.IsActive = false;
                _context.RadiologyTests.Update(test);
                await _context.SaveChangesAsync();

                return new ApiResponse<bool>(true, "Radiology test is linked to existing requests. It has been deactivated instead of deleted.", 200);
            }

            _context.RadiologyTests.Remove(test);
            await _context.SaveChangesAsync();

            return new ApiResponse<bool>(true, "Radiology test deleted successfully.", 200);
        }
        public async Task<ApiResponse<List<PatientRadiologyRequestsDto>>> GetAllRadiologyRequestsByPatientIdAsync(int patientId)
        {
            var patientExists = await _context.Patients.AnyAsync(p => p.Id == patientId);
            if (!patientExists)
            {
                return new ApiResponse<List<PatientRadiologyRequestsDto>>(null, "Patient not found.", 404, false);
            }

            var radiologyRequests = await _context.RadiologyRequests
                .AsNoTracking()
                .Include(rr => rr.RadiologyTest)
                .Include(rr => rr.Visit)
                .Where(rr => rr.Visit.PatientId == patientId)
                .OrderByDescending(rr => rr.Visit.VisitDate)
                .Select(rr => new PatientRadiologyRequestsDto
                {
                    RadiologyRequestId = rr.Id,
                    TestCode = rr.RadiologyTest.Code,
                    TestName = rr.RadiologyTest.Name,
                    ScanType = rr.RadiologyTest.ScanType,
                    Price = rr.RadiologyTest.Price,
                    Status = rr.Status.ToString(),
                    ReportText = rr.ReportText,     
                    ImageUrl = rr.ImageUrl,         
                    NotesFromDoctor = rr.NotesFromDoctor,
                    VisitDate = rr.Visit.VisitDate
                })
                .ToListAsync();

            return new ApiResponse<List<PatientRadiologyRequestsDto>>(radiologyRequests, "Patient radiology requests retrieved successfully.", 200);
        }

        public async Task<ApiResponse<PatientRadiologyRequestsDto>> GetLatestRadiologyResultByPatientIdAsync(int patientId)
        {
            var patientExists = await _context.Patients.AnyAsync(p => p.Id == patientId);
            if (!patientExists)
            {
                return new ApiResponse<PatientRadiologyRequestsDto>(null, "Patient not found.", 404, false);
            }

            var latestRadiology = await _context.RadiologyRequests
                .AsNoTracking()
                .Include(rr => rr.RadiologyTest)
                .Include(rr => rr.Visit)
                .Where(rr => rr.Visit.PatientId == patientId)
                .OrderByDescending(rr => rr.Visit.VisitDate) 
                .ThenByDescending(rr => rr.Id)             
                .Select(rr => new PatientRadiologyRequestsDto
                {
                    RadiologyRequestId = rr.Id,
                    TestCode = rr.RadiologyTest.Code,
                    TestName = rr.RadiologyTest.Name,
                    ScanType = rr.RadiologyTest.ScanType,
                    Price = rr.RadiologyTest.Price,
                    Status = rr.Status.ToString(),
                    ReportText = rr.ReportText,     
                    ImageUrl = rr.ImageUrl,         
                    NotesFromDoctor = rr.NotesFromDoctor,
                    VisitDate = rr.Visit.VisitDate
                })
                .FirstOrDefaultAsync();

            if (latestRadiology == null)
            {
                return new ApiResponse<PatientRadiologyRequestsDto>(null, "No radiology requests found for this patient.", 404, false);
            }

            return new ApiResponse<PatientRadiologyRequestsDto>(latestRadiology, "Latest radiology result retrieved successfully.", 200);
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