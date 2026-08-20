using Application.DTOs.DoctorSchedule;
using Application.Interfaces;
using AutoMapper;
using Domain.Common;
using Domain.Entities;
using Domain.Enums;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Services
{
    public class DoctorScheduleService : IDoctorScheduleService
    {
        private readonly ApplicationDbContext _context;
        private readonly IMapper _mapper;

        public DoctorScheduleService(ApplicationDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<ApiResponse<DoctorScheduleDto>> CreateAsync(CreateDoctorScheduleDto dto)
        {
            var doctorExists = await _context.Doctors.AnyAsync(d => d.Id == dto.DoctorId);
            if (!doctorExists)
            {
                return new ApiResponse<DoctorScheduleDto>(null, "Doctor not found.", 404, false);
            }

            if (dto.StartTime >= dto.EndTime)
            {
                return new ApiResponse<DoctorScheduleDto>(null, "Start time must be before end time.", 400, false);
            }

            var startDateTime = new DateTime(
                dto.ScheduleDate.Year, dto.ScheduleDate.Month, dto.ScheduleDate.Day,
                dto.StartTime.Hour, dto.StartTime.Minute, 0, DateTimeKind.Utc);

            var endDateTime = new DateTime(
                dto.ScheduleDate.Year, dto.ScheduleDate.Month, dto.ScheduleDate.Day,
                dto.EndTime.Hour, dto.EndTime.Minute, 0, DateTimeKind.Utc);

            var isOverlapping = await _context.DoctorSchedules
                .AnyAsync(s => s.DoctorId == dto.DoctorId
                            && s.ScheduleDate == dto.ScheduleDate
                            && s.IsActive
                            && startDateTime < s.EndTime
                            && endDateTime > s.StartTime);

            if (isOverlapping)
            {
                return new ApiResponse<DoctorScheduleDto>(null, "The doctor already has an active schedule that overlaps with this time range on the selected date.", 400, false);
            }

            var totalDuration = (dto.EndTime - dto.StartTime).TotalMinutes;
            int maxPatients = (int)(totalDuration / dto.SlotDuration);

            if (maxPatients <= 0)
            {
                return new ApiResponse<DoctorScheduleDto>(null, "The time range is too short for the specified slot duration.", 400, false);
            }

            var tempDateTime = dto.ScheduleDate.ToDateTime(TimeOnly.MinValue);
            string dayName = tempDateTime.ToString("dddd");

            var schedule = _mapper.Map<DoctorSchedule>(dto);

            schedule.StartTime = startDateTime;
            schedule.EndTime = endDateTime;
            schedule.MaxPatients = maxPatients;
            schedule.DayName = dayName;
            schedule.IsActive = true;
            schedule.Status = ScheduleStatus.Upcoming;
            await _context.DoctorSchedules.AddAsync(schedule);
            await _context.SaveChangesAsync();

            var savedSchedule = await _context.DoctorSchedules
                .Include(s => s.Doctor)
                .FirstOrDefaultAsync(s => s.Id == schedule.Id);

            var resultDto = _mapper.Map<DoctorScheduleDto>(savedSchedule);
            return new ApiResponse<DoctorScheduleDto>(resultDto, "Doctor schedule created successfully.", 201);
        }
        public async Task<ApiResponse<List<DoctorScheduleDto>>> GetAllAsync(DoctorScheduleFilterDto filter)
        {
            var query = _context.DoctorSchedules
                .Include(s => s.Doctor)
                .AsQueryable();

            if (filter.DoctorId.HasValue)
            {
                query = query.Where(s => s.DoctorId == filter.DoctorId.Value);
            }

            if (filter.SpecificDate.HasValue)
            {
                query = query.Where(s => s.ScheduleDate == filter.SpecificDate.Value);
            }

            if (filter.UpcomingOnly)
            {
                var now = DateTime.UtcNow;
                query = query.Where(s => s.StartTime >= now && s.IsActive == true);
            }
            if (filter.Status.HasValue)
            {
                query = query.Where(s => s.Status == filter.Status.Value);
            }

            query = query.OrderBy(s => s.ScheduleDate).ThenBy(s => s.StartTime);

            var schedules = await query.ToListAsync();
            var dtos = _mapper.Map<List<DoctorScheduleDto>>(schedules);

            return new ApiResponse<List<DoctorScheduleDto>>(dtos, "Schedules retrieved successfully.", 200);
        }

        public async Task<ApiResponse<DoctorScheduleDto>> GetByIdAsync(int id)
        {
            var schedule = await _context.DoctorSchedules
                .Include(s => s.Doctor)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (schedule == null)
            {
                return new ApiResponse<DoctorScheduleDto>(null, "Schedule not found.", 404, false);
            }

            var dto = _mapper.Map<DoctorScheduleDto>(schedule);
            return new ApiResponse<DoctorScheduleDto>(dto, "Schedule details retrieved successfully.", 200);
        }

        public async Task<ApiResponse<List<DoctorAvailableSlotsDto>>> GetAvailableSlotsByMonthAsync(int month, int doctorId)
        {
            if (month < 1 || month > 12)
            {
                return new ApiResponse<List<DoctorAvailableSlotsDto>>(null, "Invalid month value. It must be between 1 and 12.", 400, false);
            }

            var doctorExists = await _context.Doctors.AnyAsync(d => d.Id == doctorId);
            if (!doctorExists)
            {
                return new ApiResponse<List<DoctorAvailableSlotsDto>>(null, $"Doctor with ID {doctorId} does not exist.", 404, false);
            }
            var currentDate = DateOnly.FromDateTime(DateTime.UtcNow);

            var currentYear = currentDate.Year;

            var slots = await _context.DoctorSchedules
                .AsNoTracking()
                .Where(s => s.DoctorId == doctorId
                         && s.ScheduleDate.Month == month
                         && s.ScheduleDate.Year == currentYear
                         && s.IsActive == true
                         && s.ScheduleDate >= currentDate
                         && (s.Status == ScheduleStatus.Upcoming || s.Status == ScheduleStatus.InProgress)
                         )
                .OrderBy(s => s.ScheduleDate)
                .ThenBy(s => s.StartTime) 
                .Select(s => new DoctorAvailableSlotsDto
                {
                    ScheduleId = s.Id,
                    ScheduleDate = s.ScheduleDate
                })
                .ToListAsync();

            if (slots == null || !slots.Any())
            {
                return new ApiResponse<List<DoctorAvailableSlotsDto>>(new List<DoctorAvailableSlotsDto>(), $"No active upcoming schedules found for Doctor {doctorId} in month {month}.", 200);
            }

            return new ApiResponse<List<DoctorAvailableSlotsDto>>(slots, $"Upcoming schedules retrieved successfully for Doctor {doctorId} in month {month}.", 200);
        }
        public async Task<ApiResponse<List<DoctorDaySlotsDto>>> GetAvailableSlotsByDayAsync(int doctorId, DateOnly date)
        {
            var doctorExists = await _context.Doctors.AnyAsync(d => d.Id == doctorId);
            if (!doctorExists)
            {
                return new ApiResponse<List<DoctorDaySlotsDto>>(null, $"Doctor with ID {doctorId} does not exist.", 404, false);
            }

            var currentDate = DateOnly.FromDateTime(DateTime.UtcNow);
            var currentDateTimeUtc = DateTime.UtcNow;

            if (date < currentDate)
            {
                return new ApiResponse<List<DoctorDaySlotsDto>>(new List<DoctorDaySlotsDto>(), $"No upcoming slots available on {date} as it is in the past.", 200);
            }

            var query = _context.DoctorSchedules
                .AsNoTracking()
                .Where(s => s.DoctorId == doctorId
                         && s.ScheduleDate == date
                         && s.IsActive == true
                         && (s.Status == ScheduleStatus.Upcoming || s.Status == ScheduleStatus.InProgress)
                         );

            if (date == currentDate)
            {
                query = query.Where(s => s.EndTime > currentDateTimeUtc);
            }

            var slots = await query
                .OrderBy(s => s.StartTime)
                .Select(s => new DoctorDaySlotsDto
                {
                    ScheduleId = s.Id,
                    StartTime = s.StartTime,
                    EndTime = s.EndTime
                })
                .ToListAsync();

            if (slots == null || !slots.Any())
            {
                return new ApiResponse<List<DoctorDaySlotsDto>>(new List<DoctorDaySlotsDto>(), $"Doctor {doctorId} has no upcoming available slots on this date ({date}).", 200);
            }

            return new ApiResponse<List<DoctorDaySlotsDto>>(slots, $"Upcoming slots retrieved successfully for Doctor {doctorId} on {date}.", 200);
        }
        public async Task<ApiResponse<DoctorScheduleDto>> UpdateAsync(int id, UpdateDoctorScheduleDto dto)
        {
            var schedule = await _context.DoctorSchedules
                .Include(s => s.Doctor)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (schedule == null)
            {
                return new ApiResponse<DoctorScheduleDto>(null, "Schedule not found.", 404, false);
            }

            var startTimeUtc = dto.StartTime.ToUniversalTime();
            var endTimeUtc = dto.EndTime.ToUniversalTime();

            if (startTimeUtc >= endTimeUtc)
            {
                return new ApiResponse<DoctorScheduleDto>(null, "Start time must be before end time.", 400, false);
            }

            var scheduleDate = DateOnly.FromDateTime(startTimeUtc);

            var isOverlapping = await _context.DoctorSchedules
                .AnyAsync(s => s.DoctorId == schedule.DoctorId
                            && s.ScheduleDate == scheduleDate
                            && s.Id != id
                            && s.IsActive
                            && startTimeUtc < s.EndTime
                            && endTimeUtc > s.StartTime);

            if (isOverlapping)
            {
                return new ApiResponse<DoctorScheduleDto>(null, "The doctor already has another active schedule that overlaps with this new time range.", 400, false);
            }

            _mapper.Map(dto, schedule);

            schedule.StartTime = startTimeUtc;
            schedule.EndTime = endTimeUtc;
            schedule.ScheduleDate = scheduleDate;

            var totalDuration = (schedule.EndTime - schedule.StartTime).TotalMinutes;
            int maxPatients = (int)(totalDuration / schedule.SlotDuration);

            if (maxPatients <= 0)
            {
                return new ApiResponse<DoctorScheduleDto>(null, "The time range is too short for the specified slot duration.", 400, false);
            }
            schedule.MaxPatients = maxPatients;

            schedule.DayName = startTimeUtc.ToString("dddd");

            if (schedule.ScheduleDate > DateOnly.FromDateTime(DateTime.UtcNow) &&
            (schedule.Status == ScheduleStatus.Completed || schedule.Status == ScheduleStatus.InProgress))
            {
                schedule.Status = ScheduleStatus.Upcoming;
            }
            _context.DoctorSchedules.Update(schedule);
            await _context.SaveChangesAsync();

            var resultDto = _mapper.Map<DoctorScheduleDto>(schedule);
            return new ApiResponse<DoctorScheduleDto>(resultDto, "Schedule updated and recalculated successfully.", 200);
        }

        public async Task<ApiResponse<bool>> DeleteAsync(int id)
        {
            var schedule = await _context.DoctorSchedules
                .Include(s => s.Appointments)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (schedule == null)
            {
                return new ApiResponse<bool>(false, "Schedule not found.", 404, false);
            }

            if (schedule.Appointments != null && schedule.Appointments.Any())
            {
                return new ApiResponse<bool>(false, "Cannot delete this schedule because it has associated appointments. Please cancel the appointments first.", 400, false);
            }

            _context.DoctorSchedules.Remove(schedule);
            await _context.SaveChangesAsync();

            return new ApiResponse<bool>(true, "Schedule deleted permanently.", 200);
        }
        public async Task<ApiResponse<DoctorScheduleDto>> UpdateStatusAsync(int id, ScheduleStatus newStatus)
        {
            var schedule = await _context.DoctorSchedules
                .Include(s => s.Doctor)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (schedule == null)
            {
                return new ApiResponse<DoctorScheduleDto>(null, "Schedule not found.", 404, false);
            }

            if (schedule.Status == ScheduleStatus.Completed || schedule.Status == ScheduleStatus.Cancelled)
            {
                return new ApiResponse<DoctorScheduleDto>(null, $"Cannot change status because this schedule is already {schedule.Status}.", 400, false);
            }

            if (schedule.Status == ScheduleStatus.Upcoming && newStatus == ScheduleStatus.Completed)
            {
                return new ApiResponse<DoctorScheduleDto>(null, "Cannot complete a schedule that has not started yet. Please set it to InProgress first.", 400, false);
            }

            if (schedule.Status == ScheduleStatus.InProgress && newStatus == ScheduleStatus.Upcoming)
            {
                return new ApiResponse<DoctorScheduleDto>(null, "Cannot revert an in-progress schedule back to upcoming.", 400, false);
            }

            schedule.Status = newStatus;

            if (newStatus == ScheduleStatus.Cancelled)
            {
                schedule.IsActive = false;
            }
            else if (newStatus == ScheduleStatus.Upcoming || newStatus == ScheduleStatus.InProgress)
            {
                schedule.IsActive = true;
            }

            _context.DoctorSchedules.Update(schedule);
            await _context.SaveChangesAsync();

            var resultDto = _mapper.Map<DoctorScheduleDto>(schedule);
            return new ApiResponse<DoctorScheduleDto>(resultDto, $"Schedule status successfully updated to {newStatus}.", 200);
        }
    }
}