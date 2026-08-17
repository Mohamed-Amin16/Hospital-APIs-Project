using Application.DTOs.Doctor;
using Application.DTOs.Employee;
using Application.Interfaces;
using Domain.Entities;
using Infrastructure.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

public class AssistantService : IAssistantService
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<User> _userManager;

    public AssistantService(ApplicationDbContext context, UserManager<User> userManager)
    {
        _context = context;
        _userManager = userManager;
    }
    public async Task<bool> AssignAssistantToDoctorAsync(int doctorId, int employeeId)
    {
        var doctor = await _context.Doctors.FindAsync(doctorId);
        if (doctor == null) return false;

        var employeeExists = await _context.Employees.AnyAsync(e => e.Id == employeeId);
        if (!employeeExists) return false;

        doctor.EmployeeId = employeeId;

        _context.Doctors.Update(doctor);
        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<bool> RemoveAssistantFromDoctorAsync(int doctorId)
    {
        var doctor = await _context.Doctors.FindAsync(doctorId);
        if (doctor == null) return false;

        doctor.EmployeeId = null;

        _context.Doctors.Update(doctor);
        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<IReadOnlyList<DoctorDto>> GetDoctorsByAssistantAsync(int employeeId)
    {
        var employee = await _context.Employees
            .Include(e => e.User)
            .Include(e => e.ManagedDoctors)
                .ThenInclude(d => d.User)
            .Include(e => e.ManagedDoctors)
                .ThenInclude(d => d.Clinic)
            .FirstOrDefaultAsync(e => e.Id == employeeId);

        if (employee == null) return null;

        var doctorDtos = employee.ManagedDoctors.Select(d => new DoctorDto
        {
            Id = d.Id,
            UserId = d.UserId,
            ClinicId = d.ClinicId,

            ClinicName = d.Clinic != null ? d.Clinic.Name : null,

            Name = d.Name,
            ConsultationFee = d.ConsultationFee,
            Bio = d.Bio,
            IsActive = d.IsActive,
            SpecializationDetail = d.SpecializationDetail,

            Email = d.User != null ? d.User.Email : null,
            PhoneNumber = d.User != null ? d.User.PhoneNumber : null,
            Picture = d.User != null ? d.User.Picture : null!
        }).ToList();
        return doctorDtos;
    }
    public async Task<IReadOnlyList<EmployeeAssist>> GetEmployeesByRoleAssistantAsync()
    {
        var usersWithAssistantRole = await _userManager.GetUsersInRoleAsync("Assistant");
        var userIds = usersWithAssistantRole.Select(u => u.Id).ToList();

        var employees = await _context.Employees
            .Include(e => e.User)
            .Where(e => userIds.Contains(e.UserId))
            .ToListAsync();

        var employeeDtos = employees.Select(e => new EmployeeAssist
        {
            Id = e.Id,
            UserId = e.UserId,
            HireDate = e.HireDate,
            Salary = e.Salary,
            IsActive = e.IsActive,
            Name = e.User != null ? e.User.FullName : null
        }).ToList();

        return employeeDtos;
    }
    public async Task<IReadOnlyList<DoctorWithAssistantDto>> GetAllDoctorsWithFilterAsync(bool? hasAssistant)
    {
        var query = _context.Doctors
            .Include(d => d.User)
            .Include(d => d.Clinic)
            .Include(d => d.Assistant)
                .ThenInclude(a => a.User)
            .AsQueryable();

        if (hasAssistant.HasValue)
        {
            if (hasAssistant.Value)
            {
                query = query.Where(d => d.EmployeeId != null);
            }
            else
            {
                query = query.Where(d => d.EmployeeId == null);
            }
        }

        var doctors = await query.ToListAsync();

        var doctorDtos = doctors.Select(d => new DoctorWithAssistantDto
        {
            Id = d.Id,
            UserId = d.UserId,
            ClinicId = d.ClinicId,
            ClinicName = d.Clinic != null ? d.Clinic.Name : null,
            Name = d.Name,
            ConsultationFee = d.ConsultationFee,
            Bio = d.Bio,
            IsActive = d.IsActive,
            SpecializationDetail = d.SpecializationDetail,
            Email = d.User != null ? d.User.Email : null,
            PhoneNumber = d.User != null ? d.User.PhoneNumber : null,
            Picture = d.User != null ? d.User.Picture : null!,

            AssistantId = d.EmployeeId,
            AssistantName = d.Assistant != null && d.Assistant.User != null ? d.Assistant.User.FullName : null
        }).ToList();

        return doctorDtos;
    }
}