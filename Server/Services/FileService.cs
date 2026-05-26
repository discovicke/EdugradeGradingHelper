using Backend.Infrastructure;
using Server.Dtos;
using Server.Interfaces;
using Server.Models;

namespace Server.Services;

public class FileService(AppDbContext dbContext) : IFileService
{
    public async Task<FileResponse> CreateFileAsync(CreateFileRequest request, IFormFile fileData)
    {
        if (fileData is null)
            throw new ArgumentException("Fildata saknas.");

        var uploadPath = Path.Combine(Directory.GetCurrentDirectory(), "Uploads");
        Directory.CreateDirectory(uploadPath);

        var ext = Path.GetExtension(request.Name);

        var tempName = $"{Guid.NewGuid()}{ext}";
        var tempPath = Path.Combine(uploadPath, tempName);

        await using (var stream = new FileStream(tempPath, FileMode.CreateNew))
        {
            await fileData.CopyToAsync(stream);
        }

        var item = new Item
        {
            Name = request.Name,
            IsFile = true,
            ParentId = request.ParentId,
        };

        try
        {
            dbContext.Add(item);
            await dbContext.SaveChangesAsync();
        }
        catch
        {
            File.Delete(tempPath);
            throw;
        }

        var finalName = $"{item.Id}{ext}";
        var finalPath = Path.Combine(uploadPath, finalName);
        File.Move(tempPath, finalPath);

        return new FileResponse(item.Id, item.Name, item.CreatedAt, item.ParentId);
    }

    public async Task<FileResponse?> GetFileAsync(long id)
    {
        throw new NotImplementedException();
    }

    public Task<List<FileResponse>> GetFolderFilesAsync(long folderId)
    {
        throw new NotImplementedException();
    }

    public async Task<List<FileResponse>> GetAllFilesAsync()
    {
        throw new NotImplementedException();
    }

    public Task<FileResponse?> UpdateFileAsync(long id, UpdateFileRequest request)
    {
        throw new NotImplementedException();
    }

    public async Task<bool> DeleteFileAsync(long id)
    {
        throw new NotImplementedException();
    }
}
