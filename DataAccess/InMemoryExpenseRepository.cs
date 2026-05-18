using ExpenseTracker.Domain;

namespace ExpenseTracker.DataAccess;

public class InMemoryExpenseRepository : IExpenseRepository
{
    private readonly List<Expense> _expenses = new();
    public void Add(Expense expense) => _expenses.Add(expense);
    public IReadOnlyList<Expense> GetAll() => _expenses;
}