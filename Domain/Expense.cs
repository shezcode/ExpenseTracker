namespace ExpenseTracker.Domain;

public record Expense(Guid Id, string Description, decimal Amount, Category Category, DateTime Date);





