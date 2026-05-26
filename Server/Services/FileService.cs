using Backend.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Server.Dtos;
using Server.Interfaces;
using Server.Models;

namespace Server.Services;

public class FileService(AppDbContext dbContext) : IFileService
{
    public async Task<FileResponse> CreateFileAsync(CreateFileRequest request, IFormFile fileData)
    {
        if (request.ParentId.HasValue)
        {
            var parentExists = await dbContext.Items.AnyAsync(i => i.Id == request.ParentId.Value);
            if (!parentExists)
            {
                throw new KeyNotFoundException($"ParentId {request.ParentId} finns inte i databasen.");
            }
        }

        var uploadPath = Path.Combine(Directory.GetCurrentDirectory(), "Uploads");

        // Här kollar den helt enkelt om det finns en referens till parentId och om inte så antar den att vi vill till _root.
        var subPath = request.ParentId?.ToString() ?? "_root";
        var fileName = $"{subPath}/{request.Name}";
        var finalContentPath = Path.Combine(uploadPath, fileName);

        // TODO: Se till att den inte kan skapa directories, utan den bara säger NEJEJE! om mappen inte finns.
        // DEN tillåter dock att lägga saker i specifikt _root ofc.
        Directory.CreateDirectory(Path.GetDirectoryName(finalContentPath)!); // TODO: Fixa null checken ordentligt istället för att silencea den.

        var item = new Item
        {
            Name = request.Name,
            IsFile = true,
            ParentId = request.ParentId,
            Path = fileName,
        };

        dbContext.Add(item);
        await dbContext.SaveChangesAsync();

        await using (var stream =
        new FileStream(finalContentPath, FileMode.CreateNew))
        {
            await fileData.CopyToAsync(stream);
        }

        return new FileResponse(
            item.Id,
            null,
            item.CreatedAt,
            null,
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
            return null;

        var uploadPath = Path.Combine(Directory.GetCurrentDirectory(), "Uploads");
        var fullPath = Path.Combine(uploadPath, files.Path);

        if (!File.Exists(fullPath))
            return null;

        return new FileResponse(
            files.Id,
            files.Name,
            files.CreatedAt,
            files.Path,
            files.ParentId
        );
    }
    public Task<List<FileResponse>> GetFolderFilesAsync(long folderId)
    {
        // TODO: hämta Items från db (ParentId == folderId && IsFile) → mappa utan ContentPath (lista)
        throw new NotImplementedException();
    }

    /// <summary> 
    /// Hämtar alla filer, vet inte om vi behöver den just nu men vi får se.
    ///  </summary>
    public async Task<List<FileResponse>> GetAllFilesAsync()
    {
        var files = await dbContext.Items.Where(file => file.IsFile).ToListAsync();

        return files.Select(file => new FileResponse(
            file.Id,
            file.Name,
            file.CreatedAt,
            file.Path,
            file.ParentId
            )).ToList();
    }

    public Task<FileResponse?> UpdateFileAsync(long id, UpdateFileRequest request)
    {
        // TODO: hämta item → uppdatera Name/ParentId → SaveChangesAsync → mappa
        throw new NotImplementedException();
    }

    /// <summary>
    /// Raderar en fil baserat på dess ID. Den tar bort både filen från disk och dess metadata från databasen. 
    /// Returnerar true om raderingen lyckas
    /// </summary>
    public async Task<bool> DeleteFileAsync(long id)
    {
        var file = await dbContext.Items.FirstOrDefaultAsync(file => file.Id == id && file.IsFile);
        if (file is null)
            return false;

        dbContext.Items.Remove(file);
        await dbContext.SaveChangesAsync();

        var uploadPath = Path.Combine(Directory.GetCurrentDirectory(), "Uploads");
        var fullPath = Path.Combine(uploadPath, file.Path);

        if (File.Exists(fullPath))
        {
            File.Delete(fullPath);
        }
        return true;
    }
}
