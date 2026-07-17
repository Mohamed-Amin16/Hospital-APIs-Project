using Application.DTOs;
using Application.DTOs.Auth;

namespace Application.Interfaces
{
    public interface IAuthService
    {
        Task<AuthResponseDto> RegisterPatientAsync(RegisterDto dto);
        Task<AuthResponseDto> LoginAsync(LoginDto dto);
        Task<AuthResponseDto> RegisterDoctorAsync(RegisterDoctorDto dto);   
        Task<AuthResponseDto> RegisterEmployeeAsync(RegisterEmployeeDto dto); 
        Task<AuthResponseDto> ConfirmEmailAsync(string userId, string token);
    }
}
