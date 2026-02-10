using BL.Contracts.GeneralService.CMS;
using Common.StaticClasses;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;

namespace BL.GeneralService.CMS
{
    public class FileUploadService : IFileUploadService
    {
        private readonly IWebHostEnvironment _env;

        public FileUploadService(IWebHostEnvironment env)
        {
            _env = env;
        }

        public async Task<byte[]> GetFileBytesAsync(IFormFile file)
        {
            using var memoryStream = new MemoryStream();
            await file.CopyToAsync(memoryStream);
            return memoryStream.ToArray();
        }

        public async Task<byte[]> GetFileBytesAsync(string base64String)
        {
            // Simulate async operation, if needed
            return await Task.Run(() => Convert.FromBase64String(base64String));
        }

        public async Task<string> UploadFileAsync(IFormFile file)
        {
            if (file == null || file.Length == 0)
                throw new ArgumentException("Invalid file.");

            var uploadsFolder = Path.Combine(_env.WebRootPath, "uploads");
            Directory.CreateDirectory(uploadsFolder);

            var uniqueFileName = $"{Guid.NewGuid()}_{Path.GetFileName(file.FileName)}";
            var filePath = Path.Combine(uploadsFolder, uniqueFileName);

            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(fileStream);
            }

            return uniqueFileName;
        }

        public async Task<string> UploadFileAsync(IFormFile file, string folderName)
        {
            // Create the uploads folder if it doesn't exist
            var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", folderName);
            if (!Directory.Exists(uploadsFolder))
            {
                Directory.CreateDirectory(uploadsFolder);
            }

            // Generate a new GUID and append the original file extension
            var extension = Path.GetExtension(file.FileName);
            var uniqueFileName = $"{Guid.NewGuid()}{extension}";
            var filePath = Path.Combine(uploadsFolder, uniqueFileName);

            var finalPath = Path.Combine("uploads", folderName, uniqueFileName);
            finalPath = finalPath.Replace('\\', '/');

            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(fileStream);
            }

            return uniqueFileName;
        }

        public async Task<string> UploadFileAsync(byte[] fileBytes, string folderName)
        {
            // Create the uploads folder if it doesn't exist
            var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", folderName);
            if (!Directory.Exists(uploadsFolder))
            {
                Directory.CreateDirectory(uploadsFolder);
            }

            // Generate a new GUID and append the .bin extension
            var uniqueFileName = $"{Guid.NewGuid()}.bin";
            var filePath = Path.Combine(uploadsFolder, uniqueFileName);

            // Write the file bytes to the specified path
            await File.WriteAllBytesAsync(filePath, fileBytes);

            var finalPath = Path.Combine("uploads", folderName, uniqueFileName);
            return finalPath.Replace('\\', '/');
        }

        public bool IsValidFile(IFormFile file)
        {
            return ValidateFile(file).isValid;
        }

        public bool IsValidFile(string base64File, string fileName)
        {
            // Implementation for base64 string validation
            var validation = ValidateFile(base64File);
            return validation.isValid;
        }

        public async Task<bool> DeleteFileAsync(string fileName, string folderName = null)
        {
            try
            {
                string filePath;

                if (string.IsNullOrEmpty(folderName))
                {
                    // Delete from root uploads folder
                    filePath = Path.Combine(_env.WebRootPath, "uploads", fileName);
                }
                else
                {
                    // Delete from specific subfolder
                    filePath = Path.Combine(_env.WebRootPath, "uploads", folderName, fileName);
                }

                if (File.Exists(filePath))
                {
                    await Task.Run(() => File.Delete(filePath));
                    return true;
                }

                return false; // File doesn't exist
            }
            catch (Exception)
            {
                // Log the exception if needed
                return false;
            }
        }

        public (bool isValid, string errorMessage) ValidateFile(IFormFile file, int maxFileSizeBytes = 5 * 1024 * 1024)
        {
            if (file == null)
                return (false, "File is null.");

            if (!file.ContentType.StartsWith("image/"))
                return (false, "Invalid file type. Only images are allowed.");

            if (file.Length > maxFileSizeBytes)
                return (false, $"File is too large. Maximum size allowed is {maxFileSizeBytes / (1024 * 1024)}MB.");

            return (true, string.Empty);
        }

        public (bool isValid, string errorMessage) ValidateFile(string base64String, int maxFileSizeBytes = 5 * 1024 * 1024)
        {
            if (string.IsNullOrEmpty(base64String))
                return (false, "File is null or empty.");

            try
            {
                // Calculate the approximate size of the decoded base64 string
                // Base64 encodes 3 bytes in 4 chars (with some padding)
                int decodedSize = base64String.Length * 3 / 4;
                if (decodedSize > maxFileSizeBytes)
                    return (false, $"File is too large. Maximum size allowed is {maxFileSizeBytes / (1024 * 1024)}MB.");

                // Validate if it's a valid base64 string
                byte[] decodedBytes = Convert.FromBase64String(base64String);

                // Additional check with the actual decoded size
                if (decodedBytes.Length > maxFileSizeBytes)
                    return (false, $"File is too large. Maximum size allowed is {maxFileSizeBytes / (1024 * 1024)}MB.");

                return (true, string.Empty);
            }
            catch (FormatException)
            {
                return (false, "File is not a valid base64 string.");
            }
        }


        // Add this new method for document validation
        public (bool isValid, string errorMessage) ValidateAttachment(IFormFile file, int maxFileSizeBytes = 5 * 1024 * 1024)
        {
            if (file == null)
                return (false, "File is null.");

            if (file.Length == 0)
                return (false, "File is empty.");

            // Check file size
            if (file.Length > maxFileSizeBytes)
                return (false, $"File is too large. Maximum size allowed is {maxFileSizeBytes / (1024 * 1024)}MB.");

            // Validate extension
            var extension = Path.GetExtension(file.FileName);
            if (!FileUploadConfig.IsAllowedExtension(file.FileName))
                return (false, $"File type '{extension}' is not allowed.");

            // Optional: Validate MIME type
            if (!IsValidMimeType(file.ContentType, extension))
                return (false, $"Invalid file type for '{file.FileName}'.");

            return (true, string.Empty);
        }

        // Add this helper method
        private bool IsValidMimeType(string mimeType, string extension)
        {
            var validMimeTypes = new Dictionary<string, List<string>>
    {
        { ".pdf", new List<string> { "application/pdf" } },
        { ".jpg", new List<string> { "image/jpeg" } },
        { ".jpeg", new List<string> { "image/jpeg" } },
        { ".png", new List<string> { "image/png" } },
        { ".doc", new List<string> { "application/msword" } },
        { ".docx", new List<string> { "application/vnd.openxmlformats-officedocument.wordprocessingml.document" } },
        { ".xls", new List<string> { "application/vnd.ms-excel" } },
        { ".xlsx", new List<string> { "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet" } }
    };

            extension = extension?.ToLowerInvariant();
            if (validMimeTypes.TryGetValue(extension, out var allowedMimeTypes))
            {
                return allowedMimeTypes.Contains(mimeType, StringComparer.OrdinalIgnoreCase);
            }

            return false;
        }

        // Add this method to validate multiple attachments
        public (bool isValid, string errorMessage) ValidateAttachments(List<IFormFile> attachments, int maxFiles = 6, int maxFileSizeBytes = 5 * 1024 * 1024)
        {
            if (attachments == null || attachments.Count == 0)
                return (true, string.Empty); // No attachments is valid

            // Check max number of files
            if (attachments.Count > maxFiles)
                return (false, $"Maximum {maxFiles} files allowed.");

            foreach (var file in attachments)
            {
                if (file == null || file.Length == 0)
                    continue;

                var validation = ValidateAttachment(file, maxFileSizeBytes);
                if (!validation.isValid)
                    return validation; // Return the first error
            }

            return (true, string.Empty);
        }
    }
}