using ExpenseTracker.Domain;
using Spectre.Console;

namespace ExpenseTracker.Presentation;


internal static class AddExpensePrompt
{
    public static Expense Run()
    {
        string description = AnsiConsole.Ask<string>("Describe the expense: ");
        decimal amount = AnsiConsole.Ask<decimal>("What's the amount?: ");
        Category category = AnsiConsole.Prompt(
            new SelectionPrompt<Category>()
            .Title("Choose from a category: ")
            .AddChoices(Enum.GetValues<Category>())
        );
        var newExp = new Expense(
            Guid.NewGuid(),
            description,
            amount,
            category,
            DateTime.Now
        );
        return newExp;
    }
}