# Clinic System - Start Here

This repository now contains a defendable .NET starter architecture for the mentorship scenario.

## 1) Project Principles (non-negotiable)

1. AI never writes to storage directly.
2. Domain services enforce all business invariants.
3. AI actions are validated, authorized, and audited.
4. Every critical flow has a non-AI fallback path.
5. Decisions are explainable through structured audit records.
6. Module boundaries support future Billing and Lab modules.

## 2) Build Order

1. Finalize rule catalog in `docs/discovery/rule-catalog.md` with stakeholders.
2. Implement and test deterministic scheduling rules first.
3. Expose scheduling through application services.
4. Add policy retrieval with citations and confidence threshold.
5. Add Semantic Kernel orchestration calling approved tools only.
6. Add event-driven smart reactions for cancellations/payment failures.

## 3) What Is Already Scaffolded

- Domain model and policy guardrails for scheduling
- Booking application service and command model
- Audit sink abstraction and in-memory implementation
- Assistant tool contract layer (safe handoff boundary)
- Tests for key booking invariants
- ADR and architecture documentation templates

## 4) Immediate Next Actions

1. Run tests and validate baseline.
2. Extend rule catalog with clinic-specific policy details.
3. Add persistence provider (SQLite/Postgres) behind repository interface.
4. Add Semantic Kernel package and plugin adapter in a separate module.

## 5) Review Defense Checklist

Before review, ensure each major choice has:

1. Why this option was selected.
2. At least one rejected alternative.
3. Operational fallback plan.
4. Observable metrics and audit evidence.
