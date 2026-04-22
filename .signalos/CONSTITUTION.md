# Noonly · Product Constitution

> Ratified under SignalOS v1.0.3. This file is the one-and-only source of truth for product invariants. The runtime (SignalOS.NET.Validator.Cli) reads it on every commit.

delivery_mode: fail-hard

## §1 — Invariants

1. **Tenant isolation is absolute.** One tenant's data — documents, metadata, audit logs, embeddings — must never be accessible to another tenant, even through error paths, search results, or AI context windows.
2. **Domain projects never reference infrastructure.** `Noonly.Domain` and `Noonly.Domain.Shared` must not depend on EF Core, HTTP, or any infrastructure namespace. Analyzer SOSN008 enforces this.
3. **Every AI Skill invocation is audited.** Every call to an AI Skill records the Skill version, model lineage, input hash, output, confidence score, and caller identity in the immutable audit log.
4. **Arabic fidelity is load-bearing.** OCR, search, and extraction must pass Arabic-first evaluation suites before release. No Skill ships below its published accuracy target.
5. **Documents are immutable.** Document content is never mutated; every change produces a new version linked to the previous. Deletion only via retention-policy expiry or legal-hold release, both audited.
6. **Permissions are evaluated, not assumed.** Search, retrieval, and API responses never return data the caller is not authorized to access, including in snippets, previews, and AI-generated summaries.
7. **Every primitive has an API contract.** Spaces, Documents, Collections, Pipelines, Skills, and Agents are exposed through versioned REST endpoints with OpenAPI schemas. No capability is UI-only.

## §2 — Trust Tiers

| Surface | Tier | Promoted | Notes |
|---------|------|----------|-------|
| Multi-tenant identity & ABAC | T3 | — | Security-critical; always human-reviewed |
| Document ingestion pipeline | T2 | — | High-volume; integration-tested |
| REST API controllers | T2 | — | Auto-generated from AppServices; integration-tested |
| Space / Collection CRUD | T1 | — | Standard ABP CRUD |
| Search & retrieval | T2 | — | Permission-aware; requires Arabic analyzer tests |
| AI Skills invocation | T3 | — | Audit + accuracy gates |
| Audit log | T3 | — | Immutable append-only; never weakened |

## §C.3 — Permanently-T3 surfaces

- **PII redaction paths** — automatic PII detection and redaction must always be human-reviewed before release.
- **Tenant data export / deletion** — PDPL right-to-erasure flows are permanently T3.
- **Model routing policy** — decisions about which AI model processes tenant data are permanently T3.
- **Break-glass access override** — emergency access bypass is permanently T3 with dual-approval audit.

## §3 — Amendment protocol

Amendments require two distinct human co-signers and a SHA-256 hash anchor. See AMENDMENTS.md.
