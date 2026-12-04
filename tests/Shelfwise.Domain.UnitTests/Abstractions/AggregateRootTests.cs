using Shelfwise.Domain.Abstractions;

namespace Shelfwise.Domain.UnitTests.Abstractions;

public sealed class AggregateRootTests
{
    [Fact]
    public void AggregateRoot_Raise_AddsEvent()
    {
        var aggregate = new TestAggregate(Guid.CreateVersion7());
        var domainEvent = new SomethingHappened(DateTimeOffset.UtcNow);

        aggregate.DoSomething(domainEvent);

        aggregate.DomainEvents.ShouldHaveSingleItem().ShouldBeSameAs(domainEvent);
    }

    [Fact]
    public void ClearDomainEvents_EmptiesList()
    {
        var aggregate = new TestAggregate(Guid.CreateVersion7());
        aggregate.DoSomething(new SomethingHappened(DateTimeOffset.UtcNow));
        aggregate.DoSomething(new SomethingHappened(DateTimeOffset.UtcNow));

        aggregate.ClearDomainEvents();

        aggregate.DomainEvents.ShouldBeEmpty();
    }

    [Fact]
    public void DomainEvents_CannotBeModifiedFromOutside()
    {
        var aggregate = new TestAggregate(Guid.CreateVersion7());
        aggregate.DoSomething(new SomethingHappened(DateTimeOffset.UtcNow));

        aggregate.DomainEvents.ShouldNotBeAssignableTo<List<IDomainEvent>>();
        var asCollection = (ICollection<IDomainEvent>)aggregate.DomainEvents;
        Should.Throw<NotSupportedException>(() => asCollection.Add(new SomethingHappened(DateTimeOffset.UtcNow)));
        aggregate.DomainEvents.Count.ShouldBe(1);
    }

    private sealed record SomethingHappened(DateTimeOffset OccurredAt) : IDomainEvent;

    private sealed class TestAggregate(Guid id) : AggregateRoot<Guid>(id)
    {
        public void DoSomething(IDomainEvent domainEvent) => Raise(domainEvent);
    }
}
