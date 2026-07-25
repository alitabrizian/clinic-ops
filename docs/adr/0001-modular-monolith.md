# ADR-0001: Start With Modular Monolith

- Status: Accepted
- Date: 2026-07-25

## Context

The clinic requires strict business safety, low cost, and future extensibility to billing and lab capabilities.

## Decision

Build phase 1 as a modular monolith in .NET with explicit module boundaries and domain-enforced invariants.

## Alternatives Considered

1. Microservices from day 1
2. Single-layer CRUD application

## Decision Drivers

1. Budget and team size constraints
2. Need for rapid rule discovery and change
3. Requirement for deterministic control over AI actions

## Consequences

Positive:

1. Faster initial delivery and simpler operations
2. Easier local debugging and cross-cutting audits
3. Clean migration path to split modules later

Negative:

1. Strong discipline needed to avoid tight coupling
2. Horizontal scaling strategy deferred until usage grows

## Revisit Trigger

Re-evaluate when:

1. Independent module scaling pressure appears
2. Team ownership expands significantly
3. Deployment cadence or reliability needs differ by module
