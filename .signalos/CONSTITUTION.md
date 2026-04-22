# Noonly · Product Constitution

> Ratified under SignalOS v1.0.3. This file is the one-and-only source of truth for product invariants. The runtime (SignalOS.NET.Validator.Cli) reads it on every commit.

delivery_mode: fail-hard

## §1 — Invariants

TODO — author the product invariants that the team is willing to die for.

## §2 — Trust Tiers

TODO — list the surfaces, their current tier (T1/T2/T3), and their promotion history.

## §C.3 — Permanently-T3 surfaces

TODO — list surfaces that can never be promoted (payments, PII write paths, etc). Leave this section even if empty; SOSN.Constitutions structural check requires it.

## §3 — Amendment protocol

Amendments require two distinct human co-signers and a SHA-256 hash anchor. See AMENDMENTS.md.
