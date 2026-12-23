using GymManagementSystem.Services.Contracts;

namespace GymManagementSystem.Services
{
    public class AttachmentService : IAttachmentService
    {
        // Max File size
        private const long MAXFileSize = 5 * 1024 * 1024;
        private static readonly string[] allowedExtensions = { ".jpg", ".png", ".jpeg" };
        private readonly ILogger<AttachmentService> _logger;
        private readonly IWebHostEnvironment _environment;

        public AttachmentService(ILogger<AttachmentService> logger, IWebHostEnvironment environment)
        {
            _logger = logger;
            _environment = environment;
        }



        public async Task<string?> UploadAsync(Stream fileStream, string fileName, string folderName, CancellationToken ct = default)
        {
            /* Validation
               - 1. Uploaded File [Exists-Readable-Not Empty- MaxSize]
               - 2.Extension Validation
             */
            if (fileStream is null || !fileStream.CanRead || fileStream.Length == 0)
                return null;

            if (fileStream.Length > MAXFileSize)
            {
                _logger.LogWarning($"Cannot Upload file (too large):{fileStream.Length}");
                return null;
            }

            var extension = Path.GetExtension(fileName.ToLowerInvariant());
            if (string.IsNullOrEmpty(extension) || !allowedExtensions.Contains(extension))
            {
                _logger.LogWarning($"Cannot Upload file (Extension is Invalid):{extension}");
                return null;
            }

            /* 3.Locate Folder (Create it if not exists)*/

            var folderFullPath = Path.Combine(_environment.WebRootPath, "images", folderName);
            Directory.CreateDirectory(folderFullPath);

            // 4. File Unique Name
            var uniqueFileName = $"{Guid.NewGuid()}{extension}";

            var filePath = Path.Combine(folderFullPath, uniqueFileName);

            // 5. Save File
            try
            {
                // DestinationStream
                await using var fs = new FileStream(filePath, FileMode.CreateNew, FileAccess.Write, FileShare.None);

                // Upload file
                await fileStream.CopyToAsync(fs, ct);

                return uniqueFileName;

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Failed to upload {uniqueFileName}");
                return null;
            }
        }

        public bool Delete(string fileName, string folderName)
        {
            // 1-Validate Inputs
            if (string.IsNullOrEmpty(fileName) || string.IsNullOrEmpty(folderName))
                return false;

            try
            {
                // 2-Get full path of File
                var folderPath = Path.Combine(_environment.WebRootPath, "images", folderName);

                // to Prevent attack Traversal
                var filePath = Path.Combine(folderPath, Path.GetFileName(fileName));

                // 3-Check file existance
                if (!File.Exists(filePath))
                    return false;

                // 4-Delete File
                File.Delete(filePath);

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to delete file");
                return false;
            }
        }

        public (Stream stream, string contentTypa)? GetFile(string fileName, string folderName)
        {
            // 1-Validate Inputs
            if (string.IsNullOrEmpty(fileName) || string.IsNullOrEmpty(folderName))
                return null;

            // 2-Get full path of File
            var folderPath = Path.Combine(_environment.WebRootPath, "images", folderName);

            // to Prevent attack Traversal
            var filePath = Path.Combine(folderPath, Path.GetFileName(fileName));

            // 3-Check file existance
            if (!File.Exists(filePath))
                return null;

            // 4- Pick ContentType
            var extension = Path.GetExtension(fileName);
            var contentType = extension switch
            {
                ".jpg" or ".jpeg" => "image/jpeg",
                ".png" => "image/png",
                _ => "application/octet-stream"
            };

            // 5- Get Stream
            var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read);

            return (stream, contentType);
        }
    }
}