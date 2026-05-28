using Backend.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Server.Dtos;
using Server.Interfaces;
using Server.Models;

namespace Server.Services;

/// <summary>
/// Service för CRUD-operationer på checklistor.
/// </summary>
public class ChecklistService(AppDbContext dbContext) : IChecklistService
{
    /// <summary>
    /// Skapar en ny checklista.
    /// </summary>
    /// <param name="request">Data för den nya checklistan (namn, kommentarer).</param>
    /// <returns>Den skapade checklistan som <see cref="ChecklistResponse"/>.</returns>
    /// <exception cref="InvalidOperationException">Om en checklista med samma namn redan finns.</exception>
    public async Task<ChecklistResponse?> CreateChecklistAsync(CreateChecklistRequest request)
    {
        var checklistExists = await dbContext.Checklists.AnyAsync(c =>
            c.Name.ToLower() == request.Name.ToLower()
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
            IsCompleted = false,
            Items = request
                .Items.Select(i => new ChecklistItem
                {
                    Name = i.Name,
                    IsCompleted = i.IsCompleted,
                    Comments = i.Comments ?? [],
                })
                .ToList(),
            CreatedAt = DateTime.UtcNow,
            EditedAt = DateTime.UtcNow,
        };
        dbContext.Checklists.Add(checklist);
        await dbContext.SaveChangesAsync();

        return new ChecklistResponse(
            checklist.Id,
            checklist.Name,
            checklist.IsCompleted,
            checklist.Comments,
            checklist.CreatedAt,
            checklist.EditedAt,
            checklist
                .Items.Select(i => new ChecklistItemResponse(
                    i.Id,
                    i.Name,
                    i.IsCompleted,
                    i.Comments
                ))
                .ToList()
        );
    }

    /// <summary>
    /// Tar bort en checklista med angivet ID.
    /// </summary>
    /// <param name="id">Checklistans unika ID.</param>
    /// <returns><c>true</c> om borttagningen lyckades, <c>false</c> om checklistan inte hittades.</returns>
    public async Task<bool> DeleteChecklistAsync(long id)
    {
        var checklist = await dbContext.Checklists.FindAsync(id);
        if (checklist is null)
        {
            return false;
        }

        dbContext.Checklists.Remove(checklist);
        await dbContext.SaveChangesAsync();
        return true;
    }

    /// <summary>
    /// Hämtar alla checklistor.
    /// </summary>
    /// <returns>En lista med <see cref="ChecklistResponse"/>.</returns>
    public async Task<List<ChecklistResponse>> GetAllChecklistsAsync()
    {
        var checklists = await dbContext.Checklists.Include(c => c.Items).ToListAsync();
        return checklists
            .Select(c => new ChecklistResponse(
                c.Id,
                c.Name,
                c.IsCompleted,
                c.Comments,
                c.CreatedAt,
                c.EditedAt,
                c.Items.Select(i => new ChecklistItemResponse(
                        i.Id,
                        i.Name,
                        i.IsCompleted,
                        i.Comments
                    ))
                    .ToList()
            ))
            .ToList();
    }

    /// <summary>
    /// Hämtar en enskild checklista med angivet ID.
    /// </summary>
    /// <param name="id">Checklistans unika ID.</param>
    /// <returns><see cref="ChecklistResponse"/> om funnen, annars <c>null</c>.</returns>
    public async Task<ChecklistResponse?> GetChecklistByIdAsync(long id)
    {
        var checklist = await dbContext
            .Checklists.Include(c => c.Items)
            .FirstOrDefaultAsync(c => c.Id == id);
        if (checklist is null)
        {
            return null;
        }

        return new ChecklistResponse(
            checklist.Id,
            checklist.Name,
            checklist.IsCompleted,
            checklist.Comments,
            checklist.CreatedAt,
            checklist.EditedAt,
            checklist
                .Items.Select(i => new ChecklistItemResponse(
                    i.Id,
                    i.Name,
                    i.IsCompleted,
                    i.Comments
                ))
                .ToList()
        );
    }

    /// <summary>
    /// Uppdaterar en befintlig checklista. Synkar item-listan: nya items läggs till,
    /// befintliga uppdateras, borttagna items tas bort.
    /// </summary>
    /// <param name="id">Checklistans unika ID.</param>
    /// <param name="request">Uppdateringsdata (namn, status, kommentarer, items).</param>
    /// <returns><see cref="ChecklistResponse"/> om uppdateringen lyckades, annars <c>null</c>.</returns>
    public async Task<ChecklistResponse?> UpdateChecklistAsync(
        long id,
        UpdateChecklistRequest request
    )
    {
        // Check om checklistan finns
        var checklist = await dbContext
            .Checklists.Include(c => c.Items)
            .FirstOrDefaultAsync(c => c.Id == id);
        if (checklist is null)
        {
            return null;
        }

        checklist.Name = request.Name;
        checklist.IsCompleted = request.IsCompleted;
        checklist.Comments = request.Comments ?? [];
        checklist.EditedAt = DateTime.UtcNow;

        // Hämta alla befintliga Idn från requesten
        var incomingIds = request.ExistingItems?.Select(i => i.Id).ToHashSet() ?? [];

        // Ta bort items som inte längre finns i requesten
        var toRemove = checklist.Items.Where(i => !incomingIds.Contains(i.Id)).ToList();
        foreach (var remove in toRemove)
        {
            dbContext.Remove(remove);
        }

        // Uppdatera befintliga items
        if (request.ExistingItems is not null)
        {
            foreach (var itemDto in request.ExistingItems)
            {
                var existing = checklist.Items.FirstOrDefault(i => i.Id == itemDto.Id);
                if (existing is not null)
                {
                    existing.Name = itemDto.Name;
                    existing.IsCompleted = itemDto.IsCompleted;
                    existing.Comments = itemDto.Comments ?? [];
                }
            }
        }

        // Lägg till nya items
        if (request.NewItems is not null)
        {
            foreach (var itemDto in request.NewItems)
            {
                checklist.Items.Add(
                    new ChecklistItem
                    {
                        Name = itemDto.Name,
                        IsCompleted = itemDto.IsCompleted,
                        Comments = itemDto.Comments ?? [],
                        ChecklistId = checklist.Id,
                    }
                );
            }
        }

        await dbContext.SaveChangesAsync();

        return new ChecklistResponse(
            checklist.Id,
            checklist.Name,
            checklist.IsCompleted,
            checklist.Comments,
            checklist.CreatedAt,
            checklist.EditedAt,
            checklist
                .Items.Select(i => new ChecklistItemResponse(
                    i.Id,
                    i.Name,
                    i.IsCompleted,
                    i.Comments
                ))
                .ToList()
        );
    }
}
