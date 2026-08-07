using Application.DTOs.Radiology;
using Application.Interfaces;
using Domain.Common;
using Domain.Entities;
using Domain.Enums;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Services
{
    public class RadiologyService : IRadiologyService
    {
        private readonly ApplicationDbContext _context;
        private readonly IDocumentService _documentService;

        public RadiologyService(ApplicationDbContext context, IDocumentService documentService)
        {
            _context = context;
            _documentService = documentService;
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

        public async Task<ApiResponse<IEnumerable<RadiologyTestDto>>> GetAllActiveTestsAsync(string? search = null)
        {
            var query = _context.RadiologyTests.Where(t => t.IsActive);

            if (!string.IsNullOrWhiteSpace(search))
            {
                var searchTrimmed = search.Trim();
                query = query.Where(t => t.Name.Contains(searchTrimmed) || t.Code.Contains(searchTrimmed));
            }

            var tests = await query
                .Select(t => new RadiologyTestDto
                {
                    Id = t.Id,
                    Code = t.Code,
                    Name = t.Name,
                    ScanType = t.ScanType,
                    Price = t.Price,
                    Description = t.Description,
                    IsActive = t.IsActive
                }).ToListAsync();

            return new ApiResponse<IEnumerable<RadiologyTestDto>>(tests, "Active radiology tests retrieved successfully.", 200);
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

        public async Task<ApiResponse<IEnumerable<PendingRadiologyRequestDto>>> GetRequestsAsync(RadiologyRequestStatus? status = null, string? search = null)
        {
            var query = _context.RadiologyRequests.AsQueryable();

            if (status.HasValue)
            {
                query = query.Where(r => r.Status == status.Value);
            }

            if (!string.IsNullOrWhiteSpace(search))
            {
                var searchTrimmed = search.Trim();
                query = query.Where(r => r.Visit.PatientName.Contains(searchTrimmed)
                                      || r.Visit.DoctorName.Contains(searchTrimmed));
            }

            var requests = await query
                .Select(r => new PendingRadiologyRequestDto
                {
                    RequestId = r.Id,
                    VisitId = r.VisitId,
                    PatientName = r.Visit.PatientName,
                    DoctorName = r.Visit.DoctorName,
                    TestName = r.RadiologyTest.Name,
                    ScanType = r.RadiologyTest.ScanType,
                    NotesFromDoctor = r.NotesFromDoctor,
                    RequestedAt = r.Visit.VisitDate
                }).ToListAsync();

            return new ApiResponse<IEnumerable<PendingRadiologyRequestDto>>(requests, "Radiology requests retrieved successfully.", 200);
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
                    RequestedAt = r.Visit.VisitDate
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
    }
}