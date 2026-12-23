namespace GymManagementSystem.Services.Contracts
{
    public interface IAttachmentService
    {
        // Upload
        Task<string?> UploadAsync(Stream fileStream, string fileName, string folderName, CancellationToken ct = default);
      
        // Delete
        bool Delete(string fileName, string folderName);

        // GetFile
        (Stream stream, string contentTypa)? GetFile(string fileName, string foledrName);
    }
}
