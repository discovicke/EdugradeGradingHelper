using Server.Dtos;

namespace Server.Interfaces;

public interface IFileService
{
    Task<FileResponse> CreateFileAsync(CreateFileRequest request);
    Task<FileResponse?> GetFileAsync(long id);
    Task<List<FileResponse>> GetFolderFilesAsync(long folderId);
    Task<List<FileResponse>> GetAllFilesAsync();
    Task<FileResponse?> UpdateFileAsync(long id, UpdateFileRequest request);
    Task<bool> DeleteFileAsync(long id);
}
