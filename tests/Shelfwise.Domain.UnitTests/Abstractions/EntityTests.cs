using Shelfwise.Domain.Abstractions;

namespace Shelfwise.Domain.UnitTests.Abstractions;

public sealed class EntityTests
{
    [Fact]
    public void Entity_WithSameId_AreEqual()
    {
        var id = TestId.New();
        var first = new TestEntity(id);
        var second = new TestEntity(id);

        first.Equals(second).ShouldBeTrue();
        (first == second).ShouldBeTrue();
        (first != second).ShouldBeFalse();
        first.GetHashCode().ShouldBe(second.GetHashCode());
    }

    [Fact]
    public void Entity_WithDifferentId_AreNotEqual()
    {
        var first = new TestEntity(TestId.New());
        var second = new TestEntity(TestId.New());

        first.Equals(second).ShouldBeFalse();
        (first == second).ShouldBeFalse();
        (first != second).ShouldBeTrue();
    }

    [Fact]
    public void Entity_WithSameIdButDifferentType_AreNotEqual()
    {
        var id = TestId.New();
        Entity<TestId> first = new TestEntity(id);
        Entity<TestId> second = new OtherTestEntity(id);

        first.Equals(second).ShouldBeFalse();
        first.Equals((object)second).ShouldBeFalse();
        (first == second).ShouldBeFalse();
    }

    [Fact]
    public void Entity_ComparedWithNull_IsNotEqual()
    {
        var entity = new TestEntity(TestId.New());
        TestEntity? missing = null;

        entity.Equals(missing).ShouldBeFalse();
        (entity == missing).ShouldBeFalse();
        (missing == entity).ShouldBeFalse();
        (missing == null).ShouldBeTrue();
    }

    private readonly record struct TestId(Guid Value)
    {
        public static TestId New() => new(Guid.CreateVersion7());
    }

    private sealed class TestEntity(TestId id) : Entity<TestId>(id);

    private sealed class OtherTestEntity(TestId id) : Entity<TestId>(id);
}
