using ContractMonthlyClaimSystem.Models;

namespace ContractMonthlyClaimSystem.Services
{
    public class FileUploadService
    {
        private readonly string _targetFilePath;

        public FileUploadService(IWebHostEnvironment environment)
        {
            _targetFilePath = Path.Combine(environment.WebRootPath, "uploads");
            if (!Directory.Exists(_targetFilePath))
                Directory.CreateDirectory(_targetFilePath);
        }

        public async Task<string> SaveUploadedFile(IFormFile file, int claimId)
        {
            var permittedExtensions = new[] { ".pdf", ".docx", ".xlsx", ".jpg", ".png" };
            long fileSizeLimit = 5 * 1024 * 1024; // 5MB

            // Validate file type
            var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (string.IsNullOrEmpty(ext) || !permittedExtensions.Contains(ext))
            {
                throw new InvalidOperationException("Invalid file type. Please upload PDF, DOCX, XLSX, JPG, or PNG files.");
            }

            // Validate file size
            if (file.Length > fileSizeLimit)
            {
                throw new InvalidOperationException("File size exceeds 5MB limit.");
            }

            // Generate secure file name
            var safeFileName = $"{claimId}_{Guid.NewGuid()}{ext}";
            var filePath = Path.Combine(_targetFilePath, safeFileName);

            // Save file
            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(fileStream);
            }

            return safeFileName;
        }

        public string GetOriginalFileName(string storedFileName)
        {
            if (string.IsNullOrEmpty(storedFileName))
                return string.Empty;

            var ext = Path.GetExtension(storedFileName);
            return $"document{ext}";
        }

        public bool FileExists(string storedFileName)
        {
            if (string.IsNullOrEmpty(storedFileName))
                return false;

            var filePath = Path.Combine(_targetFilePath, storedFileName);
            return System.IO.File.Exists(filePath);
        }

        public string GetFilePath(string storedFileName)
        {
            if (string.IsNullOrEmpty(storedFileName))
                return string.Empty;

            return Path.Combine(_targetFilePath, storedFileName);
        }
    }
}