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
        Task<AuthResponseDto> LoginAsync(LoginDto dto);
        Task<AuthResponseDto> RegisterDoctorAsync(RegisterDoctorDto dto);   
        Task<AuthResponseDto> RegisterEmployeeAsync(RegisterEmployeeDto dto); 
        Task<AuthResponseDto> ConfirmEmailAsync(string userId, string token);
    }
}
