using Server.Models;

namespace Server.Dtos;

public record ConflictRequest(long Id, string Name, long ParentId, ConflictEnum ConflictEnum);
