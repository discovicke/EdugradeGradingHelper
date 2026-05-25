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
            null,
            null
        );
    }

    public Task<FileResponse?> GetFileAsync(long id)
    {
        // TODO: hämta Item från db (IsFile) → streama filen från disk, returnera FileResponse med ContentPath
        throw new NotImplementedException();
    }

    public Task<List<FileResponse>> GetFolderFilesAsync(long folderId)
    {
        // TODO: hämta Items från db (ParentId == folderId && IsFile) → mappa utan ContentPath (lista)
        throw new NotImplementedException();
    }

    public Task<List<FileResponse>> GetAllFilesAsync()
    {
        // TODO: hämta Items från db (IsFile) → mappa utan ContentPath (lista)
        throw new NotImplementedException();
    }

    public Task<FileResponse?> UpdateFileAsync(long id, UpdateFileRequest request)
    {
        // TODO: hämta item → uppdatera Name/ParentId → SaveChangesAsync → mappa
        throw new NotImplementedException();
    }

    public Task<bool> DeleteFileAsync(long id)
    {
        // TODO: hämta item → ta bort fil från disk + db → SaveChangesAsync → returnera true/false
        throw new NotImplementedException();
    }
}
