
using Application.DTOs;
using Application.DTOs.Auth;
using Application.DTOs.Contact;
using Application.Interfaces;
using Domain.Common;
using Domain.Entities;
using Infrastructure.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Security.Claims;
using System.Text;

namespace Application.Auth
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<User> _userManager;
        private readonly IConfiguration _configuration;
        private readonly IEmailSservicee _emailService;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly ApplicationDbContext _context;
        public AuthService(UserManager<User> userManager, IConfiguration configuration,

            RoleManager<IdentityRole> roleManager, IEmailSservicee emailService
            , ApplicationDbContext context)
        {
            _userManager = userManager;
            _configuration = configuration;
            _emailService = emailService;
            _roleManager = roleManager;
            _context = context;
        }

        public async Task<AuthResponseDto> RegisterPatientAsync(RegisterDto dto)
        {
            var existingEmail = await _userManager.FindByEmailAsync(dto.Email);
            if (existingEmail != null)
            {
                if (!existingEmail.EmailConfirmed)
                {
                    if (!string.IsNullOrEmpty(dto.PhoneNumber))
                    {
                        var phoneOwner = await _userManager.Users
                            .FirstOrDefaultAsync(u => u.PhoneNumber == dto.PhoneNumber);

                        if (phoneOwner != null && phoneOwner.Id != existingEmail.Id)
                        {
                            return new AuthResponseDto
                            {
                                IsSuccess = false,
                                StatusCode = 400,
                                Message = "This phone number is already registered by another user"
                            };
                        }
                    }

                    existingEmail.FullName = dto.FullName;
                    existingEmail.PhoneNumber = dto.PhoneNumber;
                    existingEmail.BirthDate = dto.BirthDate;

                    var newCode = new Random().Next(100000, 999999).ToString();
                    existingEmail.VerificationCode = newCode;
                    existingEmail.CodeExpiresAt = DateTime.UtcNow.AddMinutes(10);

                    await _userManager.UpdateAsync(existingEmail);

                    if (!await _userManager.IsInRoleAsync(existingEmail, "Patient"))
                    {
                        await _userManager.AddToRoleAsync(existingEmail, "Patient");
                    }

                    // التأكد من وجود سجل Patient مرتبط بهذا المستخدم أو إنشاؤه إذا لمש يوجد
                    // (افترض أن لديك _context للـ DbContext الخاص بك)
                    var existingPatient = await _context.Patients.FirstOrDefaultAsync(p => p.UserId == existingEmail.Id);
                    if (existingPatient == null)
                    {
                        var patient = new Patient
                        {
                            UserId = existingEmail.Id
                            // يمكنك إضافة أي خصائص أخرى إن وجدت في الـ DTO
                        };
                        _context.Patients.Add(patient);
                        await _context.SaveChangesAsync();
                    }

                    var resendSubject = "رمز التحقق الجديد لحسابك";
                    var resendHtml = $@"<div style='font-family: Arial, sans-serif; padding: 20px; border: 1px solid #e0e0e0; border-radius: 8px; max-width: 500px; margin: auto;'>    <h2 style='color: #2c3e50; text-align: center;'>مرحباً بك في نظام المستشفى</h2>    <p style='font-size: 16px; color: #555;'>كود التحقق الجديد الخاص بك هو:</p>    <div style='text-align: center; margin: 20px 0;'>        <span style='font-size: 24px; font-weight: bold; color: #2c3e50; background: #f1f1f1; padding: 12px 24px; border-radius: 6px; display: inline-block; letter-spacing: 4px;'>{newCode}</span>    </div>    <p style='font-size: 14px; color: #888; text-align: center;'>هذا الكود صالح لمدة 10 دقائق فقط.</p></div>";

                    await _emailService.SendEmailAsync(dto.Email, resendSubject, resendHtml);

                    return new AuthResponseDto
                    {
                        IsSuccess = true,
                        StatusCode = 200,
                        Message = "تم تحديث بياناتك وإرسال كود تحقق جديد إلى بريدك."
                    };
                }

                return new AuthResponseDto
                {
                    IsSuccess = false,
                    StatusCode = 400,
                    Message = "This email is already registered and verified"
                };
            }

            if (!string.IsNullOrEmpty(dto.PhoneNumber))
            {
                var existingPhone = await _userManager.Users
                    .FirstOrDefaultAsync(u => u.PhoneNumber == dto.PhoneNumber);

                if (existingPhone != null)
                {
                    return new AuthResponseDto
                    {
                        IsSuccess = false,
                        StatusCode = 400,
                        Message = "This phone number is already registered"
                    };
                }
            }

            var random = new Random();
            var verificationCode = random.Next(100000, 999999).ToString();

            var user = new User
            {
                UserName = dto.Email,
                Email = dto.Email,
                FullName = dto.FullName,
                PhoneNumber = dto.PhoneNumber,
                BirthDate = dto.BirthDate,
                EmailConfirmed = false,
                VerificationCode = verificationCode,
                CodeExpiresAt = DateTime.UtcNow.AddMinutes(10)
            };

            var result = await _userManager.CreateAsync(user, dto.Password);

            if (!result.Succeeded)
            {
                var errors = string.Join(" | ", result.Errors.Select(e => e.Description));
                return new AuthResponseDto
                {
                    IsSuccess = false,
                    StatusCode = 400,
                    Message = errors
                };
            }

            var roleResult = await _userManager.AddToRoleAsync(user, "Patient");
            if (!roleResult.Succeeded)
            {
                var roleErrors = string.Join(" | ", roleResult.Errors.Select(e => e.Description));
                return new AuthResponseDto
                {
                    IsSuccess = false,
                    StatusCode = 400,
                    Message = $"Failed to assign role: {roleErrors}"
                };
            }

            var patientProfile = new Patient
            {
                UserId = user.Id,
            };

            _context.Patients.Add(patientProfile);
            await _context.SaveChangesAsync();

            var subject = "رمز التحقق لحسابك في المستشفى";
            var htmlMessage = $@"<div style='font-family: Arial, sans-serif; padding: 20px; border: 1px solid #e0e0e0; border-radius: 8px; max-width: 500px; margin: auto;'>    <h2 style='color: #2c3e50; text-align: center;'>مرحباً بك في نظام المستشفى</h2>    <p style='font-size: 16px; color: #555;'>كود التحقق الخاص بك هو:</p>    <div style='text-align: center; margin: 20px 0;'>        <span style='font-size: 24px; font-weight: bold; color: #2c3e50; background: #f1f1f1; padding: 12px 24px; border-radius: 6px; display: inline-block; letter-spacing: 4px;'>{verificationCode}</span>    </div>    <p style='font-size: 14px; color: #888; text-align: center;'>هذا الكود صالح لمدة 10 دقائق فقط. يرجى عدم مشاركته مع أحد.</p></div>";

            await _emailService.SendEmailAsync(dto.Email, subject, htmlMessage);

            return new AuthResponseDto
            {
                IsSuccess = true,
                StatusCode = 201,
                Message = "Registration successful. Please check your email for the verification code.",
                Token = null
            };
        }
        public async Task<AuthResponseDto> VerifyEmailAsync(VerifyEmailDto dto)
        {
            var user = await _userManager.FindByEmailAsync(dto.Email);
            if (user == null)
            {
                return new AuthResponseDto
                {
                    IsSuccess = false,
                    StatusCode = 400,
                    Message = "الحساب غير موجود"
                };
            }

            if (user.VerificationCode != dto.Code || user.CodeExpiresAt < DateTime.UtcNow)
            {
                return new AuthResponseDto
                {
                    IsSuccess = false,
                    StatusCode = 400,
                    Message = "كود التحقق غير صحيح أو انتهت صلاحيته"
                };
            }

            user.EmailConfirmed = true;
            user.VerificationCode = null;
            user.CodeExpiresAt = null;
            await _userManager.UpdateAsync(user);

            var token = await GenerateJwtToken(user); // أو _tokenService.CreateTokenAsync(user) حسب هيلكتك

            return new AuthResponseDto
            {
                IsSuccess = true,
                StatusCode = 200,
                Message = "تم تفعيل البريد الإلكتروني بنجاح، وتم تسجيل الدخول تلقائياً",
                Token = token 
            };
        }
        public async Task<AuthResponseDto> LoginAsync(LoginDto dto)
        {
            User? user = null;

            if (dto.Email.Contains("@"))
            {
                user = await _userManager.FindByEmailAsync(dto.Email);
            }
            else
            {
                user = await _userManager.Users
                    .FirstOrDefaultAsync(u => u.PhoneNumber == dto.Email);
            }

            if (user == null)
            {
                return new AuthResponseDto
                {
                    IsSuccess = false,
                    StatusCode = 401,
                    Message = "Invalid email/phone or password"
                };
            }
            if (!user.EmailConfirmed)
            {
                return new AuthResponseDto
                {
                    IsSuccess = false,
                    StatusCode = 401, 
                    Message = "Invalid email/phone or password"
                };
            }

            var isPasswordValid = await _userManager.CheckPasswordAsync(user, dto.Password);
            if (!isPasswordValid)
            {
                return new AuthResponseDto
                {
                    IsSuccess = false,
                    StatusCode = 401,
                    Message = "Invalid email/phone or password"
                };
            }

            var token = await GenerateJwtToken(user);

            return new AuthResponseDto
            {
                IsSuccess = true,
                StatusCode = 200,
                Message = "Login successful",
                Token = token
            };
        }
        public async Task<AuthResponseDto> RegisterDoctorAsync(RegisterDoctorDto dto)
        {
            var clinicExists = await _context.Clinics.AnyAsync(c => c.Id == dto.ClinicId);
            if (!clinicExists)
            {
                return new AuthResponseDto
                {
                    IsSuccess = false,
                    StatusCode = 400,
                    Message = "The specified clinic does not exist."
                };
            }
            var existingEmail = await _userManager.FindByEmailAsync(dto.Email);
            if (existingEmail != null)
            {
                return new AuthResponseDto { IsSuccess = false, StatusCode = 400, Message = "This email is already registered" };
            }

            if (!string.IsNullOrEmpty(dto.PhoneNumber))
            {
                var existingPhone = await _userManager.Users.FirstOrDefaultAsync(u => u.PhoneNumber == dto.PhoneNumber);
                if (existingPhone != null)
                {
                    return new AuthResponseDto { IsSuccess = false, StatusCode = 400, Message = "This phone number is already registered" };
                }
            }

            var user = new User
            {
                UserName = dto.Email,
                Email = dto.Email,
                FullName = dto.FullName,
                PhoneNumber = dto.PhoneNumber,
                BirthDate = dto.BirthDate,
                EmailConfirmed = true
            };

            var result = await _userManager.CreateAsync(user, dto.Password);

            if (!result.Succeeded)
            {
                var errors = string.Join(" | ", result.Errors.Select(e => e.Description));
                return new AuthResponseDto { IsSuccess = false, StatusCode = 400, Message = errors };
            }

            user.Doctor = new Doctor
            {
                UserId = user.Id,
                ClinicId = dto.ClinicId,
                Name = dto.FullName,
                IsActive = true,
                ConsultationFee = 0,
                Bio = string.Empty,
                SpecializationDetail = string.Empty
            };

            await _userManager.UpdateAsync(user);
            if (!await _roleManager.RoleExistsAsync("Doctor"))
            {
                await _roleManager.CreateAsync(new IdentityRole("Doctor"));
            }

            await _userManager.AddToRoleAsync(user, "Doctor");

            return new AuthResponseDto
            {
                IsSuccess = true,
                StatusCode = 201,
                Message = "Doctor registered successfully. They can now log in and complete their profile information."
            };
        }
        public async Task<AuthResponseDto> RegisterEmployeeAsync(RegisterEmployeeDto dto)
        {
            var allowedRoles = new List<string> { "Assistant", "Reception", "Radiologist", "LabTechnician", "Pharmacist", "Manager" };
            if (!allowedRoles.Contains(dto.JobTitle))
            {
                return new AuthResponseDto
                {
                    IsSuccess = false,
                    StatusCode = 400,
                    Message = "Invalid Job Title. Allowed roles are: Assistant, Reception, or Radiologist"
                };
            }

            var existingEmail = await _userManager.FindByEmailAsync(dto.Email);
            if (existingEmail != null)
            {
                return new AuthResponseDto { IsSuccess = false, StatusCode = 400, Message = "This email is already registered" };
            }

            if (!string.IsNullOrEmpty(dto.PhoneNumber))
            {
                var existingPhone = await _userManager.Users.FirstOrDefaultAsync(u => u.PhoneNumber == dto.PhoneNumber);
                if (existingPhone != null)
                {
                    return new AuthResponseDto { IsSuccess = false, StatusCode = 400, Message = "This phone number is already registered" };
                }
            }

            var user = new User
            {
                UserName = dto.Email,
                Email = dto.Email,
                FullName = dto.FullName,
                PhoneNumber = dto.PhoneNumber,
                BirthDate = dto.BirthDate,
                EmailConfirmed = true
            };

            var result = await _userManager.CreateAsync(user, dto.Password);

            if (!result.Succeeded)
            {
                var errors = string.Join(" | ", result.Errors.Select(e => e.Description));
                return new AuthResponseDto { IsSuccess = false, StatusCode = 400, Message = errors };
            }

            var employee = new Employee
            {
                UserId = user.Id,
                JobTitle = dto.JobTitle,
                HireDate = DateTime.UtcNow,
                IsActive = true,
                Salary = 0
            };

            _context.Employees.Add(employee);
            await _context.SaveChangesAsync();

            if (!await _roleManager.RoleExistsAsync(dto.JobTitle))
            {
                await _roleManager.CreateAsync(new IdentityRole(dto.JobTitle));
            }

            await _userManager.AddToRoleAsync(user, dto.JobTitle);

            return new AuthResponseDto
            {
                IsSuccess = true,
                StatusCode = 201,
                Message = $"{dto.JobTitle} registered successfully."
            };
        }

        public async Task<ApiResponse<CurrentUserDto>> GetCurrentUserAsync(ClaimsPrincipal userClaims)
        {
            var userId = userClaims.FindFirst(ClaimTypes.NameIdentifier)?.Value
                         ?? userClaims.FindFirst(JwtRegisteredClaimNames.NameId)?.Value;

            if (string.IsNullOrEmpty(userId))
            {
                return new ApiResponse<CurrentUserDto>(null, "Unauthorized access.", 401, false);
            }

            var user = await _userManager.FindByIdAsync(userId);

            if (user == null)
            {
                return new ApiResponse<CurrentUserDto>(null, "User not found.", 404, false);
            }

            var roles = await _userManager.GetRolesAsync(user);

            var primaryRole = roles.FirstOrDefault() ?? "No Role";

            int? profileId = null;

            switch (primaryRole)
            {
                case "Patient":
                    profileId = await _context.Patients
                        .Where(p => p.UserId == userId)
                        .Select(p => p.Id)
                        .FirstOrDefaultAsync();
                    break;

                case "Doctor":
                    profileId = await _context.Doctors
                        .Where(d => d.UserId == userId)
                        .Select(d => d.Id)
                        .FirstOrDefaultAsync();
                    break;

                case "Assistant":
                case "Reception":
                case "Radiologist":
                case "LabTechnician":
                case "Pharmacist":
                case "Manager":
                case "Admin":
                    profileId = await _context.Employees
                        .Where(e => e.UserId == userId)
                        .Select(e => e.Id)
                        .FirstOrDefaultAsync();
                    break;
            }

            var newToken = await GenerateJwtToken(user);

            var result = new CurrentUserDto
            {
                Token = newToken,
                ProfileId = profileId == 0 ? null : profileId
            };

            return new ApiResponse<CurrentUserDto>(result, "Token and Profile ID refreshed successfully.", 200);
        }
        public async Task<AuthResponseDto> ChangePasswordAsync(ClaimsPrincipal userClaims, ChangePasswordDto dto)
        {
            var userId = userClaims.FindFirst(ClaimTypes.NameIdentifier)?.Value
                         ?? userClaims.FindFirst(JwtRegisteredClaimNames.NameId)?.Value;

            if (string.IsNullOrEmpty(userId))
            {
                return new AuthResponseDto
                {
                    IsSuccess = false,
                    StatusCode = 401,
                    Message = "Unauthorized access."
                };
            }

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                return new AuthResponseDto
                {
                    IsSuccess = false,
                    StatusCode = 404,
                    Message = "User not found."
                };
            }

            var result = await _userManager.ChangePasswordAsync(user, dto.CurrentPassword, dto.NewPassword);

            if (!result.Succeeded)
            {
                var errors = string.Join(" | ", result.Errors.Select(e => e.Description));
                return new AuthResponseDto
                {
                    IsSuccess = false,
                    StatusCode = 400,
                    Message = errors
                };
            }

            return new AuthResponseDto
            {
                IsSuccess = true,
                StatusCode = 200,
                Message = "Password changed successfully."
            };
        }
        public async Task<AuthResponseDto> ForgotPasswordAsync(ForgotPasswordDto dto)
        {
            var user = await _userManager.FindByEmailAsync(dto.Email);
            if (user == null)
            {
                return new AuthResponseDto
                {
                    IsSuccess = false,
                    StatusCode = 404,
                    Message = "البريد الإلكتروني غير مسجل."
                };
            }

            var random = new Random();
            var resetCode = random.Next(100000, 999999).ToString();

            user.VerificationCode = resetCode;
            user.CodeExpiresAt = DateTime.UtcNow.AddMinutes(10);
            await _userManager.UpdateAsync(user);
            {
                var subject = "كود استعادة كلمة المرور";
                var htmlMessage = $@"<div style='font-family: Arial, sans-serif; padding: 20px; border: 1px solid #e0e0e0; border-radius: 8px; max-width: 500px; margin: auto;'>
                <h2 style='color: #2c3e50; text-align: center;'>استعادة كلمة المرور</h2>
                <p style='font-size: 16px; color: #555;'>كود التحقق الخاص بك هو:</p>
                <div style='text-align: center; margin: 20px 0;'>
                    <span style='font-size: 24px; font-weight: bold; color: #2c3e50; background: #f1f1f1; padding: 12px 24px; border-radius: 6px; display: inline-block; letter-spacing: 4px;'>{resetCode}</span>
                </div>
                <p style='font-size: 14px; color: #888; text-align: center;'>هذا الكود صالح لمدة 10 دقائق فقط.</p>
            </div>";

                await _emailService.SendEmailAsync(dto.Email, subject, htmlMessage);
            }
            return new AuthResponseDto
            {
                IsSuccess = true,
                StatusCode = 200,
                Message = "تم إرسال كود التحقق إلى بريدك الإلكتروني."
            };
        }

        public async Task<AuthResponseDto> VerifyCodeAsync(VerifyCodeDto dto)
        {
            var user = await _userManager.FindByEmailAsync(dto.Email);
            if (user == null)
            {
                return new AuthResponseDto
                {
                    IsSuccess = false,
                    StatusCode = 400,
                    Message = "بيانات غير صحيحة."
                };
            }

            if (user.VerificationCode != dto.Code || user.CodeExpiresAt < DateTime.UtcNow)
            {
                return new AuthResponseDto
                {
                    IsSuccess = false,
                    StatusCode = 400,
                    Message = "كود التحقق غير صحيح أو انتهت صلاحيته."
                };
            }

            return new AuthResponseDto
            {
                IsSuccess = true,
                StatusCode = 200,
                Message = "الكود صحيح. يمكنك الآن تعيين كلمة المرور الجديدة."
            };
        }
        public async Task<AuthResponseDto> SetNewPasswordAsync(SetNewPasswordDto dto)
        {
            var user = await _userManager.FindByEmailAsync(dto.Email);
            if (user == null)
            {
                return new AuthResponseDto
                {
                    IsSuccess = false,
                    StatusCode = 400,
                    Message = "بيانات غير صحيحة."
                };
            }

            if (user.VerificationCode != dto.Code || user.CodeExpiresAt < DateTime.UtcNow)
            {
                return new AuthResponseDto
                {
                    IsSuccess = false,
                    StatusCode = 400,
                    Message = "كود التحقق غير صالح أو انتهت صلاحيته. يرجى إعادة الطلب."
                };
            }

            var resetToken = await _userManager.GeneratePasswordResetTokenAsync(user);
            var result = await _userManager.ResetPasswordAsync(user, resetToken, dto.NewPassword);

            if (!result.Succeeded)
            {
                var errors = string.Join(" | ", result.Errors.Select(e => e.Description));
                return new AuthResponseDto
                {
                    IsSuccess = false,
                    StatusCode = 400,
                    Message = errors
                };
            }

            user.VerificationCode = null;
            user.CodeExpiresAt = null;
            await _userManager.UpdateAsync(user);

            var token = await GenerateJwtToken(user); 

            return new AuthResponseDto
            {
                IsSuccess = true,
                StatusCode = 200,
                Message = "تم تغيير كلمة المرور بنجاح وتسجيل الدخول تلقائياً.",
                Token = token 
            };
        }

        private async Task<string> GenerateJwtToken(User user)
        {
            var userRoles = await _userManager.GetRolesAsync(user);

            //Console.WriteLine($"USER Roles {string.Join(",",userRoles)}");
            var claims = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.NameId, user.Id),
                new Claim(JwtRegisteredClaimNames.Email, user.Email ?? string.Empty),
                new Claim(JwtRegisteredClaimNames.Name, user.FullName ?? string.Empty),
            };
            foreach (var role in userRoles)
            {
                claims.Add(new Claim("role", role));
            }

            var jwtSettings = _configuration.GetSection("Jwt");
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings["Key"]!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var expiresOn = DateTime.UtcNow.AddDays(double.Parse(jwtSettings["DurationInDays"] ?? "7"));

            var token = new JwtSecurityToken(
                issuer: jwtSettings["Issuer"],
                audience: jwtSettings["Audience"],
                claims: claims,
                expires: expiresOn,
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

    }

}