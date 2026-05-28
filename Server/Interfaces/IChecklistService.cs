using Server.Dtos;

namespace Server.Interfaces;

public interface IChecklistService
{
    Task<List<ChecklistResponse>> GetAllChecklistsAsync();
    Task<ChecklistResponse?> GetChecklistByIdAsync(long id);
    Task<bool> DeleteChecklistAsync(long id);
    Task<ChecklistResponse?> UpdateChecklistAsync(long id, UpdateChecklistRequest request);
    Task<ChecklistResponse?> CreateChecklistAsync(CreateChecklistRequest request);
}
