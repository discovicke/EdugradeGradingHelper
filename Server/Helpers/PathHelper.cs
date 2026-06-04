using Backend.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace Server.Helpers;

/// <summary>
/// Hjälpklass för att bygga och hantera paths för items (mappar och filer).
/// Path-format: _root/parentId/parentId/.../itemId
/// 
/// Exempel:
/// - Root folder (ParentId = null, Id = 1): _root/1
/// - Barn av 1 (ParentId = 1, Id = 5): _root/1/5
/// - Barnbarn (ParentId = 5, Id = 10): _root/1/5/10
/// </summary>
public static class PathHelper
{
    private const int MaxDepth = 100;

    /// <summary>
    /// Bygger path för ett nytt item genom att traversera upp från parent.
    /// Returnerar path på format: _root/parentId/parentId/.../itemId
    /// </summary>
    /// <param name="parentId">Item:ets parent, eller null om root-level.</param>
    /// <param name="itemId">Item:ets eget id.</param>
    /// <param name="db">AppDbContext för databasåtkomst.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>Path-sträng, t.ex. "_root/1/5/10".</returns>
    /// <exception cref="ArgumentException">Kastas om parent inte finns eller data är inkonsekvent.</exception>
    public static async Task<string> BuildPathAsync(
        long? parentId,
        long itemId,
        AppDbContext db,
        CancellationToken ct = default)
    {
        var pathParts = new List<string>();

        // Traversera upp från parent till root, samla alla ids
        long? currentId = parentId;
        int safetyCounter = 0;
        while (currentId.HasValue)
        {
            ct.ThrowIfCancellationRequested();

            if (safetyCounter >= MaxDepth)
                throw new InvalidOperationException(
                    "Cykel eller för djup trädstruktur. Path får inte överstiga 100 nivåer.");

            var parent = await db.Items
                .AsNoTracking()
                .FirstOrDefaultAsync(i => i.Id == currentId, cancellationToken: ct);

            if (parent is null)
            {
                throw new ArgumentException(
                    $"Parent med id '{currentId}' hittades inte. Kan inte bygga path.",
                    nameof(parentId));
            }

            pathParts.Insert(0, parent.Id.ToString());
            currentId = parent.ParentId;
            safetyCounter++;
        }

        // Lägg till själva itemets id sist
        pathParts.Add(itemId.ToString());

        // Sätt på prefix
        pathParts.Insert(0, "_root");

        return string.Join("/", pathParts);
    }

    /// <summary>
    /// Kontrollerar om föreslagen förälder skulle skapa en cykel.
    /// Traverserar uppåt från proposedParentId och kontrollerar om itemId påträffas.
    /// Returnerar true om en cykel skulle uppstå.
    /// </summary>
    public static async Task<bool> WouldCreateCycleAsync(
        AppDbContext db,
        long itemId,
        long? proposedParentId,
        CancellationToken ct = default)
    {
        if (proposedParentId is null)
            return false;

        var currentId = proposedParentId;
        int safetyCounter = 0;

        while (currentId.HasValue)
        {
            ct.ThrowIfCancellationRequested();

            if (currentId.Value == itemId)
                return true;

            if (safetyCounter >= MaxDepth)
                return true;

            var parent = await db.Items
                .AsNoTracking()
                .FirstOrDefaultAsync(i => i.Id == currentId, cancellationToken: ct);

            if (parent is null)
                break;

            currentId = parent.ParentId;
            safetyCounter++;
        }

        return false;
    }

    /// <summary>
    /// Verifierar att en parentId pekar på en existerande mapp (inte en fil).
    /// </summary>
    public static async Task<bool> IsExistingFolderAsync(
        AppDbContext db,
        long? parentId,
        CancellationToken ct = default)
    {
        if (parentId is null)
            return true;

        return await db.Items.AnyAsync(
            i => i.Id == parentId && !i.IsFile,
            cancellationToken: ct);
    }

    /// <summary>
    /// Hämtar och beräknar path för ett befintligt item.
    /// Används om man behöver slå upp path för ett item som redan finns i databasen.
    /// </summary>
    /// <param name="itemId">Item:ets id.</param>
    /// <param name="db">AppDbContext för databasåtkomst.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>Path-sträng, eller null om item inte hittas.</returns>
    public static async Task<string?> GetItemPathAsync(
        long itemId,
        AppDbContext db,
        CancellationToken ct = default)
    {
        var item = await db.Items
            .AsNoTracking()
            .FirstOrDefaultAsync(i => i.Id == itemId, cancellationToken: ct);

        if (item is null)
            return null;

        // Om redan lagrad i DB, returnera den
        // Eftersom vi skippar caching så kommer inte detta användas, kommenterar ut det tills vidare
        /* 
            if (!string.IsNullOrEmpty(item.Path))
            return item.Path;
        */

        // Annars beräkna från parent-id
        return await BuildPathAsync(item.ParentId, itemId, db, ct);
    }

    /// <summary>
    /// Validerar att en path är på korrekt format (_root/...).
    /// </summary>
    public static bool IsValidPath(string path)
        => !string.IsNullOrWhiteSpace(path) && path.StartsWith("_root/");
}

