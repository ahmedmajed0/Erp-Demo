using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common.StaticClasses
{
    // File upload configuration
    public static class FileUploadConfig
    {
        public const int MaxFiles = 6;
        public const long MaxFileSizeBytes = 5L * 1024L * 1024L; // 5 MB

        public static readonly List<string> AllowedExtensions = new List<string>
        {
            ".pdf", ".jpg", ".jpeg", ".png", ".doc", ".docx", ".xls", ".xlsx"
        };

        public static bool IsAllowedExtension(string fileName)
        {
            var extension = Path.GetExtension(fileName);
            return AllowedExtensions.Any(ext =>
                ext.Equals(extension, StringComparison.OrdinalIgnoreCase));
        }
    }
}
