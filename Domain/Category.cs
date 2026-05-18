namespace ExpenseTracker.Domain;

public record Category(
  Guid Id,
  string Name,
  string Description,
  DateTime CreatedAt,
  bool IsSystem,
  int SortOrder,
  decimal DefaultMonthlyLimit,
  Guid? CreatedByUserId);
