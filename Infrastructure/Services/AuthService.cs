
using Application.DTOs;
using Application.DTOs.Auth;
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
        private readonly IEmailService _emailService;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly ApplicationDbContext _context;
        public AuthService(UserManager<User> userManager, IConfiguration configuration,

            RoleManager<IdentityRole> roleManager, IEmailService emailService
            ,ApplicationDbContext context)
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
                return new AuthResponseDto
                {
                    IsSuccess = false,
                    StatusCode = 400,
                    Message = "This email is already registered"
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

            var user = new User
            {
                UserName = dto.Email,
                Email = dto.Email,
                FullName = dto.FullName,
                PhoneNumber = dto.PhoneNumber,
                BirthDate = dto.BirthDate,
                NationalId = dto.NationalId,
                EmailConfirmed = true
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

            user.Patient = new Patient
            {
                UserId = user.Id
            };
            await _userManager.UpdateAsync(user);

            if (!await _roleManager.RoleExistsAsync("Patient"))
            {
                await _roleManager.CreateAsync(new IdentityRole("Patient"));
            }

            await _userManager.AddToRoleAsync(user, "Patient");

            // إيقاف إرسال الإيميل مؤقتاً
            // await SendConfirmationEmailAsync(user);

            return new AuthResponseDto
            {
                IsSuccess = true,
                StatusCode = 201,
                Message = "Registration successful. You can now log in directly",
                Token = null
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

            // التحقق من تأكيد الإيميل (معطل مؤقتاً بناءً على رغبتك)
            /*
            if (!user.EmailConfirmed)
            {
                return new AuthResponseDto
                {
                    IsSuccess = false,
                    StatusCode = 403,
                    Message = "Please confirm your email before logging in. Check your inbox for the confirmation link"
                };
            }
            */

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
                NationalId = dto.NationalId,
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
            var allowedRoles = new List<string> { "Assistant", "Reception", "Radiologist" , "LabTechnician" , "Pharmacist" , "Manager" };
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
                NationalId = dto.NationalId,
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
        public async Task<AuthResponseDto> ConfirmEmailAsync(string userId, string token)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                return new AuthResponseDto
                {
                    IsSuccess = false,
                    StatusCode = 404,
                    Message = "User not found"
                };
            }

            if (user.EmailConfirmed)
            {
                return new AuthResponseDto
                {
                    IsSuccess = true,
                    StatusCode = 200,
                    Message = "This email is already confirmed"
                };
            }

            var decodedToken = Encoding.UTF8.GetString(Base64UrlDecode(token));
            var result = await _userManager.ConfirmEmailAsync(user, decodedToken);

            if (!result.Succeeded)
            {
                return new AuthResponseDto
                {
                    IsSuccess = false,
                    StatusCode = 400,
                    Message = "Email confirmation failed. The link is invalid or has expired"
                };
            }

            return new AuthResponseDto
            {
                IsSuccess = true,
                StatusCode = 200,
                Message = "Email confirmed successfully. You can now log in"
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


        private async Task<string> GenerateJwtToken(User user)
        {
            var userRoles = await _userManager.GetRolesAsync(user);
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


        private async Task SendConfirmationEmailAsync(User user)
        {
            var rawToken = await _userManager.GenerateEmailConfirmationTokenAsync(user);
            var encodedToken = Base64UrlEncode(Encoding.UTF8.GetBytes(rawToken));
            var apiBaseUrl = _configuration["AppSettings:ApiBaseUrl"];
            var confirmationLink = $"{apiBaseUrl}/api/Auth/confirm-email?userId={user.Id}&token={encodedToken}";

            Console.WriteLine($"[DEV] Email confirmation link: {confirmationLink}");

            var subject = "Confirm Your Email - Hospital APIs";
            var body = $@"
        <div style='font-family: Arial, sans-serif;'>
            <h2>Hello {WebUtility.HtmlEncode(user.FullName)}</h2>
            <p>Please click the button below to confirm your email address:</p>
            <p>
                <a href='{confirmationLink}' style='background:#2d6cdf;color:#fff;padding:10px 20px;text-decoration:none;border-radius:5px;'>
                    Confirm Email
                </a>
            </p>
            <p>If the button doesn't work, copy and paste this link into your browser:</p>
            <p>{confirmationLink}</p>
        </div>";

            await _emailService.SendEmailAsync(user.Email!, subject, body);
        }


        private static string Base64UrlEncode(byte[] input)
        {
            return Convert.ToBase64String(input)
                .Replace('+', '-')
                .Replace('/', '_')
                .TrimEnd('=');
        }

        private static byte[] Base64UrlDecode(string input)
        {
            var base64 = input.Replace('-', '+').Replace('_', '/');
            switch (base64.Length % 4)
            {
                case 2: base64 += "=="; break;
                case 3: base64 += "="; break;
            }
            return Convert.FromBase64String(base64);
        }
    }
}