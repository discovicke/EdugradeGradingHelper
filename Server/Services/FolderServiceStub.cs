using Backend.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Server.Dtos;
using Server.Helpers;
using Server.Interfaces;

namespace Server.Services;

public class FolderServiceStub(AppDbContext dbContext) : IFolderService
{
    public Task<FolderResponse> CreateFolderAsync(CreateFolderRequest request)
    {
        throw new NotImplementedException();
    }

    public async Task<FolderResponse?> GetFolderAsync(long id)
    {
        // 1) Hämta root-folder
        var root = await dbContext.Items
            .AsNoTracking()
            .FirstOrDefaultAsync(i => i.Id == id && !i.IsFile);

        if (root is null)
            return null;

        // 2) Bygg träd med max 2 nivåer ner från aktuell folder
        // Vid zippning av mappträdet sen så kan vi ta `maxDepth: null` för att nå hela vägen ner till sista barn
        var tree = await TreeTraversalHelper.BuildTreeAsync<long>(
            rootId: root.Id,
            rootName: root.Name,
            getChildrenAsync: GetChildFoldersAsync,
            maxDepth: 2);

        // 3) Mappa till FolderResponse rekursivt
        return ToFolderResponse(tree, parentId: root.ParentId, path: root.Path, createdAt: root.CreatedAt);
    }

    public async Task<List<FolderResponse>> GetFolderChildrenAsync(long parentId)
    {
        // Valfritt: kontrollera att parent finns och är folder
        var parentExists = await dbContext.Items
            .AsNoTracking()
            .AnyAsync(i => i.Id == parentId && !i.IsFile);

        if (!parentExists)
            return new List<FolderResponse>();

        // Hämta direkta barnmappar
        var directChildren = await dbContext.Items
            .AsNoTracking()
            .Where(i => i.ParentId == parentId && !i.IsFile)
            .Select(i => new { i.Id, i.Name, i.ParentId, i.Path, i.CreatedAt })
            .ToListAsync();

        var result = new List<FolderResponse>(directChildren.Count);

        foreach (var child in directChildren)
        {
            // För /children: depth=1 => barnets direkta barn inkluderas (namn + id osv),
            // men inte djupare nivåer.
            var tree = await TreeTraversalHelper.BuildTreeAsync<long>(
                rootId: child.Id,
                rootName: child.Name,
                getChildrenAsync: GetChildFoldersAsync,
                maxDepth: 1);

            result.Add(ToFolderResponse(tree, child.ParentId, child.Path, child.CreatedAt));
        }

        return result;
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
    
    private async Task<IReadOnlyCollection<(long Id, string Name)>> GetChildFoldersAsync(long parentId, CancellationToken ct)
    {
        var children = await dbContext.Items
            .AsNoTracking()
            .Where(i => i.ParentId == parentId && !i.IsFile)
            .Select(i => new ValueTuple<long, string>(i.Id, i.Name))
            .ToListAsync(ct);

        return children;
    }

    private static FolderResponse ToFolderResponse(
        TreeTraversalHelper.TreeNode<long> node,
        long? parentId,
        string path,
        DateTime createdAt)
    {
        // OBS: Just nu har TreeNode bara Id+Name.
        // För djupare noder saknas CreatedAt/Path/ParentId om vi inte hämtar dessa också.
        // Därför sätter vi rimliga placeholders på barn tills modellen/helpern utökas.
        // Eftersom TreeTraversalHelper.TreeNode idag bara innehåller Id + Name, får barnen inte CreatedAt/Path utan placeholders i mappningen ovan.
        // För produktion bör ni utöka helpern till att bära metadata, t.ex.:
        // TreeNode<TId, TMeta> där TMeta kan innehålla CreatedAt, Path, ParentId
        // eller hämta all metadata i getChildrenAsync och lägg i noden
        var children = node.Children
            .Select(child => new FolderResponse(
                Id: child.Id,
                Name: child.Name,
                CreatedAt: default,
                Path: string.Empty,
                ParentId: node.Id,
                Children: child.Children.Select(grandChild => new FolderResponse(
                    Id: grandChild.Id,
                    Name: grandChild.Name,
                    CreatedAt: default,
                    Path: string.Empty,
                    ParentId: child.Id,
                    Children: new List<FolderResponse>()
                )).ToList()
            ))
            .ToList();

        return new FolderResponse(
            Id: node.Id,
            Name: node.Name,
            CreatedAt: createdAt,
            Path: path,
            ParentId: parentId,
            Children: children
        );
    }
}
