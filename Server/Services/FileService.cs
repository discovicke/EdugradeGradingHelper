using Backend.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Server.Dtos;
using Server.Interfaces;
using Server.Models;

namespace Server.Services;

public class FileService(AppDbContext dbContext) : IFileService
{
    /// <summary>
    /// Skapar en ny fil. Den tar emot en CreateFileRequest som innehåller namnet på filen och dess parentId, samt själva filströmmen som en IFormFile.
    /// Filen sparas på disk i en mapp som heter Uploads, dess metadata sparas i databasen, returnerar filen id och createdAt.
    /// </summary>
    public async Task<FileResponse> CreateFileAsync(CreateFileRequest request, IFormFile fileData)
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
            await fileData.CopyToAsync(stream);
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
            await dbContext.SaveChangesAsync();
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

    /// <summary>
    /// Hämtar metadatan från en specifik fil baserat på dess ID.
    /// Den returnerar null om filen inte finns eller om den inte är en fil.
    /// </summary>
    public async Task<FileResponse?> GetFileAsync(long id)
    {
        var files = await dbContext.Items.FirstOrDefaultAsync(file => file.Id == id && file.IsFile);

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

    /// <summary>
    /// Hämtar alla filer som finns i en specifik folder baserat på folderns ID. Returnerar en lista med filernas metadatan.
    /// Returnerar en tom lista om foldern inte finns eller om den inte innehåller några filer.
    /// </summary>
    public async Task<List<FileResponse>> GetFolderFilesAsync(long parentId)
    {
        var folder = await dbContext.Items.FirstOrDefaultAsync(item =>
            item.Id == parentId && !item.IsFile
        );
        if (folder is null)
            throw new KeyNotFoundException("Mappen hittades inte.");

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
            .ToListAsync();
    }

    /// <summary>
    /// Hämtar alla filer som är relevanta för en mappvy:
    /// filer i nuvarande mapp, alla parent-mappar upp till root och alla undermappar.
    /// Resultatet dedupliceras på fil-id.
    /// </summary>
    public async Task<List<FileResponse>> GetRelevantFilesForFolderAsync(long folderId)
    {
        var folderExists = await dbContext
            .Items.AsNoTracking()
            .AnyAsync(i => i.Id == folderId && !i.IsFile);

        if (!folderExists)
            throw new KeyNotFoundException("Mappen hittades inte.");

        // Kör uppåt och nedåt som separata CTE:er så vi inte råkar traversera ned från ancestors.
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
            .ToListAsync();

        var files = await dbContext
            .Items.AsNoTracking()
            .Where(i =>
                i.IsFile && i.ParentId.HasValue && relevantFolderIds.Contains(i.ParentId.Value)
            )
            .OrderBy(i => i.ParentId)
            .ThenBy(i => i.Name)
            .Select(i => new FileResponse(i.Id, i.Name, i.CreatedAt, i.ParentId, i.ContentPath))
            .ToListAsync();

        return files;
    }

    /// <summary>
    /// Hämtar alla filer, vet inte om vi behöver den just nu men vi får se.
    ///  </summary>
    public async Task<List<FileResponse>> GetAllFilesAsync()
    {
        var files = await dbContext.Items.Where(file => file.IsFile).ToListAsync();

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

    /// <summary>
    /// Uppdaterar en fil baserat på dess ID. Och returnerar namnet och parentId.
    /// Returnerar null om filen inte finns eller om den inte är en fil.
    /// </summary>
    public async Task<FileResponse?> UpdateFileAsync(UpdateFileRequest request)
    {
        var item = await dbContext
            .Items.Where(i => i.Id == request.Id && i.IsFile)
            .FirstOrDefaultAsync();
        if (item is null)
            throw new KeyNotFoundException("Filen hittades inte.");

        item.Name = request.Name;
        item.ParentId = request.ParentId;
        await dbContext.SaveChangesAsync();

        return new FileResponse(null, item.Name, item.CreatedAt, item.ParentId, item.ContentPath);
    }

    /// <summary>
    /// Raderar en fil baserat på dess ID. Den tar bort både filen från disk och dess metadata från databasen.
    /// Returnerar true om raderingen lyckas
    /// </summary>
    public async Task<bool> DeleteFileAsync(long id)
    {
        var file = await dbContext.Items.FirstOrDefaultAsync(file => file.Id == id && file.IsFile);
        if (file is null)
            throw new KeyNotFoundException("Filen hittades inte.");

        var fullPath = string.IsNullOrWhiteSpace(file.ContentPath)
            ? null
            : ResolveContentPath(file.ContentPath);

        dbContext.Items.Remove(file);
        await dbContext.SaveChangesAsync();

        if (!string.IsNullOrWhiteSpace(fullPath) && File.Exists(fullPath))
        {
            File.Delete(fullPath);
        }
        return true;
    }

    private static string ResolveContentPath(string contentPath)
    {
        return Path.IsPathRooted(contentPath)
            ? contentPath
            : Path.Combine(Directory.GetCurrentDirectory(), contentPath);
    }

    public async Task<List<FileResponse>> GetSearchScopeFilesAsync(long? folderId)
{
    if (folderId is null)
    {
        // Root: Hämta alla filer i systemet
        return await dbContext.Items
            .AsNoTracking()
            .Where(i => i.IsFile)
            .OrderBy(i => i.Name)
            .Select(i => new FileResponse(i.Id, i.Name, i.CreatedAt, i.ParentId, i.ContentPath))
            .ToListAsync();
    }

    // CTE: Hitta alla undermappar för det aktuella scopet
    var descendantFolderIds = await dbContext.Database.SqlQuery<long>($"""
        WITH RECURSIVE Descendants(Id, ParentId) AS (
            SELECT Id, ParentId FROM Items WHERE Id = {folderId} AND IsFile = 0
            UNION ALL
            SELECT i.Id, i.ParentId FROM Items i
            INNER JOIN Descendants d ON i.ParentId = d.Id
            WHERE i.IsFile = 0
        )
        SELECT Id FROM Descendants
        """)
        .ToListAsync();

    // Hämta filer vars ParentId finns i listan över undermappar
    return await dbContext.Items
        .AsNoTracking()
        .Where(i => i.IsFile && i.ParentId.HasValue && descendantFolderIds.Contains(i.ParentId.Value))
        .OrderBy(i => i.Name)
        .Select(i => new FileResponse(i.Id, i.Name, i.CreatedAt, i.ParentId, i.ContentPath))
        .ToListAsync();
}
}
