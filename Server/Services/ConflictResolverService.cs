using Backend.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Server.Dtos;
using Server.Helpers;
using Server.Interfaces;
using Server.Models;

namespace Server.Services;

public class ConflictResolverService(AppDbContext dbContext) : IConflictResolverService
{
    public async Task<FileResponse> SaveNewFileAsync(string name, long? parentId, IFormFile fileData, CancellationToken token)
    {
        var uploadPath = Path.Combine(Directory.GetCurrentDirectory(), "Uploads");
        Directory.CreateDirectory(uploadPath);

        var ext = Path.GetExtension(name);
        var tempName = $"{Guid.NewGuid()}{ext}";
        var relativeContentPath = Path.Combine("Uploads", tempName);
        var tempPath = Path.Combine(uploadPath, tempName);

        await using (var stream = new FileStream(tempPath, FileMode.CreateNew))
        {
            await fileData.CopyToAsync(stream, token);
        }

        var item = new Item
        {
            Name = name,
            ContentPath = relativeContentPath,
            IsFile = true,
            ParentId = parentId,
        };

        try
        {
            dbContext.Add(item);
            await dbContext.SaveChangesAsync(token);
        }
        catch
        {
            File.Delete(tempPath);
            throw;
        }

        return new FileResponse(
            item.Id,
            item.Name,
            item.CreatedAt,
            item.ParentId,
            item.ContentPath
        );
    }

    public async Task<FileResponse> OverwriteOnCreateAsync(Item existingFile, CreateFileRequest request, IFormFile fileData, CancellationToken token)
    {
        var oldPath = string.IsNullOrWhiteSpace(existingFile.ContentPath)
            ? null
            : ContentPathHelper.ResolveContentPath(existingFile.ContentPath);

        var uploadPath = Path.Combine(Directory.GetCurrentDirectory(), "Uploads");
        Directory.CreateDirectory(uploadPath);

        var ext = Path.GetExtension(request.Name);
        var tempName = $"{Guid.NewGuid()}{ext}";
        var relativeContentPath = Path.Combine("Uploads", tempName);
        var tempPath = Path.Combine(uploadPath, tempName);

        await using (var stream = new FileStream(tempPath, FileMode.CreateNew))
        {
            await fileData.CopyToAsync(stream, token);
        }

        existingFile.Name = request.Name;
        existingFile.ContentPath = relativeContentPath;

        try
        {
            await dbContext.SaveChangesAsync(token);
        }
        catch
        {
            File.Delete(tempPath);
            throw;
        }

        if (oldPath is not null && File.Exists(oldPath))
        {
            File.Delete(oldPath);
        }

        return new FileResponse(
            existingFile.Id,
            existingFile.Name,
            existingFile.CreatedAt,
            existingFile.ParentId,
            existingFile.ContentPath
        );
    }

    public async Task<FileResponse> AutoRenameOnCreateAsync(CreateFileRequest request, IFormFile fileData, CancellationToken token)
    {
        var uniqueName = await GenerateUniqueNameAsync(request.Name, request.ParentId, token);
        return await SaveNewFileAsync(uniqueName, request.ParentId, fileData, token);
    }

    public async Task<string> GenerateUniqueNameAsync(string originalName, long? parentId, CancellationToken token)
    {
        var existingNames = await dbContext.Items
            .Where(i => i.ParentId == parentId && i.IsFile)
            .Select(i => i.Name)
            .ToListAsync(token);

        var existingNameSet = existingNames.Select(n => n.ToLowerInvariant()).ToHashSet();

        var lastDotIndex = originalName.LastIndexOf('.');

        if (lastDotIndex <= 0)
        {
            var counter = 1;
            string newName;
            do
            {
                newName = $"{originalName} ({counter})";
                counter++;
            } while (existingNameSet.Contains(newName.ToLowerInvariant()));
            return newName;
        }
        else
        {
            var nameWithoutExt = originalName.Substring(0, lastDotIndex);
            var ext = originalName.Substring(lastDotIndex);
            var counter = 1;
            string newName;
            do
            {
                newName = $"{nameWithoutExt} ({counter}){ext}";
                counter++;
            } while (existingNameSet.Contains(newName.ToLowerInvariant()));
            return newName;
        }
    }

    public async Task<FileResponse> OverwriteOnUpdateAsync(Item sourceFile, Item targetFile, string requestedName, CancellationToken token)
    {
        var sourcePath = ContentPathHelper.ResolveContentPath(sourceFile.ContentPath!);
        var targetPath = ContentPathHelper.ResolveContentPath(targetFile.ContentPath!);

        File.Copy(sourcePath, targetPath, overwrite: true);

        targetFile.Name = requestedName;
        dbContext.Items.Remove(sourceFile);
        await dbContext.SaveChangesAsync(token);

        if (File.Exists(sourcePath))
        {
            File.Delete(sourcePath);
        }

        return new FileResponse(
            targetFile.Id,
            targetFile.Name,
            targetFile.CreatedAt,
            targetFile.ParentId,
            targetFile.ContentPath
        );
    }

    public async Task<FileResponse> AutoRenameOnUpdateAsync(Item item, UpdateFileRequest request, CancellationToken token)
    {
        var targetParentId = request.ParentId ?? item.ParentId;
        var uniqueName = await GenerateUniqueNameAsync(request.Name, targetParentId, token);

        item.Name = uniqueName;
        item.ParentId = request.ParentId ?? item.ParentId;
        await dbContext.SaveChangesAsync(token);

        return new FileResponse(
            item.Id,
            item.Name,
            item.CreatedAt,
            item.ParentId,
            item.ContentPath
        );
    }

    public async Task<FileResponse> OverwriteFileByIdAsync(Item existingFile, string name, long? parentId, IFormFile fileData, CancellationToken token)
    {
        var oldPath = string.IsNullOrWhiteSpace(existingFile.ContentPath)
            ? null
            : ContentPathHelper.ResolveContentPath(existingFile.ContentPath);

        var uploadPath = Path.Combine(Directory.GetCurrentDirectory(), "Uploads");
        Directory.CreateDirectory(uploadPath);

        var ext = Path.GetExtension(name);
        var tempName = $"{Guid.NewGuid()}{ext}";
        var relativeContentPath = Path.Combine("Uploads", tempName);
        var tempPath = Path.Combine(uploadPath, tempName);

        await using (var stream = new FileStream(tempPath, FileMode.CreateNew))
        {
            await fileData.CopyToAsync(stream, token);
        }

        existingFile.Name = name;
        existingFile.ContentPath = relativeContentPath;
        existingFile.ParentId = parentId;

        try
        {
            await dbContext.SaveChangesAsync(token);
        }
        catch
        {
            File.Delete(tempPath);
            throw;
        }

        if (oldPath is not null && File.Exists(oldPath))
        {
            File.Delete(oldPath);
        }

        return new FileResponse(
            existingFile.Id,
            existingFile.Name,
            existingFile.CreatedAt,
            existingFile.ParentId,
            existingFile.ContentPath
        );
    }
}