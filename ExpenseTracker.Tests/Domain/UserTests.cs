using ExpenseTracker.Domain;

namespace ExpenseTracker.Tests.Domain;

public class UserTests
{
  [Fact]
  public void User_CanBeConstructedWithAllSpecAttributes()
  {
    var user = new User(
      Id: Guid.NewGuid(),
      Username: "alice",
      PasswordHash: "pbkdf2-sha256$100000$salt$hash",
      DisplayName: "Alice",
      CreatedAt: DateTime.UtcNow,
      IsActive: true,
      LoginCount: 0,
      MonthlyBudget: 500m
    );

    Assert.Equal("alice", user.Username);
    Assert.True(user.IsActive);
    Assert.Equal(0, user.LoginCount);
    Assert.Equal(500m, user.MonthlyBudget);
  }
}
