# CLAUDE.md — Noonly

This file tells Claude (and any agentic collaborator) how to work inside this repository under SignalOS.NET governance.

## Non-negotiables

1. Do not edit `.signalos/CONSTITUTION.md` without a two-co-signer Amendment landing first in `.signalos/AMENDMENTS.md`.
2. Every PR must pass `signalos validate-constitution` and `signalos validate-gate`. The CI job at `.github/workflows/ci.yml` runs both.
3. Domain projects (`*.Domain`) must never reference infrastructure namespaces. Analyzer SOSN008 enforces this.
4. Test method names must match the regex `^[A-Za-z][A-Za-z0-9]*_Should_[A-Za-z0-9]+_When_[A-Za-z0-9]+`. Analyzer SOSN013 enforces this.

## Where things live

- `.signalos/` — governance (Constitution, Amendments, Belief Map, Audit Trail). Read-only to agents unless an Amendment is in flight.
- `src/` — ABP-layered solution (Domain, Application, EntityFrameworkCore, HttpApi, HttpApi.Host, Web, …).
- `angular/` — Angular 19 console (unless --no-angular was passed to `signalos-net init`).
- `.github/workflows/ci.yml` — governance gate. Must stay green.

## Useful commands

- `signalos-net init` — already run (produced this file).
- `signalos validate-constitution --path .signalos/CONSTITUTION.md --hash-anchor .signalos/AMENDMENTS.md`
- `signalos validate-gate --wave <n> --gate <1..5>`
- `signalos run-hook --name <hook-name>`
