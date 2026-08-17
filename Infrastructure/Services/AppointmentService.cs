using Application.DTOs.Appointment;
using Application.Interfaces;
using Domain.Common;
using Domain.Entities;
using Domain.Enums;
using Infrastructure.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Org.BouncyCastle.Crypto.Generators;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Infrastructure.Services
{
    public class AppointmentService : IAppointmentService
    {
        private readonly ApplicationDbContext _context;

        private readonly RoleManager<IdentityRole> _roleManager;

        private readonly UserManager<User> _userManager;
        public AppointmentService(ApplicationDbContext context, UserManager<User> userManager, RoleManager<IdentityRole> roleManager)
        {
            _context = context;
            _roleManager = roleManager;
            _userManager = userManager;

        }


        public async Task<ApiResponse<AppointmentDto>> CreateAppointmentAsync(CreateAppointmentDto dto)
        {
            var schedule = await _context.DoctorSchedules
                .Include(s => s.Doctor)
                    .ThenInclude(d => d.User)
                .Include(s => s.Doctor)
                   .ThenInclude(d => d.Clinic)
                .Include(s => s.Appointments)
                .FirstOrDefaultAsync(s =>
                    s.Id == dto.DoctorScheduleId &&
                    s.IsActive);

            if (schedule == null)
            {
                return new ApiResponse<AppointmentDto>("The requested doctor schedule is either inactive or does not exist.",404);
            }

            int currentBookingsCount = schedule.Appointments.Count();

            if (currentBookingsCount >= schedule.MaxPatients)
            {
                return new ApiResponse<AppointmentDto>("This schedule slot is fully booked.",400);
            }

            var patient = await _context.Patients
                .Include(p => p.User)
                .FirstOrDefaultAsync(p =>p.Id == dto.PatientId);

            if (patient == null)
            {
                return new ApiResponse<AppointmentDto>("The specified patient does not exist.",404);
            }

            var hasExistingAppointment =
                await _context.Appointments.AnyAsync(a =>
                    a.DoctorScheduleId == dto.DoctorScheduleId &&
                    a.PatientId == dto.PatientId);

            if (hasExistingAppointment)
            {
                return new ApiResponse<AppointmentDto>(
                    "You already have an appointment booked for this schedule.",
                    400);
            }

            int lastBookingNumber =
                await _context.Appointments
                    .Where(a =>
                        a.DoctorScheduleId == dto.DoctorScheduleId)
                    .MaxAsync(a => (int?)a.QueueNumber) ?? 0;

            int newBookingNumber =
                lastBookingNumber + 1;

            int lastQueuePosition =
                await _context.Appointments
                    .Where(a =>
                        a.DoctorScheduleId == dto.DoctorScheduleId &&
                        a.Status != AppointmentStatus.Cancelled &&
                        a.Status != AppointmentStatus.Completed)
                    .MaxAsync(a => (int?)a.QueuePosition) ?? 0;

            int newQueuePosition =
                lastQueuePosition + 1;

            TimeSpan calculatedExpectedTime =
                schedule.StartTime.Add(
                    TimeSpan.FromMinutes(
                        (newQueuePosition - 1) *
                        schedule.SlotDuration));

            decimal appointmentFee = schedule.Doctor?.ConsultationFee
                                          ?? schedule.Doctor?.Clinic?.DefaultPrice
                                          ?? 100;

            var appointment = new Appointment
            {
                PatientId = dto.PatientId,
                DoctorScheduleId = schedule.Id,
                AppointmentDate = schedule.ScheduleDate,
                ScheduledTime = schedule.StartTime,
                ExpectedStartTime = calculatedExpectedTime,
                QueueNumber = newBookingNumber,
                QueuePosition = newQueuePosition,
                Status = AppointmentStatus.Confirmed,
                Price = appointmentFee,
                PatientNotes = dto.PatientNotes,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = CreatedByRole.Patient
            };

            await _context.Appointments.AddAsync(appointment);

            await _context.SaveChangesAsync();


            var resultDto = new AppointmentDto
            {
                Id = appointment.Id,
                PatientId = appointment.PatientId,
                PatientName = patient.User?.FullName,
                DoctorScheduleId = schedule.Id,
                DoctorId = schedule.DoctorId,
                DoctorName = schedule.Doctor?.User?.FullName,
                AppointmentDate = appointment.AppointmentDate,
                ScheduledTime = appointment.ScheduledTime,
                ExpectedStartTime = appointment.ExpectedStartTime,
                ActualStartTime = appointment.ActualStartTime,
                QueueNumber = appointment.QueueNumber,
                QueuePosition = appointment.QueuePosition,
                Status = appointment.Status.ToString(),
                PatientNotes = appointment.PatientNotes,
                CreatedAt = appointment.CreatedAt,
                CreatedBy = appointment.CreatedBy.ToString()
            };

            return new ApiResponse<AppointmentDto>(resultDto,"Appointment booked successfully.",200);
        }

        public async Task<ApiResponse<Pagination<AppointmentDto>>> GetAllAsync(AppointmentSpecParams specParams)
        {
            var query = _context.Appointments
                .Include(a => a.Patient)
                    .ThenInclude(p => p.User)
                .Include(a => a.DoctorSchedule)
                    .ThenInclude(s => s.Doctor)
                        .ThenInclude(d => d.User)
                .Include(a => a.CreatedByEmployee)
                    .ThenInclude(e => e.User)
                .AsNoTracking()
                .AsQueryable();

            if (specParams.DoctorId.HasValue)
                query = query.Where(a => a.DoctorSchedule.DoctorId == specParams.DoctorId.Value);

            if (specParams.PatientId.HasValue)
                query = query.Where(a => a.PatientId == specParams.PatientId.Value);

            if (specParams.DoctorScheduleId.HasValue)
                query = query.Where(a => a.DoctorScheduleId == specParams.DoctorScheduleId.Value);

            if (specParams.AppointmentDate.HasValue)
                query = query.Where(a => a.AppointmentDate == specParams.AppointmentDate.Value);

            if (specParams.Status.HasValue)
                query = query.Where(a => a.Status == specParams.Status.Value);

            var totalItems = await query.CountAsync();

            var appointments = await query
                .OrderByDescending(a => a.AppointmentDate)
                .ThenBy(a => a.QueueNumber)
                .Skip((specParams.PageIndex - 1) * specParams.PageSize)
                .Take(specParams.PageSize)
                .ToListAsync();

            var dtos = appointments.Select(a => MapToDto(
                a,
                a.Patient?.User?.FullName,
                a.DoctorSchedule?.Doctor?.User?.FullName,
                a.CreatedByEmployee?.User?.FullName,
                a.DoctorSchedule?.DoctorId ?? 0
            )).ToList();

            var paginationResult = new Pagination<AppointmentDto>(
                specParams.PageIndex,
                specParams.PageSize,
                totalItems,
                dtos
            );

            return new ApiResponse<Pagination<AppointmentDto>>(paginationResult, "Appointments retrieved successfully.", 200);
        }
        public async Task<ApiResponse<AppointmentDto>> GetByIdAsync(int id)
        {
            var appointment = await _context.Appointments
                .Include(a => a.Patient)
                    .ThenInclude(p => p.User)
                .Include(a => a.DoctorSchedule)
                    .ThenInclude(s => s.Doctor)
                        .ThenInclude(d => d.User)
                .Include(a => a.CreatedByEmployee)
                    .ThenInclude(e => e.User)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (appointment == null)
            {
                return new ApiResponse<AppointmentDto>("Appointment not found.", 404);
            }

            var dto = MapToDto(
                appointment,
                appointment.Patient?.User?.FullName,
                appointment.DoctorSchedule?.Doctor?.User?.FullName,
                appointment.CreatedByEmployee?.User?.FullName,
                appointment.DoctorSchedule?.DoctorId ?? 0
            );

            return new ApiResponse<AppointmentDto>(dto, "Appointment retrieved successfully.", 200);
        }

        public async Task<ApiResponse<AppointmentDto>> CreateAppointmentByEmployeeAsync(CreateAppointmentByEmployeeDto dto)
        {
            using var transaction =await _context.Database.BeginTransactionAsync();

            try
            {
                var employee = await _context.Employees
                    .Include(e => e.User)
                    .FirstOrDefaultAsync(e =>e.Id == dto.CreatedByEmployeeId);

                if (employee == null)
                {
                    return new ApiResponse<AppointmentDto>("The specified employee does not exist.",404);
                }

                var schedule = await _context.DoctorSchedules
                    .Include(s => s.Doctor)
                        .ThenInclude(d => d.User)
                    .Include(s => s.Doctor)
                        .ThenInclude(d => d.Clinic)
                    .Include(s => s.Appointments)
                    .FirstOrDefaultAsync(s =>
                        s.Id == dto.DoctorScheduleId &&
                        s.IsActive);

                if (schedule == null)
                {
                    return new ApiResponse<AppointmentDto>(
                        "The requested doctor schedule is either inactive or does not exist.",
                        404);
                }

                int currentBookingsCount =schedule.Appointments.Count();

                if (currentBookingsCount >= schedule.MaxPatients)
                {
                    return new ApiResponse<AppointmentDto>("This schedule slot is fully booked.",400);
                }

                var patient = await _context.Patients
                    .Include(p => p.User)
                    .FirstOrDefaultAsync(p =>
                        p.User.PhoneNumber ==
                        dto.PatientPhoneNumber);

                if (patient == null)
                {
                    var newUser = new User
                    {
                        FullName = dto.PatientName,
                        PhoneNumber = dto.PatientPhoneNumber,
                        UserName = dto.PatientPhoneNumber,
                        Email = $"{dto.PatientPhoneNumber}@clinic.local",
                        EmailConfirmed = true
                    };

                    var result =await _userManager.CreateAsync(newUser,"Patient@12345");

                    if (!result.Succeeded)
                    {
                        var errors = string.Join(", ",result.Errors.Select(e => e.Description));

                        return new ApiResponse<AppointmentDto>(errors,400);
                    }

                    
                    patient = new Patient
                    {
                        UserId = newUser.Id
                    };

                    if (!await _roleManager.RoleExistsAsync("Patient"))
                    {
                        await _roleManager.CreateAsync(
                            new IdentityRole("Patient"));
                    }

                    await _userManager.AddToRoleAsync(
                        newUser,
                        "Patient");

                    await _context.Patients.AddAsync(patient);
                    await _context.SaveChangesAsync();

                    patient.User = newUser;
                }

                var hasExistingAppointment =
                    await _context.Appointments.AnyAsync(a =>
                        a.DoctorScheduleId ==
                            dto.DoctorScheduleId &&
                        a.PatientId ==
                            patient.Id);

                if (hasExistingAppointment)
                {
                    return new ApiResponse<AppointmentDto>(
                        "This patient already has an appointment booked for this schedule.",
                        400);
                }

                int lastBookingNumber =
                    await _context.Appointments
                        .Where(a =>
                            a.DoctorScheduleId ==
                            dto.DoctorScheduleId)
                        .MaxAsync(a =>
                            (int?)a.QueueNumber) ?? 0;

                int newBookingNumber =
                    lastBookingNumber + 1;

                int lastQueuePosition =
                    await _context.Appointments
                        .Where(a =>a.DoctorScheduleId ==dto.DoctorScheduleId &&

                            a.Status !=
                            AppointmentStatus.Cancelled &&

                            a.Status !=
                            AppointmentStatus.Completed)
                        .MaxAsync(a =>
                            (int?)a.QueuePosition) ?? 0;

                int newQueuePosition =
                    lastQueuePosition + 1;

                TimeSpan calculatedExpectedTime =
                    schedule.StartTime.Add(
                        TimeSpan.FromMinutes(
                            (newQueuePosition - 1) *
                            schedule.SlotDuration));


                decimal appointmentFee = schedule.Doctor?.ConsultationFee
                                   ?? schedule.Doctor?.Clinic?.DefaultPrice
                                   ?? 100;

                var appointment = new Appointment
                {
                    PatientId = patient.Id,
                    DoctorScheduleId =schedule.Id,
                    AppointmentDate =schedule.ScheduleDate,
                    ScheduledTime =schedule.StartTime,
                    ExpectedStartTime =calculatedExpectedTime,
                    QueueNumber =newBookingNumber,
                    QueuePosition =newQueuePosition,
                    Status =AppointmentStatus.Confirmed,
                    PatientNotes =dto.PatientNotes,
                    CreatedAt =DateTime.UtcNow,
                    CreatedBy =CreatedByRole.Employee,
                    CreatedByEmployeeId =dto.CreatedByEmployeeId
                };

                await _context.Appointments.AddAsync(
                    appointment);

                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                var resultDto = MapToDto(
                    appointment,
                    patient.User?.FullName,
                    schedule.Doctor?.User?.FullName,
                    employee.User?.FullName,
                    schedule.DoctorId
                );

                return new ApiResponse<AppointmentDto>(
                    resultDto,
                    "Appointment booked successfully by employee.",
                    201);
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                var innerMessage = ex.InnerException?.Message ?? ex.Message;
                return new ApiResponse<AppointmentDto>(innerMessage, 500);
            }
        }


        public async Task<ApiResponse<bool>> DeleteAppointmentAsync(
            int appointmentId)
        {
            using var transaction =
                await _context.Database.BeginTransactionAsync();

            try
            {
                var appointmentToDelete =
                    await _context.Appointments
                        .Include(a => a.DoctorSchedule)
                        .Include(a => a.Visit)
                        .FirstOrDefaultAsync(a =>
                            a.Id == appointmentId);

                if (appointmentToDelete == null)
                {
                    return new ApiResponse<bool>(
                        "Appointment not found.",
                        404);
                }

                if (appointmentToDelete.Visit != null)
                {
                    return new ApiResponse<bool>(
                        "Cannot delete the appointment because it has an associated visit.",
                        400);
                }
                if (appointmentToDelete.Status != AppointmentStatus.Confirmed)
                {
                    return new ApiResponse<bool>(
                        "Only confirmed appointments can be deleted.",
                        400);
                }


                int deletedQueuePosition =
                    appointmentToDelete.QueuePosition;

                int scheduleId =
                    appointmentToDelete.DoctorScheduleId;

                int slotDuration =
                    appointmentToDelete
                        .DoctorSchedule
                        .SlotDuration;

                _context.Appointments.Remove(appointmentToDelete);


                var subsequentAppointments =
                    await _context.Appointments
                        .Where(a =>
                            a.DoctorScheduleId ==
                                scheduleId &&

                            a.QueuePosition >
                                deletedQueuePosition &&

                            a.Status !=
                                AppointmentStatus.Cancelled &&

                            a.Status !=
                                AppointmentStatus.Completed)
                        .OrderBy(a =>
                            a.QueuePosition)
                        .ToListAsync();


                foreach (var nextAppointment
                    in subsequentAppointments)
                {
                    nextAppointment.QueuePosition--;

                    nextAppointment.ExpectedStartTime =
                        nextAppointment
                            .ExpectedStartTime
                            .Subtract(
                                TimeSpan.FromMinutes(
                                    slotDuration));
                }


                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                return new ApiResponse<bool>(
                    true,
                    "Appointment deleted and queue re-indexed successfully.",
                    200);
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();

                return new ApiResponse<bool>(
                    $"An error occurred while deleting the appointment: {ex.Message}",
                    500);
            }
        }
        public async Task<ApiResponse<LatestAppointmentDetailsDto>> GetLatestAppointmentByPatientIdAsync(int patientId)
        {
            var patientExists = await _context.Patients.AnyAsync(p => p.Id == patientId);
            if (!patientExists)
            {
                return new ApiResponse<LatestAppointmentDetailsDto>("The specified patient does not exist.", 404);
            }

            var currentDate = DateOnly.FromDateTime(DateTime.UtcNow);
            var currentTime = DateTime.UtcNow.TimeOfDay;

            var upcomingAppointment = await _context.Appointments
                .Include(a => a.Patient)
                    .ThenInclude(p => p.User)
                .Include(a => a.DoctorSchedule)
                    .ThenInclude(s => s.Doctor)
                        .ThenInclude(d => d.User)
                .Include(a => a.DoctorSchedule)
                .ThenInclude(s => s.Doctor)
                .ThenInclude(d => d.Clinic)
                .Where(a => a.PatientId == patientId &&
                a.Status != AppointmentStatus.Cancelled &&
                a.Status != AppointmentStatus.Completed &&
                (a.AppointmentDate > currentDate ||
                (a.AppointmentDate == currentDate && a.ExpectedStartTime > currentTime)))
                            .OrderBy(a => a.AppointmentDate)
                                 .ThenBy(a => a.ExpectedStartTime)
                 .FirstOrDefaultAsync();

            if (upcomingAppointment == null)
            {
                return new ApiResponse<LatestAppointmentDetailsDto>("No upcoming appointments found for this patient.", 404);
            }

            string appointmentState = "Upcoming";

            var resultDto = new LatestAppointmentDetailsDto
            {
                AppointmentId = upcomingAppointment.Id,
                AppointmentDate = upcomingAppointment.AppointmentDate,
                ScheduledTime = upcomingAppointment.ScheduledTime,
                ExpectedStartTime = upcomingAppointment.ExpectedStartTime,
                Status = upcomingAppointment.Status.ToString(),
                AppointmentState = appointmentState,
                PatientNotes = upcomingAppointment.PatientNotes,
                DoctorId = upcomingAppointment.DoctorSchedule?.DoctorId ?? 0,
                DoctorName = upcomingAppointment.DoctorSchedule?.Doctor?.User?.FullName,
                ClinicName = upcomingAppointment.DoctorSchedule?.Doctor?.Clinic?.Name
            };

            return new ApiResponse<LatestAppointmentDetailsDto>(resultDto, "Upcoming appointment retrieved successfully.", 200);
        }
        // Helper Private Method to eliminate code duplication
        private static AppointmentDto MapToDto(Appointment appointment, string? patientName, string? doctorName, string? employeeName, int doctorId)
        {
            return new AppointmentDto
            {
                Id = appointment.Id,
                PatientId = appointment.PatientId,
                PatientName = patientName,
                DoctorScheduleId = appointment.DoctorScheduleId,
                DoctorId = doctorId,
                DoctorName = doctorName,
                AppointmentDate = appointment.AppointmentDate,
                ScheduledTime = appointment.ScheduledTime,
                ExpectedStartTime = appointment.ExpectedStartTime,
                ActualStartTime = appointment.ActualStartTime,
                QueueNumber = appointment.QueueNumber,
                Status = appointment.Status.ToString(),
                PatientNotes = appointment.PatientNotes,
                CreatedAt = appointment.CreatedAt,
                CreatedBy = appointment.CreatedBy.ToString(),
                CreatedByEmployeeId = appointment.CreatedByEmployeeId,
                CreatedByEmployeeName = employeeName
            };
        }
    }
}
