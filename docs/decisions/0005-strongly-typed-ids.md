# 0005 — Strongly typed ids

- **Status:** Accepted
- **Date:** 2026-12-04

## Context

Every aggregate is identified by a `Guid`. With raw `Guid`s nothing stops a `MemberId` from being
passed where a `LoanId` is expected; the compiler cannot help.

## Decision

Each aggregate and internal entity has its own id type, following one pattern:

```csharp
public readonly record struct BookId(Guid Value)
{
    public static BookId New() => new(Guid.CreateVersion7());
}
```

- `readonly record struct`: no allocation, value equality and a readable `ToString()` for free.
- `Guid.CreateVersion7()` (built into .NET since 9): time-ordered, so it indexes well in
  PostgreSQL. No extra package is needed.
- Ids are created in the domain (`New()`), not by the database, so an aggregate is complete
  (and can raise events that reference its id) before it is saved.
- EF Core stores them as `uuid` through value converters (added with the persistence layer).
- The API exposes them as plain `Guid`s; endpoints wrap/unwrap them at the boundary.

The concrete ids (`BookId`, `CopyId`, `MemberId`, `LoanId`, `HoldId`, `FineId`) are created
together with their aggregates.

## Consequences

- Mixing up ids is a compile-time error.
- One small type per aggregate, plus one value converter each in Infrastructure.
- `default(BookId)` is `Guid.Empty`; ids must always come from `New()` or from persisted data.
