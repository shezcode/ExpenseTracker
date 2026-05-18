using ExpenseTracker.DataAccess;
using ExpenseTracker.Presentation;

class Program
{
  public static void Main()
  {
    var repository = new InMemoryExpenseRepository();
    var service = new ExpenseService(repository);
    MenuPrompt.Run(service);
  }
}
