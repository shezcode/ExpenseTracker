namespace ExpenseTracker.Domain;

public record Expense(
  Guid Id,
  Guid UserId,
  Guid? GroupId,
  Guid CategoryId,
  string Description,
  decimal Amount,
  int Quantity,
  DateTime Date,
  string Notes,
  bool IsReimbursed,
  DateTime CreatedAt);
