using ExpenseTracker.Application;
using ExpenseTracker.Domain;
using Spectre.Console;

namespace ExpenseTracker.Presentation;

internal static class MenuPrompt
{
    public static void Run(ExpenseService service)
    {
        AnsiConsole.WriteLine("Welcome to Expense Tracker!");
        while (true)
        {
            var choice = AnsiConsole.Prompt(
             new SelectionPrompt<MenuOptions>()
               .Title("Select an option from the menu.")
               .AddChoices(Enum.GetValues<MenuOptions>())
               .UseConverter(option =>
               {
                   return option switch
                   {
                       MenuOptions.AddExpense => "Add expense",
                       MenuOptions.ListExpenses => "List expenses",
                       MenuOptions.Exit => "Exit",
                       _ => option.ToString()
                   };
               })
           );

            switch (choice)
            {
                case MenuOptions.AddExpense:
                    var expense = AddExpensePrompt.Run();
                    service.AddExpense(expense);
                    AnsiConsole.MarkupLine("[green] Expense successfully added![/]");
                    break;
                case MenuOptions.ListExpenses:
                    IReadOnlyList<Expense> expenses = service.GetAllExpenses();
                    AnsiConsole.MarkupLine("[blue] ----------------- EXPENSES -----------------[/]");
                    if (expenses.Count == 0)
                    {
                        AnsiConsole.MarkupLine("[darkorange]No expenses to display[/]");
                    }
                    else
                    {
                        foreach (var exp in expenses)
                        {
                            AnsiConsole.WriteLine(exp.ToString());
                        }
                    }
                    AnsiConsole.MarkupLine("[blue] --------------------------------------------[/]");
                    break;
                case MenuOptions.Exit:
                    AnsiConsole.MarkupLine("[green] Bye![/]");
                    return;
                default:
                    AnsiConsole.WriteLine("this should not even happen but whatever");
                    break;
            }
        }
    }
}