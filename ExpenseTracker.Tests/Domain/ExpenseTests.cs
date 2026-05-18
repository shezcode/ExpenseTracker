using ExpenseTracker.Domain;

namespace ExpenseTracker.Tests.Domain;

public class ExpenseTests
{
  [Fact]
  public void Expense_CanBeConstructedWithAllSpecAttributes()
  {
    var expense = new Expense(
      Id: Guid.NewGuid(),
      UserId: Guid.NewGuid(),
      GroupId: null,
      CategoryId: Guid.NewGuid(),
      Description: "Lunch",
      Amount: 12.50m,
      Quantity: 1,
      Date: DateTime.Now,
      Notes: "",
      IsReimbursed: false,
      CreatedAt: DateTime.UtcNow);

    Assert.Null(expense.GroupId);
    Assert.False(expense.IsReimbursed);
    Assert.Equal(1, expense.Quantity);
    Assert.Equal(12.50m, expense.Amount);
  }

  [Fact]
  public void Expense_CanBeAGroupExpense_WhenGroupIdIsProvided()
  {
    var groupId = Guid.NewGuid();
    var expense = new Expense(
      Guid.NewGuid(), Guid.NewGuid(), groupId, Guid.NewGuid(),
      "Hotel", 240m, 1, DateTime.Now, "", false, DateTime.UtcNow);

    Assert.Equal(groupId, expense.GroupId);
  }
}
