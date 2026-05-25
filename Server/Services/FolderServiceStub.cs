using Backend.Infrastructure;
using Server.Dtos;
using Server.Interfaces;
using Microsoft.EntityFrameworkCore;
using Server.Models;

namespace Server.Services;

public class FolderServiceStub : IFolderService
{
    private readonly AppDbContext _dbContext;

    public FolderServiceStub(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<FolderResponse> CreateFolderAsync(CreateFolderRequest request)
    {
        // TODO: validera → bygg Item → dbContext.Items.Add → SaveChangesAsync → mappa svar
        throw new NotImplementedException();
    }

    public Task<FolderResponse?> GetFolderAsync(long id)
    {
        // TODO: dbContext.Items.Include(Children).FirstOrDefaultAsync → mappa
        throw new NotImplementedException();
    }

    public Task<List<FolderResponse>> GetFolderChildrenAsync(long parentId)
    {
        // TODO: dbContext.Items.Where(ParentId == parentId).Include(Children).ToListAsync → mappa
        throw new NotImplementedException();
    }

    public Task<List<FolderResponse>> GetRootFoldersAsync()
    {
        // TODO: dbContext.Items.Where(ParentId == null).Include(Children).ToListAsync → mappa
        throw new NotImplementedException();
    }

    public Task<FolderResponse?> UpdateFolderAsync(long id, UpdateFolderRequest request)
    {
        // TODO: hämta item → uppdatera Name/ParentId → SaveChangesAsync → mappa svar
        throw new NotImplementedException();
    }

    public Task<bool> DeleteFolderAsync(long id)
    {
        // TODO: hämta item → ta bort → SaveChangesAsync → returnera true/false
        throw new NotImplementedException();
    }
}
