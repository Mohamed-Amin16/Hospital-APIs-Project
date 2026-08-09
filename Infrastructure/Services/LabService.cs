using Application.DTOs.Lab;
using Application.Interfaces;
using Domain.Common;
using Domain.Entities;
using Domain.Enums;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Services
{
    public class LabService : ILabService
    {
        private readonly ApplicationDbContext _context;
        private readonly IDocumentService _documentService;

        public LabService(ApplicationDbContext context, IDocumentService documentService)
        {
            _context = context;
            _documentService = documentService;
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

        public async Task<ApiResponse<IEnumerable<LabTestDto>>> GetAllActiveTestsAsync(string? search = null)
        {
            var query = _context.LabTest.Where(t => t.IsActive);

            if (!string.IsNullOrWhiteSpace(search))
            {
                var searchTrimmed = search.Trim();
                query = query.Where(t => t.Name.Contains(searchTrimmed) || t.Code.Contains(searchTrimmed));
            }

            var tests = await query
                .Select(t => new LabTestDto
                {
                    Id = t.Id,
                    Code = t.Code,
                    Name = t.Name,
                    SampleType = t.SampleType,
                    Price = t.Price,
                    Description = t.Description,
                    IsActive = t.IsActive
                }).ToListAsync();

            return new ApiResponse<IEnumerable<LabTestDto>>(tests, "Active lab tests retrieved successfully.", 200);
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

        public async Task<ApiResponse<IEnumerable<PendingLabRequestDto>>> GetRequestsAsync(LabRequestStatus? status, string? search = null)
        {
            var query = _context.LabRequest.AsQueryable();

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
                    RequestedAt = r.Visit.VisitDate
                }).ToListAsync();

            return new ApiResponse<IEnumerable<PendingLabRequestDto>>(requests, "Lab requests retrieved successfully.", 200);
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
                    RequestedAt = r.Visit.VisitDate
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
            var request = await _context.LabRequest.FindAsync(requestId);
            if (request == null)
            {
                return new ApiResponse<bool>(false, "Lab request not found.", 404, false);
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

            return new ApiResponse<bool>(true, "Lab result submitted successfully.", 200);
        }
    }
}