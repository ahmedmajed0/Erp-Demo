using Microsoft.AspNetCore.Http;

namespace BL.Contracts.GeneralService.CMS
{
    public interface IFileUploadService
    {
        Task<byte[]> GetFileBytesAsync(IFormFile file);
        Task<byte[]> GetFileBytesAsync(string base64String);
        Task<string> UploadFileAsync(IFormFile file);
        Task<string> UploadFileAsync(IFormFile file, string folderName);
        Task<string> UploadFileAsync(byte[] fileBytes, string folderName);
        bool IsValidFile(IFormFile file);
        bool IsValidFile(string base64File, string fileName);
        Task<bool> DeleteFileAsync(string fileName, string folderName = null);
        (bool isValid, string errorMessage) ValidateFile(IFormFile file, int MaxFileSizeBytes = 5 * 1024 * 1024);
        (bool isValid, string errorMessage) ValidateFile(string base64String, int MaxFileSizeBytes = 5 * 1024 * 1024);


        // Add these new methods
        (bool isValid, string errorMessage) ValidateAttachment(IFormFile file, int maxFileSizeBytes = 5 * 1024 * 1024);
        (bool isValid, string errorMessage) ValidateAttachments(List<IFormFile> attachments, int maxFiles = 6, int maxFileSizeBytes = 5 * 1024 * 1024);
    }
}
