using Application.DTOs.Appointment;
using Application.DTOs.Common;
using Application.DTOs.Queue;
using Application.Interfaces;
using Domain.Common;
using Domain.Entities;
using Domain.Enums;
using Infrastructure.Data;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Infrastructure.Hubs;
namespace Infrastructure.Services
{
    public class QueueService : IQueueService
    {
        private readonly ApplicationDbContext _context;
        private readonly IHubContext<QueueHub> _hubContext;

        public QueueService(ApplicationDbContext context, IHubContext<QueueHub> hubContext)
        {
            _context = context;
            _hubContext = hubContext;
        }
        public async Task<ApiResponse<Pagination<QueueDto>>> GetQueueByScheduleIdAsync(int doctorScheduleId, PaginationParams param)
        {
            var scheduleExists = await _context.DoctorSchedules
              .AnyAsync(s => s.Id == doctorScheduleId);

            if (!scheduleExists)
            {
                return new ApiResponse<Pagination<QueueDto>>("Doctor schedule not found.", 404);
            }

            // 1. بناء الاستعلام الأساسي مع استبعاد الملغيين
            var query = _context.Appointments
        .Include(a => a.Patient)
          .ThenInclude(p => p.User)
        .Where(a => a.DoctorScheduleId == doctorScheduleId &&
              a.Status != AppointmentStatus.Cancelled)
        .AsQueryable();

            if (!string.IsNullOrWhiteSpace(param.SearchTerm))
            {
                query = query.Where(a => a.Patient != null &&
                             a.Patient.User != null &&
                             a.Patient.User.FullName.Contains(param.SearchTerm));
            }

            int totalCount = await query.CountAsync();

            if (totalCount == 0)
            {
                return new ApiResponse<Pagination<QueueDto>>("No appointments found matching your criteria.", 404);
            }

            var appointments = await query
              .OrderBy(a => a.QueuePosition)
              .Skip((param.PageIndex - 1) * param.PageSize)
              .Take(param.PageSize)
              .AsNoTracking()
              .ToListAsync();

            var dtos = appointments.Select(a => new QueueDto
            {
                AppointmentId = a.Id,
                QueueNumber = a.QueueNumber,
                QueuePosition = a.QueuePosition,
                PatientName = a.Patient?.User?.FullName ?? "Unknown",
                PatientPhoneNumber = a.Patient?.User?.PhoneNumber ?? "",
                ExpectedStartTime = a.ExpectedStartTime,
                ActualStartTime = a.ActualStartTime,
                Status = a.Status.ToString()
            }).ToList();

            var paginationResult = new Pagination<QueueDto>(param.PageIndex, param.PageSize, totalCount, dtos);

            return new ApiResponse<Pagination<QueueDto>>(paginationResult, "Queue retrieved successfully.", 200);
        }

        public async Task<ApiResponse<QueueDto>> GetCurrentPatientInQueueAsync(int doctorScheduleId)
        {
            var scheduleExists = await _context.DoctorSchedules
              .AnyAsync(s => s.Id == doctorScheduleId);

            if (!scheduleExists)
            {
                return new ApiResponse<QueueDto>("Doctor schedule not found.", 404);
            }

            var currentAppointment = await _context.Appointments
              .Include(a => a.Patient)
                .ThenInclude(p => p.User)
              .Where(a => a.DoctorScheduleId == doctorScheduleId &&
                    a.Status == AppointmentStatus.Confirmed)
              .OrderBy(a => a.QueuePosition)
              .AsNoTracking()
              .FirstOrDefaultAsync();

            if (currentAppointment == null)
            {
                return new ApiResponse<QueueDto>("No patients currently waiting in the queue.", 404);
            }

            var dto = new QueueDto
            {
                AppointmentId = currentAppointment.Id,
                QueueNumber = currentAppointment.QueueNumber,
                QueuePosition = currentAppointment.QueuePosition,
                PatientName = currentAppointment.Patient?.User?.FullName ?? "Unknown",
                PatientPhoneNumber = currentAppointment.Patient?.User?.PhoneNumber ?? "",
                ExpectedStartTime = currentAppointment.ExpectedStartTime,
                ActualStartTime = currentAppointment.ActualStartTime,
                Status = currentAppointment.Status.ToString()
            };

            return new ApiResponse<QueueDto>(dto, "Current patient retrieved successfully.", 200);
        }

        public async Task<ApiResponse<bool>> StartPatientSessionAsync(int appointmentId)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var appointment = await _context.Appointments
                  .Include(a => a.DoctorSchedule)
                  .FirstOrDefaultAsync(a => a.Id == appointmentId);

                if (appointment == null)
                {
                    return new ApiResponse<bool>("Appointment not found.", 404);
                }

                if (appointment.Status != AppointmentStatus.Confirmed)
                {
                    return new ApiResponse<bool>("Only confirmed appointments can be started.", 400);
                }

                int scheduleId = appointment.DoctorScheduleId;
                int slotDuration = appointment.DoctorSchedule.SlotDuration;
                int currentPosition = appointment.QueuePosition;

                // 1. تسجيل الوقت الفعلي لدخول المريض (مثلاً 10:30)
                var actualStartTime = DateTime.Now.TimeOfDay;
                appointment.ActualStartTime = actualStartTime;
                appointment.Status = AppointmentStatus.Completed;

                TimeSpan timeDifference = actualStartTime - appointment.ExpectedStartTime;

                var subsequentAppointments = await _context.Appointments
                  .Where(a => a.DoctorScheduleId == scheduleId &&
                        a.QueuePosition > currentPosition &&
                        a.Status != AppointmentStatus.Cancelled &&
                        a.Status != AppointmentStatus.Completed)
                  .OrderBy(a => a.QueuePosition)
                  .ToListAsync();

                foreach (var nextAppointment in subsequentAppointments)
                {
                    nextAppointment.QueuePosition--;

                    // ترحيل وقته المتوقع بناءً على التأخير اللي حصل
                    // يعني لو ميعاده كان 10:15 وهيتأخر 30 دقيقة، ميعاده الجديد يبقى 10:45

                    nextAppointment.ExpectedStartTime = nextAppointment.ExpectedStartTime.Add(timeDifference);
                }

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
           
                await _hubContext.Clients.Group($"schedule_{scheduleId}")
                .SendAsync("ReceiveQueueUpdate", "A patient session has started and the queue has been updated.");
            
                return new ApiResponse<bool>(true, "Patient session started and queue adjusted for delays successfully.", 200);
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return new ApiResponse<bool>($"An error occurred: {ex.Message}", 500);
            }
        }
        public async Task<ApiResponse<bool>> DelayPatientInQueueAsync(int appointmentId)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var appointment = await _context.Appointments
                  .Include(a => a.DoctorSchedule)
                  .FirstOrDefaultAsync(a => a.Id == appointmentId);

                if (appointment == null)
                {
                    return new ApiResponse<bool>("Appointment not found.", 404);
                }

                if (appointment.Status != AppointmentStatus.Confirmed)
                {
                    return new ApiResponse<bool>("Only confirmed appointments can be delayed.", 400);
                }

                int scheduleId = appointment.DoctorScheduleId;
                int slotDuration = appointment.DoctorSchedule.SlotDuration;
                int currentPosition = appointment.QueuePosition;

                int delaySteps;
                if (appointment.DelayCount == 0)
                {
                    delaySteps = 3;
                }
                else
                {
                    delaySteps = 5;
                }

                appointment.DelayCount++;

                // 2. معرفة آخره فين في الطابور
                int maxPosition = await _context.Appointments
          .Where(a => a.DoctorScheduleId == scheduleId &&
                a.Status != AppointmentStatus.Cancelled &&
                a.Status != AppointmentStatus.Completed)
          .MaxAsync(a => (int?)a.QueuePosition) ?? currentPosition;

                if (currentPosition >= maxPosition)
                {
                    return new ApiResponse<bool>("Patient is already at the end of the queue.", 400);
                }

                int targetPosition = currentPosition + delaySteps;
                if (targetPosition > maxPosition)
                {
                    targetPosition = maxPosition; // لو تخطى آخر الطابور، يروح لآخره
                }

                var affectedAppointments = await _context.Appointments
                  .Where(a => a.DoctorScheduleId == scheduleId &&
                        a.QueuePosition > currentPosition &&
                        a.QueuePosition <= targetPosition &&
                        a.Id != appointment.Id &&
                        a.Status != AppointmentStatus.Cancelled &&
                        a.Status != AppointmentStatus.Completed)
                  .OrderBy(a => a.QueuePosition)
                  .ToListAsync();

                foreach (var appt in affectedAppointments)
                {
                    appt.QueuePosition--;
                    appt.ExpectedStartTime = appt.ExpectedStartTime.Subtract(TimeSpan.FromMinutes(slotDuration));
                }

                // 4. تحديث مكان ووقت المريض المتأخر
                int stepsMoved = targetPosition - currentPosition;
                appointment.QueuePosition = targetPosition;
                appointment.ExpectedStartTime = appointment.ExpectedStartTime.Add(TimeSpan.FromMinutes(slotDuration * stepsMoved));

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
            

                await _hubContext.Clients.Group($"schedule_{scheduleId}")
                 .SendAsync("ReceiveQueueUpdate", "A patient has been delayed, and the queue order has changed.");
            





                return new ApiResponse<bool>(true, $"Patient delayed by {stepsMoved} positions automatically based on previous delays.", 200);
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return new ApiResponse<bool>($"An error occurred: {ex.Message}", 500);
            }

        }
        public async Task<ApiResponse<PatientQueueTrackingDto>> GetPatientQueueTrackingAsync(int appointmentId)
        {
            var appointment = await _context.Appointments
              .Include(a => a.DoctorSchedule)
              .FirstOrDefaultAsync(a => a.Id == appointmentId);

            if (appointment == null)
            {
                return new ApiResponse<PatientQueueTrackingDto>("Appointment not found.", 404);
            }

            int scheduleId = appointment.DoctorScheduleId;

            var currentAppointment = await _context.Appointments
              .Where(a => a.DoctorScheduleId == scheduleId &&
                    a.Status == AppointmentStatus.Confirmed)
              .OrderBy(a => a.QueuePosition)
              .FirstOrDefaultAsync();

            int currentServingNumber = currentAppointment?.QueueNumber ?? 0;

            int patientsAhead = await _context.Appointments
              .Where(a => a.DoctorScheduleId == scheduleId &&
                    a.QueuePosition < appointment.QueuePosition &&
                    a.Status == AppointmentStatus.Confirmed)
              .CountAsync();

            var currentTime = DateTime.Now.TimeOfDay;
            TimeSpan timeDifference = appointment.ExpectedStartTime - currentTime;

            double remainingMinutes = timeDifference.TotalMinutes;
            bool isTimePassed = remainingMinutes <= 0;

            var trackingDto = new PatientQueueTrackingDto
            {
                AppointmentId = appointment.Id,
                QueueNumber = appointment.QueueNumber,
                QueuePosition = appointment.QueuePosition,
                ExpectedStartTime = appointment.ExpectedStartTime,
                Status = appointment.Status.ToString(),
                CurrentServingQueueNumber = currentServingNumber,
                PatientsAheadCount = appointment.Status == AppointmentStatus.Completed ? 0 : patientsAhead,

                // جلب مواعيد الدكتور في المستشفى من الـ DoctorSchedule
                ScheduleStartTime = appointment.DoctorSchedule.StartTime,
                ScheduleEndTime = appointment.DoctorSchedule.EndTime,

                RemainingMinutes = isTimePassed ? 0 : Math.Round(remainingMinutes, 1),
                IsTimePassed = isTimePassed
            };

            return new ApiResponse<PatientQueueTrackingDto>(trackingDto, "Queue tracking retrieved successfully.", 200);
        }
    }
}