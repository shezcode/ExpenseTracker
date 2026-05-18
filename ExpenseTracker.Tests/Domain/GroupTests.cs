using ExpenseTracker.Domain;

namespace ExpenseTracker.Tests.Domain;

public class GroupTests
{
  [Fact]
  public void Group_CanBeConstructedWithAllSpecAttributes()
  {
    var owner = Guid.NewGuid();
    var group = new Group(
      Id: Guid.NewGuid(),
      Name: "Roma 2026",
      Description: "Trip splits",
      CreatedAt: DateTime.UtcNow,
      CreatedByUserId: owner,
      IsArchived: false,
      MaxMembers: 8,
      TargetBudget: 1500m);

    Assert.Equal("Roma 2026", group.Name);
    Assert.Equal(owner, group.CreatedByUserId);
    Assert.False(group.IsArchived);
  }

  [Fact]
  public void Group_MemberUserIds_DefaultsToEmpty()
  {
    var group = new Group(
      Guid.NewGuid(), "g", "", DateTime.UtcNow, Guid.NewGuid(), false, 0, 0m);

    Assert.Empty(group.MemberUserIds);
  }
}
