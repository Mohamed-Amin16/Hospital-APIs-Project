using Microsoft.AspNetCore.Http;

namespace Application.Interfaces
{
    public interface ITelegramService
    {
        Task<bool> SendReportAsync(string message, string phone, List<IFormFile> images);
    }
}