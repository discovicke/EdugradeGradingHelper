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

    public async Task<FolderResponse?> UpdateFolderAsync(long id, UpdateFolderRequest request)
    {
        // TODO: hämta item → uppdatera Name/ParentId → SaveChangesAsync → mappa svar
        try
        {
            var item = await _dbContext.Items.FirstOrDefaultAsync(i => i.Id == id && !i.IsFile);

             if (item == null)
            {
                return null;
            }

             if (!string.IsNullOrWhiteSpace(request.Name))
            {
                item.Name = request.Name;
            }

             if (request.ParentId.HasValue)
            {
                item.ParentId = request.ParentId.Value;
            }

            await _dbContext.SaveChangesAsync();

            // Viktors mappning här:
            throw new NotImplementedException("Väntar på Viktors mappning av Item → FolderResponse");
            //
           
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException($"Ett fel uppstod vid uppdatering av mapp {id}.", ex);
        }
       
    }

    public async Task<bool> DeleteFolderAsync(long id)
    {
        try
        {
            var item = await _dbContext.Items.FirstOrDefaultAsync(i => i.Id == id && !i.IsFile);

            if (item == null)
            {
                return false;
            }

            _dbContext.Items.Remove(item);
            await _dbContext.SaveChangesAsync();

            return true;
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException($"Ett fel uppstod när mapp {id} skulle raderas.", ex);
        }
        
    }
}
