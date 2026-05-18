using ExpenseTracker.Domain;
using Spectre.Console;

namespace ExpenseTracker.Presentation;

internal static class AddExpensePrompt
{
  public static Expense Run()
  {
    var categories = new[]
    {
      new Category(Guid.NewGuid(), "Food",          "", DateTime.UtcNow, true, 10, 0m, null),
      new Category(Guid.NewGuid(), "Transport",     "", DateTime.UtcNow, true, 20, 0m, null),
      new Category(Guid.NewGuid(), "Entertainment", "", DateTime.UtcNow, true, 30, 0m, null),
      new Category(Guid.NewGuid(), "Utilities",     "", DateTime.UtcNow, true, 40, 0m, null),
      new Category(Guid.NewGuid(), "Other",         "", DateTime.UtcNow, true, 50, 0m, null),
    };

    string description = AnsiConsole.Ask<string>("Describe the expense: ");
    decimal amount = AnsiConsole.Ask<decimal>("What's the amount?: ");
    Category category = AnsiConsole.Prompt(
      new SelectionPrompt<Category>()
        .Title("Choose from a category: ")
        .AddChoices(categories)
        .UseConverter(c => c.Name));

    return new Expense(
      Id: Guid.NewGuid(),
      UserId: Guid.Empty,
      GroupId: null,
      CategoryId: category.Id,
      Description: description,
      Amount: amount,
      Quantity: 1,
      Date: DateTime.Now,
      Notes: "",
      IsReimbursed: false,
      CreatedAt: DateTime.UtcNow);
  }
}
