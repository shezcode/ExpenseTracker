using ExpenseTracker.Domain;

namespace ExpenseTracker.Tests.Domain;

public class CategoryTests
{
  [Fact]
  public void Category_CanBeConstructedWithAllSpecAttributes()
  {
    var category = new Category(
      Id: Guid.NewGuid(),
      Name: "Food",
      Description: "Meals and groceries",
      CreatedAt: DateTime.UtcNow,
      IsSystem: true,
      SortOrder: 10,
      DefaultMonthlyLimit: 200m,
      CreatedByUserId: null);

    Assert.Equal("Food", category.Name);
    Assert.True(category.IsSystem);
    Assert.Null(category.CreatedByUserId);
    Assert.Equal(10, category.SortOrder);
  }
}
