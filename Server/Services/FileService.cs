using Backend.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Server.Dtos;
using Server.Helpers;
using Server.Interfaces;
using Server.Models;

namespace Server.Services;

public class FileService(AppDbContext dbContext, CancellationManager cancellationManager, IConflictResolverService conflictResolver)
    : IFileService
{
    /// <summary>
    /// Skapar en ny fil. Om en fil med samma namn redan finns i målmappen måste
    /// <c>ConflictResolution</c> anges för att hantera konflikten:
    /// <list type="bullet">
    ///   <item><description><b>Overwrite</b> – Ersätter befintlig fils innehåll på disk och uppdaterar DB-posten.</description></item>
    ///   <item><description><b>AutoRename</b> – Ger den nya filen ett unikt namn (t.ex. "fil (1).pdf") och skapar en ny post.</description></item>
    ///   <item><description><b>ManualRename</b> – Kastar <see cref="InvalidOperationException"/> eftersom namnet måste vara unikt.</description></item>
    /// </list>
    /// Om <c>ConflictResolution</c> är null och en namnkonflikt finns, kastas <see cref="InvalidOperationException"/>.
    /// </summary>
    public Task<FileResponse> CreateFileAsync(CreateFileRequest request, IFormFile fileData)
    {
        return WithCancellationScopeAsync(
            $"create-file:{request.ParentId}:{request.Name}",
            async token =>
            {
                if (fileData is null)
                    throw new ArgumentException("Fildata saknas.");

                string normalizedName = request.Name.ToUpper();
                var existingFile = await dbContext.Items.FirstOrDefaultAsync(
                    i => i.ParentId == request.ParentId
                        && i.Name.ToUpper() == normalizedName
                        && i.IsFile,
                    token
                );

                if (existingFile is not null)
                {
                    if (request.ConflictResolution is null)
                    {
                        throw new InvalidOperationException(
                            $"En fil med namnet '{request.Name}' finns redan i denna mapp. " +
                            $"Skicka med conflictResolution för att hantera konflikten.");
                    }

                    return request.ConflictResolution switch
                    {
                        ConflictEnum.Overwrite => await conflictResolver.OverwriteOnCreateAsync(existingFile, request, fileData, token),
                        ConflictEnum.AutoRename => await conflictResolver.AutoRenameOnCreateAsync(request, fileData, token),
                        ConflictEnum.ManualRename => throw new InvalidOperationException(
                            $"En fil med namnet '{request.Name}' finns redan. ManualRename kräver ett unikt filnamn."),
                        _ => throw new InvalidOperationException("Ogiltig konfliktlösning.")
                    };
                }

                return await conflictResolver.SaveNewFileAsync(request.Name, request.ParentId, fileData, token);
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

                var fullPath = ContentPathHelper.ResolveContentPath(files.ContentPath);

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
                        i.ContentPath, 
                        i.Parent != null ? i.Parent.Name : null))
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
    /// Uppdaterar en fil baserat på dess ID. Om det nya namnet krockar med en befintlig fil
    /// i samma mapp måste <c>ConflictResolution</c> anges för att hantera konflikten:
    /// <list type="bullet">
    ///   <item><description><b>Overwrite</b> – Kopierar källfilens innehåll till den konflikterande filen, tar bort källfilen (DB + disk).</description></item>
    ///   <item><description><b>AutoRename</b> – Ger filen ett unikt namn automatiskt (t.ex. "fil (1).pdf").</description></item>
    ///   <item><description><b>ManualRename</b> – Kastar <see cref="InvalidOperationException"/> eftersom namnet måste vara unikt.</description></item>
    /// </list>
    /// Om <c>ConflictResolution</c> är null och en namnkonflikt finns, kastas <see cref="InvalidOperationException"/>.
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

                var targetParentId = request.ParentId ?? item.ParentId;
                var targetName = request.Name;
                string targetNormalized = targetName.ToUpper();

                var conflictingFile = await dbContext.Items.FirstOrDefaultAsync(
                    i => i.ParentId == targetParentId
                        && i.Name.ToUpper() == targetNormalized
                        && i.IsFile
                        && i.Id != item.Id,
                    token
                );

                if (conflictingFile is not null)
                {
                    if (request.ConflictResolution is null)
                    {
                        throw new InvalidOperationException(
                            $"En fil med namnet '{targetName}' finns redan. " +
                            $"Skicka med conflictResolution för att hantera konflikten.");
                    }

                    return request.ConflictResolution switch
                    {
                        ConflictEnum.Overwrite => await conflictResolver.OverwriteOnUpdateAsync(item, conflictingFile, targetName, token),
                        ConflictEnum.AutoRename => await conflictResolver.AutoRenameOnUpdateAsync(item, request, token),
                        ConflictEnum.ManualRename => throw new InvalidOperationException(
                            $"En fil med namnet '{targetName}' finns redan. ManualRename kräver ett unikt filnamn."),
                        _ => throw new InvalidOperationException("Ogiltig konfliktlösning.")
                    };
                }

                if (request.ParentId.HasValue && request.ParentId != item.ParentId)
                {
                    var targetExists = await PathHelper.IsExistingFolderAsync(
                        dbContext, request.ParentId.Value, token);
                    if (!targetExists)
                        throw new ArgumentException("Målmappen finns inte.");
                }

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
                    : ContentPathHelper.ResolveContentPath(file.ContentPath);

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

    public Task<FileResponse?> UpdateFileWithContentAsync(UpdateFileRequest request, IFormFile? fileData)
    {
        return WithCancellationScopeAsync<FileResponse?>(
            $"update-file-content:{request.Id}",
            async token =>
            {
                if (fileData is null)
                    throw new ArgumentException("Fildata saknas.");

                var item = await dbContext
                    .Items.Where(i => i.Id == request.Id && i.IsFile)
                    .FirstOrDefaultAsync(token);
                if (item is null)
                    throw new KeyNotFoundException("Filen hittades inte.");

                if (!string.Equals(item.Name, request.Name, StringComparison.OrdinalIgnoreCase)
                    || item.ParentId != request.ParentId)
                {
                    var targetParentId = request.ParentId ?? item.ParentId;
                    var conflictingFile = await dbContext.Items.FirstOrDefaultAsync(
                        i => i.ParentId == targetParentId
                            && i.Name.ToUpper() == request.Name.ToUpper()
                            && i.IsFile
                            && i.Id != item.Id,
                        token
                    );

                    if (conflictingFile is not null)
                    {
                        throw new InvalidOperationException(
                            $"En fil med namnet '{request.Name}' finns redan. " +
                            $"Skicka med conflictResolution för att hantera konflikten.");
                    }
                }

                return await conflictResolver.OverwriteFileByIdAsync(item, request.Name, request.ParentId, fileData, token);
            }
        );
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