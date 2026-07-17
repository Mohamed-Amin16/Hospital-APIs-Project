using Microsoft.AspNetCore.Http;

namespace Application.Interfaces
{
    public interface IDocumentService
    {
        Task<string> UploadAsync(IFormFile file, string folderName);
        void DeleteFile(string fileName, string folderName);
    }
}