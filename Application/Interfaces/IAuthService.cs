using Application.DTOs;
using Application.DTOs.Auth;
using Domain.Common;
using System.Security.Claims;

namespace Application.Interfaces
{
    public interface IAuthService
    {
       Task<ApiResponse<CurrentUserDto>> GetCurrentUserAsync(ClaimsPrincipal userClaims);
        Task<AuthResponseDto> RegisterPatientAsync(RegisterDto dto);
        Task<AuthResponseDto> VerifyEmailAsync(VerifyEmailDto dto); 
        Task<AuthResponseDto> LoginAsync(LoginDto dto);
        Task<AuthResponseDto> RegisterDoctorAsync(RegisterDoctorDto dto);   
        Task<AuthResponseDto> RegisterEmployeeAsync(RegisterEmployeeDto dto);
        Task<AuthResponseDto> ChangePasswordAsync(ClaimsPrincipal userClaims, ChangePasswordDto dto);
        Task<AuthResponseDto> ForgotPasswordAsync(ForgotPasswordDto dto);
        Task<AuthResponseDto> VerifyCodeAsync(VerifyCodeDto dto);
        Task<AuthResponseDto> SetNewPasswordAsync(SetNewPasswordDto dto);
    }
}
