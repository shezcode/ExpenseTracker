using ExpenseTracker.Domain;
namespace ExpenseTracker.Tests;

public class SmokeTests
{
  [Fact]
  public void DomainCategoryEnum_HasFood()
  {
    Assert.Contains(Category.Food, Enum.GetValues<Category>());
  }
}
