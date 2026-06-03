using Server.Dtos;

namespace Server.Interfaces;

public interface IFileService
{
    Task<FileResponse> CreateFileAsync(CreateFileRequest request, IFormFile formFile);
    Task<FileResponse?> GetFileAsync(long id);
    Task<List<FileResponse>> GetFolderFilesAsync(long folderId);
    Task<List<FileResponse>> GetRelevantFilesForFolderAsync(long folderId);
    Task<List<FileResponse>> GetAllFilesAsync();
    Task<FileResponse?> UpdateFileAsync(UpdateFileRequest request);
    Task<FileResponse?> UpdateFileWithContentAsync(UpdateFileRequest request, IFormFile? fileData);
    Task<bool> DeleteFileAsync(long id);
    Task<List<FileResponse>> GetSearchScopeFilesAsync(long? folderId);
}
