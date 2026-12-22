using Microsoft.AspNetCore.Http;

namespace SSCafe.MenuManagement.Application.Interfaces
{
    public interface IFileStorageService
    {
        Task<string> UploadFileAsync(IFormFile file, string folderPath);

        Task DeleteFileAsync(string filePath);
    }
}
