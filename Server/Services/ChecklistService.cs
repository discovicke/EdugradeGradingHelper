using Backend.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Server.Dtos;
using Server.Helpers;
using Server.Interfaces;
using Server.Models;

namespace Server.Services;

/// <summary>
/// Service för CRUD-operationer på checklistor.
/// </summary>
public class ChecklistService(AppDbContext dbContext, CancellationManager cancellationManager)
    : IChecklistService
{
    /// <summary>
    /// Skapar en ny checklista.
    /// </summary>
    /// <param name="request">Data för den nya checklistan (namn, kommentarer).</param>
    /// <returns>Den skapade checklistan som <see cref="ChecklistResponse"/>.</returns>
    /// <exception cref="InvalidOperationException">Om en checklista med samma namn redan finns.</exception>
    public Task<ChecklistResponse?> CreateChecklistAsync(CreateChecklistRequest request)
    {
        return WithCancellationScopeAsync<ChecklistResponse?>(
            $"create-checklist:{request.Name}",
            async token =>
            {
                var checklistExists = await dbContext.Checklists.AnyAsync(
                    c => c.Name.ToUpper() == request.Name.ToUpper(),
                    token
                );
                if (checklistExists)
                {
                    throw new InvalidOperationException(
                        $"En checklista med namnet '{request.Name}' finns redan."
                    );
                }

                var checklist = new Checklist
                {
                    Name = request.Name,
                    Items = request.Items.Select(i => new ChecklistItem { Name = i.Name }).ToList(),
                    CreatedAt = DateTime.UtcNow,
                    EditedAt = DateTime.UtcNow,
                };
                dbContext.Checklists.Add(checklist);
                await dbContext.SaveChangesAsync(token);

                return new ChecklistResponse(
                    checklist.Id,
                    checklist.Name,
                    checklist.CreatedAt,
                    checklist.EditedAt,
                    checklist.Items.Select(i => new ChecklistItemResponse(i.Id, i.Name)).ToList()
                );
            }
        );
    }

    /// <summary>
    /// Tar bort en checklista med angivet ID.
    /// </summary>
    /// <param name="id">Checklistans unika ID.</param>
    /// <returns><c>true</c> om borttagningen lyckades, <c>false</c> om checklistan inte hittades.</returns>
    public Task<bool> DeleteChecklistAsync(long id)
    {
        return WithCancellationScopeAsync(
            $"delete-checklist:{id}",
            async token =>
            {
                var checklist = await dbContext.Checklists.FirstOrDefaultAsync(c => c.Id == id, token);
                if (checklist is null)
                {
                    return false;
                }

                dbContext.Checklists.Remove(checklist);
                await dbContext.SaveChangesAsync(token);
                return true;
            }
        );
    }

    /// <summary>
    /// Hämtar alla checklistor.
    /// </summary>
    /// <returns>En lista med <see cref="ChecklistResponse"/>.</returns>
    public Task<List<ChecklistResponse>> GetAllChecklistsAsync()
    {
        return WithCancellationScopeAsync(
            "get-all-checklists",
            async token =>
            {
                var checklists = await dbContext.Checklists.Include(c => c.Items).ToListAsync(token);
                return checklists
                    .Select(c => new ChecklistResponse(
                        c.Id,
                        c.Name,
                        c.CreatedAt,
                        c.EditedAt,
                        c.Items.Select(i => new ChecklistItemResponse(i.Id, i.Name)).ToList()
                    ))
                    .ToList();
            }
        );
    }

    /// <summary>
    /// Hämtar en enskild checklista med angivet ID.
    /// </summary>
    /// <param name="id">Checklistans unika ID.</param>
    /// <returns><see cref="ChecklistResponse"/> om funnen, annars <c>null</c>.</returns>
    public Task<ChecklistResponse?> GetChecklistByIdAsync(long id)
    {
        return WithCancellationScopeAsync(
            $"get-checklist:{id}",
            async token =>
            {
                var checklist = await dbContext
                    .Checklists.Include(c => c.Items)
                    .FirstOrDefaultAsync(c => c.Id == id, token);
                if (checklist is null)
                {
                    return null;
                }

                return new ChecklistResponse(
                    checklist.Id,
                    checklist.Name,
                    checklist.CreatedAt,
                    checklist.EditedAt,
                    checklist.Items.Select(i => new ChecklistItemResponse(i.Id, i.Name)).ToList()
                );
            }
        );
    }

    /// <summary>
    /// Uppdaterar en befintlig checklista. Synkar item-listan: nya items läggs till,
    /// befintliga uppdateras, borttagna items tas bort.
    /// </summary>
    /// <param name="id">Checklistans unika ID.</param>
    /// <param name="request">Uppdateringsdata (namn, status, kommentarer, items).</param>
    /// <returns><see cref="ChecklistResponse"/> om uppdateringen lyckades, annars <c>null</c>.</returns>
    public Task<ChecklistResponse?> UpdateChecklistAsync(long id, UpdateChecklistRequest request)
    {
        return WithCancellationScopeAsync(
            $"update-checklist:{id}",
            async token =>
            {
                var checklist = await dbContext
                    .Checklists.Include(c => c.Items)
                    .FirstOrDefaultAsync(c => c.Id == id, token);
                if (checklist is null)
                {
                    return null;
                }

                checklist.Name = request.Name;
                checklist.EditedAt = DateTime.UtcNow;

                var incomingIds = request.ExistingItems?.Select(i => i.Id).ToHashSet() ?? [];

                var toRemove = checklist.Items.Where(i => !incomingIds.Contains(i.Id)).ToList();
                foreach (var remove in toRemove)
                {
                    dbContext.Remove(remove);
                }

                if (request.ExistingItems is not null)
                {
                    foreach (var itemDto in request.ExistingItems)
                    {
                        var existing = checklist.Items.FirstOrDefault(i => i.Id == itemDto.Id);
                        if (existing is not null)
                        {
                            existing.Name = itemDto.Name;
                        }
                    }
                }

                if (request.NewItems is not null)
                {
                    foreach (var itemDto in request.NewItems)
                    {
                        checklist.Items.Add(
                            new ChecklistItem { Name = itemDto.Name, ChecklistId = checklist.Id }
                        );
                    }
                }

                await dbContext.SaveChangesAsync(token);

                return new ChecklistResponse(
                    checklist.Id,
                    checklist.Name,
                    checklist.CreatedAt,
                    checklist.EditedAt,
                    checklist.Items.Select(i => new ChecklistItemResponse(i.Id, i.Name)).ToList()
                );
            }
        );
    }

    private async Task<T> WithCancellationScopeAsync<T>(
        string key,
        Func<CancellationToken, Task<T>> operation
    )
    {
        var normalizedKey = $"{nameof(ChecklistService)}:{key}";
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
