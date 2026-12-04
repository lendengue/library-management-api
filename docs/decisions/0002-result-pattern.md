# 0002 — Result pattern instead of exceptions for expected failures

- **Status:** Accepted
- **Date:** 2026-12-04

## Context

Most failures in a library system are expected business outcomes, not bugs: a member has overdue
loans, a copy is already on loan, a book is not found. Signalling them with exceptions hides them
from method signatures, makes control flow harder to follow and is costly on hot paths.

## Decision

- Domain and application operations that can fail in an expected way return `Result` or
  `Result<T>` (in `Shelfwise.Domain/Abstractions`).
- A failure carries an `Error(Code, Message, Type)`:
  - `Code` is stable and machine-readable (e.g. `Loan.MemberHasOverdueLoans`);
  - `Type` is one of `Validation`, `NotFound`, `Conflict`, `Forbidden`, `BusinessRule`.
  `Error.None` (type `None`) marks success and can never be used to build a failure.
- Errors are catalogued in static classes per aggregate (`LoanErrors`, `HoldErrors`, …).
- `Result<T>.Value` throws `InvalidOperationException` on a failure: reading it without checking
  `IsSuccess` is a programming error.
- Implicit conversions from `T` and from `Error` keep handlers concise (`return error;`, `return value;`).
- The API maps `ErrorType` to `ProblemDetails`: 400, 404, 409, 403 and 422 respectively, with the
  `Code` in `extensions.code`.
- Exceptions remain for truly exceptional situations (broken invariants that indicate a bug,
  infrastructure failures); they become 500 responses.

## Consequences

- Possible failures are visible in signatures and are handled explicitly.
- Callers must check `IsSuccess`; forgetting to do so is caught by the throwing `Value`.
- A little more ceremony than throwing, mitigated by the implicit conversions.
