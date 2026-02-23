using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;

namespace TakwinFC.Infrastructure.Extensions
{
    public interface IFileStorageService
    {
        Task<string> UploadFileAsync(IFormFile file, string path, CancellationToken cancellationToken = default);
        Task<string> UploadPdfAsync(IFormFile file, string path, CancellationToken cancellationToken = default);
        Task DeleteFileAsync(string fileUrl, CancellationToken cancellationToken = default);
    }

    public class FileStorageService : IFileStorageService
    {
        private readonly string _uploadPath;

        public FileStorageService(IConfiguration configuration)
        {
            _uploadPath = configuration["FileStorage:UploadPath"] ?? "wwwroot/uploads";
        }

        public async Task<string> UploadFileAsync(IFormFile file, string path, CancellationToken cancellationToken = default)
        {
            if (file == null || file.Length == 0)
            {
                throw new ArgumentException("File is empty or null");
            }

            // Validate file size (max 5MB)
            const long maxFileSize = 5 * 1024 * 1024;
            if (file.Length > maxFileSize)
            {
                throw new ArgumentException("File size exceeds maximum allowed size of 5MB");
            }

            // Validate file extension
            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif" };
            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!allowedExtensions.Contains(extension))
            {
                throw new ArgumentException("Invalid file type. Only image files are allowed");
            }

            // Create directory if it doesn't exist
            var fullPath = Path.Combine(_uploadPath, path);
            Directory.CreateDirectory(fullPath);


            // Generate unique filename
            var fileName = $"{Guid.NewGuid()}{extension}";
            var filePath = Path.Combine(fullPath, fileName);

            // Save file
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream, cancellationToken);
            }

            // Return relative URL
            return $"/uploads/{path}/{fileName}";
        }

        public async Task<string> UploadPdfAsync(IFormFile file, string path, CancellationToken cancellationToken = default)
        {
            if (file == null || file.Length == 0)
            {
                throw new ArgumentException("File is empty or null");
            }

            // Validate file size (max 5MB)
            const long maxFileSize = 5 * 1024 * 1024;
            if (file.Length > maxFileSize)
            {
                throw new ArgumentException("File size exceeds maximum allowed size of 5MB");
            }

            // Validate file extension (only PDF allowed)
            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (extension != ".pdf")
            {
                throw new ArgumentException("Invalid file type. Only PDF files are allowed");
            }

            // Create directory if it doesn't exist
            var fullPath = Path.Combine(_uploadPath, path);
            Directory.CreateDirectory(fullPath);

            // Generate unique filename
            var fileName = $"{Guid.NewGuid()}{extension}";
            var filePath = Path.Combine(fullPath, fileName);

            // Save file
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream, cancellationToken);
            }

            // Return relative URL
            return $"/uploads/{path}/{fileName}";
        }

        public Task DeleteFileAsync(string fileUrl, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrEmpty(fileUrl))
            {
                return Task.CompletedTask;
            }

            try
            {
                var filePath = Path.Combine(_uploadPath, fileUrl.TrimStart('/'));
                if (File.Exists(filePath))
                {
                    File.Delete(filePath);
                }
            }
            catch
            {
                // Ignore errors when deleting files
            }

            return Task.CompletedTask;
        }
    }
}
