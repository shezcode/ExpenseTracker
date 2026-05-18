using ExpenseTracker.DataAccess;
using ExpenseTracker.Domain;

namespace ExpenseTracker.Application;

public class ExpenseService
{
    private readonly IExpenseRepository _repository;
    public ExpenseService(IExpenseRepository repository) => _repository = repository;
    public void AddExpense(Expense expense) => _repository.Add(expense);
    public IReadOnlyList<Expense> GetAllExpenses() => _repository.GetAll();
}