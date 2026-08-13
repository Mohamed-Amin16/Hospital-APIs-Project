using Application.DTOs.Contact;
using Domain.Common;
using System.Threading.Tasks;

namespace Application.Interfaces
{
    public interface IEmailSservicee
    {
        Task<ApiResponse<bool>> SendMessageToHospitalAsync(SendHospitalMessageDto dto);
        Task<ApiResponse<bool>> SendEmailAsync(string recipientEmail, string subject, string htmlMessage);
    }
}