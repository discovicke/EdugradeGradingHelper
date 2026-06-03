using Backend.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Server.Dtos;
using Server.Helpers;
using Server.Interfaces;
using Server.Models;

namespace Server.Services;

public class FileService(AppDbContext dbContext, CancellationManager cancellationManager)
    : IFileService
{
    /// <summary>
    /// Skapar en ny fil. Den tar emot en CreateFileRequest som innehåller namnet på filen och dess parentId, samt själva filströmmen som en IFormFile.
    /// Filen sparas på disk i en mapp som heter Uploads, dess metadata sparas i databasen, returnerar filen id och createdAt.
    /// </summary>
    public Task<FileResponse> CreateFileAsync(CreateFileRequest request, IFormFile fileData)
    {
        return WithCancellationScopeAsync(
            $"create-file:{request.ParentId}:{request.Name}",
            async token =>
            {
                if (fileData is null)
                    throw new ArgumentException("Fildata saknas.");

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

                var item = new Item
                {
                    Name = request.Name,
                    ContentPath = relativeContentPath,
                    IsFile = true,
                    ParentId = request.ParentId,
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
        );
    }

    /// <summary>
    /// Hämtar metadatan från en specifik fil baserat på dess ID.
    /// Den returnerar null om filen inte finns eller om den inte är en fil.
    /// </summary>
    public Task<FileResponse?> GetFileAsync(long id)
    {
        return WithCancellationScopeAsync<FileResponse?>(
            $"get-file:{id}",
            async token =>
            {
                var files = await dbContext.Items.FirstOrDefaultAsync(
                    file => file.Id == id && file.IsFile,
                    token
                );

                if (files is null)
                    throw new KeyNotFoundException("Filen hittades inte.");

                if (string.IsNullOrWhiteSpace(files.ContentPath))
                    throw new KeyNotFoundException("Filens contentPath saknas.");

                var fullPath = ResolveContentPath(files.ContentPath);

                if (!File.Exists(fullPath))
                    throw new KeyNotFoundException("Filen hittades inte.");

                return new FileResponse(
                    files.Id,
                    files.Name,
                    files.CreatedAt,
                    files.ParentId,
                    files.ContentPath
                );
            }
        );
    }

    /// <summary>
    /// Hämtar alla filer som finns i en specifik folder baserat på folderns ID. Returnerar en lista med filernas metadatan.
    /// Returnerar en tom lista om foldern inte finns eller om den inte innehåller några filer.
    /// </summary>
    public Task<List<FileResponse>> GetFolderFilesAsync(long parentId)
    {
        return WithCancellationScopeAsync(
            $"get-folder-files:{parentId}",
            async token =>
            {
                var folder = await dbContext.Items.FirstOrDefaultAsync(
                    item => item.Id == parentId && !item.IsFile,
                    token
                );
                if (folder is null)
                    return [];

                return await dbContext
                    .Items.AsNoTracking()
                    .Where(item => item.IsFile && item.ParentId == parentId)
                    .OrderBy(item => item.Name)
                    .Select(file => new FileResponse(
                        file.Id,
                        file.Name,
                        file.CreatedAt,
                        file.ParentId,
                        file.ContentPath
                    ))
                    .ToListAsync(token);
            }
        );
    }

    /// <summary>
    /// Hämtar alla filer som är relevanta för en mappvy:
    /// filer i nuvarande mapp, alla parent-mappar upp till root och alla undermappar.
    /// Resultatet dedupliceras på fil-id.
    /// </summary>
    public Task<List<FileResponse>> GetRelevantFilesForFolderAsync(long folderId)
    {
        return WithCancellationScopeAsync(
            $"get-relevant-files:{folderId}",
            async token =>
            {
                var folderExists = await dbContext
                    .Items.AsNoTracking()
                    .AnyAsync(i => i.Id == folderId && !i.IsFile, token);

                if (!folderExists)
                    throw new KeyNotFoundException("Mappen hittades inte.");

                var relevantFolderIds = await dbContext
                    .Database.SqlQuery<long>(
                        $"""
                        WITH RECURSIVE
                        Ancestors(Id, ParentId) AS (
                            SELECT Id, ParentId
                            FROM Items
                            WHERE Id = {folderId} AND IsFile = 0

                            UNION

                            SELECT i.Id, i.ParentId
                            FROM Items i
                            INNER JOIN Ancestors a ON i.Id = a.ParentId
                            WHERE i.IsFile = 0
                        ),
                        Descendants(Id, ParentId) AS (
                            SELECT Id, ParentId
                            FROM Items
                            WHERE Id = {folderId} AND IsFile = 0

                            UNION

                            SELECT i.Id, i.ParentId
                            FROM Items i
                            INNER JOIN Descendants d ON i.ParentId = d.Id
                            WHERE i.IsFile = 0
                        )
                        SELECT Id FROM Ancestors
                        UNION
                        SELECT Id FROM Descendants
                        """
                    )
                    .ToListAsync(token);

                return await dbContext
                    .Items.AsNoTracking()
                    .Where(i =>
                        i.IsFile
                        && i.ParentId.HasValue
                        && relevantFolderIds.Contains(i.ParentId.Value)
                    )
                    .OrderBy(i => i.ParentId)
                    .ThenBy(i => i.Name)
                    .Select(i => new FileResponse(
                        i.Id,
                        i.Name,
                        i.CreatedAt,
                        i.ParentId,
                        i.ContentPath
                    ))
                    .ToListAsync(token);
            }
        );
    }

    /// <summary>
    /// Hämtar alla filer, vet inte om vi behöver den just nu men vi får se.
    ///  </summary>
    public Task<List<FileResponse>> GetAllFilesAsync()
    {
        return WithCancellationScopeAsync(
            "get-all-files",
            async token =>
            {
                var files = await dbContext.Items.Where(file => file.IsFile).ToListAsync(token);

                return files
                    .Select(file => new FileResponse(
                        file.Id,
                        file.Name,
                        file.CreatedAt,
                        file.ParentId,
                        file.ContentPath
                    ))
                    .ToList();
            }
        );
    }

    /// <summary>
    /// Uppdaterar en fil baserat på dess ID. Och returnerar namnet och parentId.
    /// Returnerar null om filen inte finns eller om den inte är en fil.
    /// </summary>
    public Task<FileResponse?> UpdateFileAsync(UpdateFileRequest request)
    {
        return WithCancellationScopeAsync<FileResponse?>(
            $"update-file:{request.Id}",
            async token =>
            {
                var item = await dbContext
                    .Items.Where(i => i.Id == request.Id && i.IsFile)
                    .FirstOrDefaultAsync(token);
                if (item is null)
                    throw new KeyNotFoundException("Filen hittades inte.");

                item.Name = request.Name;
                item.ParentId = request.ParentId;
                await dbContext.SaveChangesAsync(token);

                return new FileResponse(
                    item.Id,
                    item.Name,
                    item.CreatedAt,
                    item.ParentId,
                    item.ContentPath
                );
            }
        );
    }

    /// <summary>
    /// Raderar en fil baserat på dess ID. Den tar bort både filen från disk och dess metadata från databasen.
    /// Returnerar true om raderingen lyckas
    /// </summary>
    public Task<bool> DeleteFileAsync(long id)
    {
        return WithCancellationScopeAsync(
            $"delete-file:{id}",
            async token =>
            {
                var file = await dbContext.Items.FirstOrDefaultAsync(
                    item => item.Id == id && item.IsFile,
                    token
                );
                if (file is null)
                    throw new KeyNotFoundException("Filen hittades inte.");

                var fullPath = string.IsNullOrWhiteSpace(file.ContentPath)
                    ? null
                    : ResolveContentPath(file.ContentPath);

                dbContext.Items.Remove(file);
                await dbContext.SaveChangesAsync(token);

                if (!string.IsNullOrWhiteSpace(fullPath) && File.Exists(fullPath))
                {
                    File.Delete(fullPath);
                }
                return true;
            }
        );
    }

    private static string ResolveContentPath(string contentPath)
    {
        return Path.IsPathRooted(contentPath)
            ? contentPath
            : Path.Combine(Directory.GetCurrentDirectory(), contentPath);
    }

    public Task<List<FileResponse>> GetSearchScopeFilesAsync(long? folderId)
    {
        return WithCancellationScopeAsync(
            $"search-scope-files:{folderId?.ToString() ?? "root"}",
            async token =>
            {
                if (folderId is null)
                {
                    return await dbContext
                        .Items.AsNoTracking()
                        .Where(i => i.IsFile)
                        .OrderBy(i => i.Name)
                        .Select(i => new FileResponse(
                            i.Id,
                            i.Name,
                            i.CreatedAt,
                            i.ParentId,
                            i.ContentPath
                        ))
                        .ToListAsync(token);
                }

                var descendantFolderIds = await dbContext
                    .Database.SqlQuery<long>(
                        $"""
                        WITH RECURSIVE Descendants(Id, ParentId) AS (
                            SELECT Id, ParentId FROM Items WHERE Id = {folderId} AND IsFile = 0
                            UNION ALL
                            SELECT i.Id, i.ParentId FROM Items i
                            INNER JOIN Descendants d ON i.ParentId = d.Id
                            WHERE i.IsFile = 0
                        )
                        SELECT Id FROM Descendants
                        """
                    )
                    .ToListAsync(token);

                return await dbContext
                    .Items.AsNoTracking()
                    .Where(i =>
                        i.IsFile
                        && i.ParentId.HasValue
                        && descendantFolderIds.Contains(i.ParentId.Value)
                    )
                    .OrderBy(i => i.Name)
                    .Select(i => new FileResponse(
                        i.Id,
                        i.Name,
                        i.CreatedAt,
                        i.ParentId,
                        i.ContentPath
                    ))
                    .ToListAsync(token);
            }
        );
    }

    private async Task<T> WithCancellationScopeAsync<T>(
        string key,
        Func<CancellationToken, Task<T>> operation
    )
    {
        var normalizedKey = $"{nameof(FileService)}:{key}";
        var token = await cancellationManager.GetTokenAsync(normalizedKey);

        try
        {
            return await operation(token);
        }
        finally
        {
            await cancellationManager.CancelAsync(normalizedKey);
        }
    }
}
