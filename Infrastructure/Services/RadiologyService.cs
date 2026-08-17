using Application.DTOs.Common;
using Application.DTOs.Radiology;
using Application.Interfaces;
using Domain.Common;
using Domain.Entities;
using Domain.Enums;
using Infrastructure.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Services
{
    public class RadiologyService : IRadiologyService
    {
        private readonly ApplicationDbContext _context;
        private readonly IDocumentService _documentService;

        private readonly UserManager<User> _userManager;

        public RadiologyService(ApplicationDbContext context, IDocumentService documentService, UserManager<User> UserManager)
        {
            _context = context;
            _documentService = documentService;
            _userManager = UserManager;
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
            var request = await _context.RadiologyRequests.FindAsync(requestId);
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
    }
}