using ExpenseTracker.Application;
using ExpenseTracker.DataAccess;
using ExpenseTracker.Presentation;

namespace ExpenseTracker;

class Program
{
  public static void Main()
  {
    var repository = new InMemoryExpenseRepository();
    var service = new ExpenseService(repository);
    MenuPrompt.Run(service);
  }
}
