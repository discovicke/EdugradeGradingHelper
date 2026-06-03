using Server.Dtos;
using Server.Models;

namespace Server.Interfaces;

public interface IConflictResolverService
{
    Task<FileResponse> SaveNewFileAsync(string name, long? parentId, IFormFile fileData, CancellationToken token);
    Task<FileResponse> OverwriteOnCreateAsync(Item existingFile, CreateFileRequest request, IFormFile fileData, CancellationToken token);
    Task<FileResponse> AutoRenameOnCreateAsync(CreateFileRequest request, IFormFile fileData, CancellationToken token);
    Task<FileResponse> OverwriteOnUpdateAsync(Item sourceFile, Item targetFile, string requestedName, CancellationToken token);
    Task<FileResponse> AutoRenameOnUpdateAsync(Item item, UpdateFileRequest request, CancellationToken token);
    Task<FileResponse> OverwriteFileByIdAsync(Item existingFile, string name, long? parentId, IFormFile fileData, CancellationToken token);
    Task<string> GenerateUniqueNameAsync(string originalName, long? parentId, CancellationToken token);
}