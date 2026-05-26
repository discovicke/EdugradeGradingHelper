using Backend.Infrastructure;
using Server.Dtos;
using Server.Interfaces;
using Server.Models;
using Microsoft.EntityFrameworkCore;

namespace Server.Services;

public class FileService(AppDbContext dbContext) : IFileService
{
    private sealed record ItemProjection(long Id, string Name, DateTime CreatedAt, bool IsFile, long? ParentId);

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

        return new FileResponse(
            item.Id,
            null,
            item.CreatedAt,
            null
        );
    }

    /// <summary>
    /// Hämtar metadatan från en specifik fil baserat på dess ID. 
    /// Den returnerar null om filen inte finns eller om den inte är en fil.  
    /// </summary>
    public async Task<FileResponse?> GetFileAsync(long id)
    {
        var files = await dbContext.Items.FirstOrDefaultAsync(file => file.Id == id);

        if (files is null)
            throw new KeyNotFoundException("Filen hittades inte.");

        var uploadPath = Path.Combine(Directory.GetCurrentDirectory(), "Uploads");
        var fullPath = Path.Combine(uploadPath, files.Id.ToString());

        if (!File.Exists(fullPath))
            throw new KeyNotFoundException("Filen hittades inte.");

        return new FileResponse(
            files.Id,
            files.Name,
            files.CreatedAt,
            files.ParentId
        );
    }

    /// <summary>
    /// Hämtar alla filer som finns i en specifik folder baserat på folderns ID. Returnerar en lista med filernas metadatan. 
    /// Returnerar en tom lista om foldern inte finns eller om den inte innehåller några filer.
    /// </summary>

    public async Task<List<FileResponse>> GetFolderFilesAsync(long parentId)
    {
        var folder = await dbContext.Items.FirstOrDefaultAsync(item => item.Id == parentId && !item.IsFile);
        if (folder is null)
            throw new KeyNotFoundException("Mappen hittades inte.");

        return folder.Children.Where(item => item.IsFile).Select(file => new FileResponse(
            file.Id,
            file.Name,
            file.CreatedAt,
            file.ParentId
            )).ToList();
    }

    /// <summary>
    /// Hämtar alla filer som är relevanta för en mappvy:
    /// filer i nuvarande mapp, alla parent-mappar upp till root och alla undermappar.
    /// Resultatet dedupliceras på fil-id.
    /// </summary>
    public async Task<List<FileResponse>> GetRelevantFilesForFolderAsync(long folderId)
    {
        var items = await dbContext.Items
            .AsNoTracking()
            .Select(i => new ItemProjection(i.Id, i.Name, i.CreatedAt, i.IsFile, i.ParentId))
            .ToListAsync();

        var foldersById = items
            .Where(i => !i.IsFile)
            .ToDictionary(i => i.Id);

        if (!foldersById.ContainsKey(folderId))
            throw new KeyNotFoundException("Mappen hittades inte.");

        var relevantFolderIds = new HashSet<long>();

        AddAncestorsAndCurrent(folderId, foldersById, relevantFolderIds);
        AddDescendants(folderId, foldersById, relevantFolderIds);

        var files = items
            .Where(i => i.IsFile && i.ParentId.HasValue && relevantFolderIds.Contains(i.ParentId.Value))
            .GroupBy(i => i.Id)
            .Select(g => g.First())
            .OrderBy(i => i.ParentId)
            .ThenBy(i => i.Name)
            .Select(i => new FileResponse(i.Id, i.Name, i.CreatedAt, i.ParentId))
            .ToList();

        return files;
    }

    /// <summary> 
    /// Hämtar alla filer, vet inte om vi behöver den just nu men vi får se.
    ///  </summary>
    public async Task<List<FileResponse>> GetAllFilesAsync()
    {
        var files = await dbContext.Items.Where(file => file.IsFile).ToListAsync();
        if (files is null || !files.Any())
            throw new KeyNotFoundException("Inga filer hittades.");

        return files.Select(file => new FileResponse(
            file.Id,
            file.Name,
            file.CreatedAt,
            file.ParentId
            )).ToList();
    }

    /// <summary>
    /// Uppdaterar en fil baserat på dess ID. Och returnerar namnet och parentId. 
    /// Returnerar null om filen inte finns eller om den inte är en fil.
    /// </summary>

    public async Task<FileResponse?> UpdateFileAsync(UpdateFileRequest request)
    {
        var item = await dbContext.Items.Where(i => i.Id == request.Id && i.IsFile).FirstOrDefaultAsync();
        if (item is null)
            throw new KeyNotFoundException("Filen hittades inte.");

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

    /// <summary>
    /// Raderar en fil baserat på dess ID. Den tar bort både filen från disk och dess metadata från databasen. 
    /// Returnerar true om raderingen lyckas
    /// </summary>
    public async Task<bool> DeleteFileAsync(long id)
    {
        var file = await dbContext.Items.FirstOrDefaultAsync(file => file.Id == id && file.IsFile);
        if (file is null)
            throw new KeyNotFoundException("Filen hittades inte.");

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

    /// <summary>
    /// Lägger till startmappen och alla dess föräldrar upp till root i uppsättningen av relevanta mapp-id:n.
    /// Har cirkelskydd via visited-set.
    /// </summary>
    private static void AddAncestorsAndCurrent(
        long startFolderId,
        IReadOnlyDictionary<long, ItemProjection> foldersById,
        ISet<long> relevantFolderIds)
    {
        var visited = new HashSet<long>();
        long? currentId = startFolderId;

        while (currentId.HasValue && visited.Add(currentId.Value))
        {
            if (!foldersById.TryGetValue(currentId.Value, out var folder))
                break;

            relevantFolderIds.Add(folder.Id);
            currentId = folder.ParentId;
        }
    }

    /// <summary>
    /// Lägger till startmappen och hela dess subtree (alla descendants) i uppsättningen av relevanta mapp-id:n.
    /// Traverseringen görs breadth-first och har cirkelskydd via visited-set.
    /// </summary>
    private static void AddDescendants(
        long startFolderId,
        IReadOnlyDictionary<long, ItemProjection> foldersById,
        ISet<long> relevantFolderIds)
    {
        var childrenByParent = foldersById.Values
            .Where(f => f.ParentId.HasValue)
            .GroupBy(f => f.ParentId!.Value)
            .ToDictionary(g => g.Key, g => g.Select(f => f.Id).ToList());

        var queue = new Queue<long>();
        var visited = new HashSet<long>();
        queue.Enqueue(startFolderId);

        while (queue.Count > 0)
        {
            var currentId = queue.Dequeue();
            if (!visited.Add(currentId))
                continue;

            relevantFolderIds.Add(currentId);

            if (!childrenByParent.TryGetValue(currentId, out var children))
                continue;

            foreach (var childId in children)
            {
                queue.Enqueue(childId);
            }
        }
    }
}

