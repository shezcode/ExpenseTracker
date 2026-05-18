using ExpenseTracker.Domain;

namespace ExpenseTracker.DataAccess;

public interface IExpenseRepository
{
    void Add(Expense expense);
    IReadOnlyList<Expense> GetAll();
}