namespace ExpenseTracker.Domain;

public record Group(
  Guid Id,
  string Name,
  string Description,
  DateTime CreatedAt,
  Guid CreatedByUserId,
  bool IsArchived,
  int MaxMembers,
  decimal TargetBudget)
{
  public List<Guid> MemberUserIds { get; init; } = new();
}
