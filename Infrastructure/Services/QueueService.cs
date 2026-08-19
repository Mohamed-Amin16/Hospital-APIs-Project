using Application.Auth;
using Application.DTOs.Appointment;
using Application.DTOs.Common;
using Application.DTOs.Queue;
using Application.Interfaces;
using Domain.Common;
using Domain.Entities;
using Domain.Enums;
using Infrastructure.Data;
using Infrastructure.Hubs;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Services
{
    public class QueueService : IQueueService
    {
        private readonly ApplicationDbContext _context;
        private readonly IHubContext<QueueHub> _hubContext;
        private readonly IEmailService _emailService;

        public QueueService(ApplicationDbContext context, IHubContext<QueueHub> hubContext, IEmailService emailService)
        {
            _context = context;
            _hubContext = hubContext;
            _emailService = emailService;
        }

        public async Task<ApiResponse<Pagination<QueueDto>>> GetQueueByScheduleIdAsync(int doctorScheduleId, PaginationParams param)
        {
            var scheduleExists = await _context.DoctorSchedules
                .AnyAsync(s => s.Id == doctorScheduleId);

            if (!scheduleExists)
            {
                return new ApiResponse<Pagination<QueueDto>>("Doctor schedule not found.", 404);
            }

            var query = _context.Appointments
                .Include(a => a.Patient)
                    .ThenInclude(p => p.User)
                .Where(a => a.DoctorScheduleId == doctorScheduleId &&
                      a.Status != AppointmentStatus.Cancelled)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(param.SearchTerm))
            {
                var searchTerm = param.SearchTerm.Trim();
                query = query.Where(a => a.Patient != null &&
                                     a.Patient.User != null &&
                                     a.Patient.User.FullName.Contains(searchTerm));
            }

            int totalCount = await query.CountAsync();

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
            (a.Status == AppointmentStatus.InProgress || a.Status == AppointmentStatus.pending))
                .AsNoTracking()
                .FirstOrDefaultAsync();

            if (currentAppointment == null)
            {
                currentAppointment = await _context.Appointments
                    .Include(a => a.Patient)
                        .ThenInclude(p => p.User)
                    .Where(a => a.DoctorScheduleId == doctorScheduleId &&
                                  a.Status == AppointmentStatus.Confirmed)
                    .OrderBy(a => a.QueuePosition)
                    .AsNoTracking()
                    .FirstOrDefaultAsync();
            }

            if (currentAppointment == null)
            {
                return new ApiResponse<QueueDto>("No patients currently in the queue or session.", 404);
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
                    .Include(a => a.Patient)
                        .ThenInclude(p => p.User)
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
                int currentPosition = appointment.QueuePosition;

                var actualStartTime = DateTime.UtcNow;
                appointment.ActualStartTime = actualStartTime;
                appointment.Status = AppointmentStatus.InProgress;

                // التعامل مع فارق الوقت باستخدام TimeSpan بناءً على الـ DateTime
                TimeSpan timeDifference = actualStartTime - appointment.ExpectedStartTime;

                var subsequentAppointments = await _context.Appointments
                    .Where(a => a.DoctorScheduleId == scheduleId &&
                                  a.QueuePosition > currentPosition &&
                                  a.Status != AppointmentStatus.Cancelled &&
                                  a.Status != AppointmentStatus.Completed &&
                                  a.Status != AppointmentStatus.InProgress &&
                a.Status != AppointmentStatus.pending)
                    .OrderBy(a => a.QueuePosition)
                    .ToListAsync();

                foreach (var nextAppointment in subsequentAppointments)
                {
                    nextAppointment.QueuePosition--;
                    nextAppointment.ExpectedStartTime = nextAppointment.ExpectedStartTime.Add(timeDifference);
                    if (nextAppointment.Patient?.User != null)
                    {
                        string message = $"تم تحديث طابور الانتظار. رقم دورك الحالي هو {nextAppointment.QueueNumber}، والوقت المتوقع لدخولك أصبح {nextAppointment.ExpectedStartTime:HH:mm}.";
                        await CreateNotificationAsync(nextAppointment.Patient.User.Id, message);
                    }
                }

                if (appointment.Patient?.User != null)
                {
                    string message = $"لقد بدأت جلستك الطبية الآن (دورك رقم {appointment.QueueNumber})، تفضل بالدخول للعيادة.";
                    await CreateNotificationAsync(appointment.Patient.User.Id, message);
                }

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                await _hubContext.Clients.Group($"schedule_{scheduleId}")
                    .SendAsync("ReceiveQueueUpdate", "A patient has been entered the clinic (In Progress), and the queue has been updated.");

                return new ApiResponse<bool>(true, "Patient session started successfully.", 200);
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return new ApiResponse<bool>($"An error occurred: {ex.Message}", 500);
            }
        }

        public async Task<ApiResponse<bool>> CompletePatientSessionAsync(int appointmentId)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var appointment = await _context.Appointments
                    .Include(a => a.DoctorSchedule)
                    .Include(a => a.Patient)
                         .ThenInclude(p => p.User)
                    .FirstOrDefaultAsync(a => a.Id == appointmentId);

                if (appointment == null)
                {
                    return new ApiResponse<bool>("Appointment not found.", 404);
                }

                if (appointment.Status != AppointmentStatus.pending)
                {
                    return new ApiResponse<bool>("Only in-progress appointments can be completed.", 400);
                }

                int scheduleId = appointment.DoctorScheduleId;
                int slotDuration = appointment.DoctorSchedule.SlotDuration;

                appointment.Status = AppointmentStatus.Completed;

                var subsequentAppointments = await _context.Appointments
                    .Include(a => a.Patient)
                        .ThenInclude(p => p.User)
                    .Where(a => a.DoctorScheduleId == scheduleId &&
                                  a.Status == AppointmentStatus.Confirmed)
                    .OrderBy(a => a.QueuePosition)
                    .ToListAsync();

                if (subsequentAppointments.Any())
                {
                    var currentCompletionTime = DateTime.UtcNow;
                    var firstWaitingAppointment = subsequentAppointments.First();
                    TimeSpan timeDifference = currentCompletionTime - firstWaitingAppointment.ExpectedStartTime;

                    foreach (var nextAppt in subsequentAppointments)
                    {
                        var newExpectedTime = nextAppt.ExpectedStartTime.Add(timeDifference);

                        if (newExpectedTime < currentCompletionTime)
                        {
                            newExpectedTime = currentCompletionTime;
                        }

                        nextAppt.ExpectedStartTime = newExpectedTime;

                        if (nextAppt.Patient?.User != null)
                        {
                            string waitingMessage = $"تم تحديث جدول الانتظار. أصبح الوقت المتوقع لدخولك هو {nextAppt.ExpectedStartTime:HH:mm}.";
                            await CreateNotificationAsync(nextAppt.Patient.User.Id, waitingMessage);
                        }
                    }
                }

                if (appointment.Patient?.User != null)
                {
                    string completedMessage = "لقد انتهت جلستك الطبية بنجاح. نتمنى لك الشفاء العاجل!";
                    await CreateNotificationAsync(appointment.Patient.User.Id, completedMessage);
                }

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                await _hubContext.Clients.Group($"schedule_{scheduleId}")
                    .SendAsync("ReceiveQueueUpdate", "The session has been completed, and the queue schedule has been adjusted.");

                return new ApiResponse<bool>(true, "Patient session completed and queue adjusted successfully.", 200);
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
                    .Include(a => a.Patient)
                        .ThenInclude(p => p.User)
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

                int delaySteps = (appointment.DelayCount == 0) ? 3 : 5;
                appointment.DelayCount++;

                int maxPosition = await _context.Appointments
                    .Where(a => a.DoctorScheduleId == scheduleId &&
                          a.Status != AppointmentStatus.Cancelled &&
                          a.Status != AppointmentStatus.Completed &&
                          a.Status != AppointmentStatus.InProgress)
                    .MaxAsync(a => (int?)a.QueuePosition) ?? currentPosition;

                if (currentPosition >= maxPosition)
                {
                    return new ApiResponse<bool>("Patient is already at the end of the queue.", 400);
                }

                int targetPosition = currentPosition + delaySteps;
                if (targetPosition > maxPosition)
                {
                    targetPosition = maxPosition;
                }

                int stepsMoved = targetPosition - currentPosition;
                if (stepsMoved <= 0)
                {
                    return new ApiResponse<bool>("Unable to delay the patient further.", 400);
                }

                var affectedAppointments = await _context.Appointments
                    .Include(a => a.Patient)
                        .ThenInclude(p => p.User)
                    .Where(a => a.DoctorScheduleId == scheduleId &&
                          a.QueuePosition > currentPosition &&
                          a.QueuePosition <= targetPosition &&
                          a.Id != appointment.Id &&
                          a.Status != AppointmentStatus.Cancelled &&
                          a.Status != AppointmentStatus.Completed &&
                          a.Status != AppointmentStatus.InProgress)
                    .OrderBy(a => a.QueuePosition)
                    .ToListAsync();

                foreach (var appt in affectedAppointments)
                {
                    appt.QueuePosition--;
                    appt.ExpectedStartTime = appt.ExpectedStartTime.AddMinutes(-slotDuration);

                    if (appt.Patient?.User != null)
                    {
                        string advanceMessage = $"تم تحديث دورك في الطابور لتأخير مريض قبلك. أصبح رقم دورك {appt.QueueNumber}، والوقت المتوقع لدخولك هو {appt.ExpectedStartTime:HH:mm}.";
                        await CreateNotificationAsync(appt.Patient.User.Id, advanceMessage);
                    }
                }

                appointment.QueuePosition = targetPosition;
                appointment.ExpectedStartTime = appointment.ExpectedStartTime.AddMinutes(slotDuration * stepsMoved);

                if (appointment.Patient?.User != null)
                {
                    string delayMessage = $"تم تأخير موعدك بناءً على طلبك أو التحديثات. أصبح رقم دورك الجديد {appointment.QueueNumber}، والوقت المتوقع لدخولك هو {appointment.ExpectedStartTime:HH:mm}.";
                    await CreateNotificationAsync(appointment.Patient.User.Id, delayMessage);
                }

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
                .AsNoTracking()
                .FirstOrDefaultAsync(a => a.Id == appointmentId);

            if (appointment == null)
            {
                return new ApiResponse<PatientQueueTrackingDto>("Appointment not found.", 404);
            }

            int scheduleId = appointment.DoctorScheduleId;

            var queueInfo = await _context.Appointments
                .Where(a => a.DoctorScheduleId == scheduleId &&
           (a.Status == AppointmentStatus.Confirmed ||
            a.Status == AppointmentStatus.InProgress ||
            a.Status == AppointmentStatus.pending))
                .GroupBy(a => 1)
                .Select(g => new
                {
                    CurrentServingNumber = g.Where(a => a.Status == AppointmentStatus.InProgress)
                                          .OrderBy(a => a.QueuePosition)
                                          .Select(a => (int?)a.QueueNumber)
                                          .FirstOrDefault()
                                          ?? g.Where(a => a.Status == AppointmentStatus.Confirmed)
                                              .OrderBy(a => a.QueuePosition)
                                              .Select(a => (int?)a.QueueNumber)
                                              .FirstOrDefault() ?? 0,
                    PatientsAhead = g.Count(a => a.QueuePosition < appointment.QueuePosition && a.Status == AppointmentStatus.Confirmed)
                })
                .FirstOrDefaultAsync();

            int currentServingNumber = queueInfo?.CurrentServingNumber ?? 0;
            int patientsAhead = queueInfo?.PatientsAhead ?? 0;

            var currentTime = DateTime.UtcNow;
            TimeSpan timeDifference = appointment.ExpectedStartTime - currentTime;
            double remainingMinutes = timeDifference.TotalMinutes;

            bool isTimePassed = remainingMinutes <= 0 ||
                                  appointment.Status == AppointmentStatus.Completed ||
                                  appointment.Status == AppointmentStatus.InProgress;

            var trackingDto = new PatientQueueTrackingDto
            {
                AppointmentId = appointment.Id,
                AppointmentDate = appointment.AppointmentDate,
                QueueNumber = appointment.QueueNumber,
                QueuePosition = appointment.QueuePosition,
                ExpectedStartTime = appointment.ExpectedStartTime,
                Status = appointment.Status.ToString(),
                CurrentServingQueueNumber = currentServingNumber,
                PatientsAheadCount = (appointment.Status == AppointmentStatus.Completed || appointment.Status == AppointmentStatus.Cancelled) ? 0 : patientsAhead,

                ScheduleStartTime = appointment.DoctorSchedule.StartTime, // أو ربطه بالـ Schedule الخاص بالدكتور حسب نوع البيانات لديه
                ScheduleEndTime = appointment.DoctorSchedule.EndTime,
                RemainingMinutes = isTimePassed ? 0 : Math.Round(remainingMinutes, 1),
                IsTimePassed = isTimePassed
            };

            return new ApiResponse<PatientQueueTrackingDto>(trackingDto, "Queue tracking retrieved successfully.", 200);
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

            try
            {
                var user = await _context.Users.FindAsync(userId);
                if (user != null && !string.IsNullOrEmpty(user.Email))
                {
                    string subject = "إشعار جديد من مستشفى Full Health";
                    string websiteUrl = "https://hospital-syetem.vercel.app/";

                    string htmlBody = $@"
                <div dir='rtl' style='font-family: Arial, sans-serif; padding: 20px; border: 1px solid #ddd; border-radius: 8px; background-color: #f9f9f9;'>
                    <h2 style='color: #2c3e50; text-align: center;'>مستشفى Full Health</h2>
                    <hr style='border: none; border-top: 1px solid #ddd; margin-bottom: 20px;' />
                    
                    <p>مرحباً <b>{user.FullName ?? user.UserName ?? "عزيزنا المريض"}</b>،</p>
                    <p style='font-size: 16px; color: #333;'>{message}</p>
                    
                    <div style='text-align: center; margin: 30px 0;'>
                        <a href='{websiteUrl}' style='background-color: #007bff; color: white; padding: 12px 25px; text-decoration: none; border-radius: 5px; font-size: 16px; font-weight: bold; display: inline-block;'>
                            الانتقال إلى المنصة
                        </a>
                    </div>
                    
                    <p style='color: #555; font-size: 14px;'>أو يمكنك نسخ الرابط التالي ولصقه في متصفحك:</p>
                    <p style='word-break: break-all; color: #007bff; font-size: 12px;'>{websiteUrl}</p>
                    
                    <hr style='border: none; border-top: 1px solid #eee; margin-top: 20px;' />
                    <p style='font-size: 12px; color: #888; text-align: center;'>هذه رسالة تلقائية من مستشفى Full Health، يرجى عدم الرد مباشرة على هذا البريد.</p>
                </div>";

                    await _emailService.SendEmailAsync(user.Email, subject, htmlBody);
                }
            }
            catch (Exception)
            {
                // تجاهل خطأ الإيميل لتجنب تعطيل الخدمة الأساسية للطابور
            }
        }
    }
}