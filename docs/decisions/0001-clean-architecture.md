# 0001 — Clean Architecture with a tactical DDD domain

- **Status:** Accepted
- **Date:** 2026-12-04

## Context

Shelfwise is a portfolio project whose focus is modelling and architecture quality rather than
feature count. The business rules (loan limits, renewals, hold queues, fines) are the interesting
part and must be testable without a database or a web server.

## Decision

- The solution has four layers, each in its own project:
  - `Shelfwise.Domain`: aggregates, entities, value objects, domain events, `Result`/`Error`. No external dependencies (no EF Core, no ASP.NET Core).
  - `Shelfwise.Application`: use cases (commands, queries, handlers, validators) and ports (interfaces). Depends only on Domain.
  - `Shelfwise.Infrastructure`: EF Core, outbox, e-mail, Identity, background jobs. Depends on Application and Domain.
  - `Shelfwise.Api`: Minimal API endpoints and the composition root. Depends on everything.
- The dependency rules are enforced by architecture tests (NetArchTest), not by convention.
- Domain building blocks live in `Shelfwise.Domain/Abstractions`:
  - `Entity<TId>`: equality by concrete type and Id.
  - `AggregateRoot<TId>`: collects `IDomainEvent`s through a protected `Raise()`; they are read through `DomainEvents` and cleared with `ClearDomainEvents()` once dispatched.
- **No `ValueObject` base class.** Value objects are `sealed record`s, which already give
  immutability-by-default and structural equality. A value object that holds a collection
  (e.g. a list of authors) overrides `Equals`/`GetHashCode` by hand, because records compare
  collections by reference.

## Consequences

- The domain can be unit-tested in isolation, quickly and without mocks.
- Some mapping code is needed between layers (done by hand, see the README).
- A base `ValueObject` with `GetEqualityComponents()` is not needed; the rare collection-holding
  value object must remember to implement equality itself, and its tests must cover it.
