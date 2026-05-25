using Backend.Infrastructure;
using Server.Dtos;
using Server.Interfaces;
using Server.Models;

namespace Server.Services;

public class FileServiceStub(AppDbContext dbContext) : IFileService
{
    public async Task<FileResponse> CreateFileAsync(CreateFileRequest request)
    {

        // OMPAKETERING av DTO -> ItemModel

        // Kan vara nice att göra namnet på filen unikt med en GUID eller liknande för att undvika kollision????????
        var rootFolder = AppContext.BaseDirectory;
        var uploadPath = Path.Combine(rootFolder, "Uploads");

        var fileName = $"{request.ParentId}/{request.Name}";
        var finalPath = Path.Combine(uploadPath, fileName);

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
        new FileStream(finalPath, FileMode.CreateNew))
        {
            await request.File.CopyToAsync(stream);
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
        // TODO: hämta Item från db (IsFile) → streama filen från disk, returnera FileResponse med ContentUrl
        throw new NotImplementedException();
    }

    public Task<List<FileResponse>> GetFolderFilesAsync(long folderId)
    {
        // TODO: hämta Items från db (ParentId == folderId && IsFile) → mappa utan ContentUrl (lista)
        throw new NotImplementedException();
    }

    public Task<List<FileResponse>> GetAllFilesAsync()
    {
        // TODO: hämta Items från db (IsFile) → mappa utan ContentUrl (lista)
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
