using Backend.Infrastructure;
using Server.Dtos;
using Server.Interfaces;
using Server.Models;
using Microsoft.EntityFrameworkCore;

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

        var finalName = item.Id.ToString();
        var finalPath = Path.Combine(uploadPath, finalName);
        File.Move(tempPath, finalPath);

        return new FileResponse(item.Id, item.Name, item.CreatedAt, item.ParentId);
    }

public async Task<FileResponse?> GetFileAsync(long id)
    {
        var files = await dbContext.Items.FirstOrDefaultAsync(file => file.Id == id);
 
        if (files is null)
            return null;
 
        var uploadPath = Path.Combine(Directory.GetCurrentDirectory(), "Uploads");
        var fullPath = Path.Combine(uploadPath, files.Id.ToString());
 
        if (!File.Exists(fullPath))
            return null;
 
        return new FileResponse(
            files.Id,
            files.Name,
            files.CreatedAt,
            files.ParentId
        );
    }
 
    public async Task<List<FileResponse>> GetFolderFilesAsync(long parentId)
    {
        var folder = await dbContext.Items.FirstOrDefaultAsync(item => item.Id == parentId && !item.IsFile);
        if (folder is null)
            return new List<FileResponse>();
            
        return folder.Children.Where(item => item.IsFile).Select(file => new FileResponse(
            file.Id,
            file.Name,
            file.CreatedAt,
            file.ParentId
            )).ToList();
    }
 
/// <summary> Hämtar alla filer </summary>
 
    public async Task<List<FileResponse>> GetAllFilesAsync()
    {
        var files = await dbContext.Items.Where(file => file.IsFile).ToListAsync();
 
        return files.Select(file => new FileResponse(
            file.Id,
            file.Name,
            file.CreatedAt,
            file.ParentId
            )).ToList();
    }
 
    public async Task<FileResponse?> UpdateFileAsync(UpdateFileRequest request)
    {
        var item = await dbContext.Items.Where(i => i.Id == request.Id && i.IsFile).FirstOrDefaultAsync();
        if (item is null)
            return null;

        item.Name = request.Name;
        item.ParentId = request.ParentId;
        await dbContext.SaveChangesAsync();

        return new FileResponse(
            null,
            item.Name,
            item.CreatedAt,
            item.ParentId
        );
    }
 
    public async Task<bool> DeleteFileAsync(long id)
    {
        var file = await dbContext.Items.FirstOrDefaultAsync(file => file.Id == id && file.IsFile);
        if (file is null)
            return false;
 
        dbContext.Items.Remove(file);
        await dbContext.SaveChangesAsync();
 
        var uploadPath = Path.Combine(Directory.GetCurrentDirectory(), "Uploads");
        var fullPath = Path.Combine(uploadPath, file.Id.ToString());
 
        if (File.Exists(fullPath))
        {
            File.Delete(fullPath);
        }
        return true;
    }
}