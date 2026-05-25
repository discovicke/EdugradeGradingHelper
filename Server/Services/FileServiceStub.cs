using Server.Dtos;
using Server.Interfaces;

namespace Server.Services;

public class FileServiceStub : IFileService
{
    public Task<FileResponse> CreateFileAsync(CreateFileRequest request)
    {
        // TODO: spara filström till Uploads/{parentId}/ , skapa Item i db med sökvägen, returnera response
        throw new NotImplementedException();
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
