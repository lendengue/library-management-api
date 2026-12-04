# Shelfwise

> A library management REST API built with Clean Architecture, tactical DDD and a hand-rolled CQRS dispatcher.

<!-- Badges (build, coverage, .NET, license) are added with the CI. -->

## What this project demonstrates

_TBD._

## Architecture

_TBD: layer diagram (Mermaid) and the dependency rule._

## Domain model

_TBD: aggregates diagram, glossary summary and main business rules._

## Example flow

_TBD: checkout → late return → fine → hold released._

## Technical decisions

Architecture decisions are recorded in [`docs/decisions/`](docs/decisions/).

**No commercially licensed dependencies.** This project deliberately does not use
MediatR, AutoMapper or FluentAssertions (all moved to commercial licenses in recent
versions). It ships its own minimal CQRS dispatcher, maps objects by hand and uses
Shouldly for test assertions.

## Running locally

_TBD._

## Running the tests

_TBD._

## Roadmap

_TBD._

## License

[MIT](LICENSE)
