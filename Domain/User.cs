namespace ExpenseTracker.Domain;

public record User(
  Guid Id,
  string Username,
  string PasswordHash,
  string DisplayName,
  DateTime CreatedAt,
  bool IsActive,
  int LoginCount,
  decimal MonthlyBudget);
