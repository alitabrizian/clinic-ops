# Architecture Overview

## Scope

The system supports:

1. Appointment scheduling with strict business rule enforcement.
2. Policy Q&A from messy documents with traceable evidence.
3. Conversational assistant that can trigger operations safely.
4. Event-driven smart reactions for operational incidents.

## Chosen Shape: Modular Monolith

A modular monolith in .NET is selected for phase 1.

### Why

1. Lower operational complexity for a single architect/developer.
2. Faster iteration while business rules are still being discovered.
3. Strong internal boundaries that allow gradual service extraction later.

### Rejected Alternative

Microservices from day 1.

### Why Rejected

1. High infrastructure and observability overhead.
2. Premature split before stable domain boundaries.
3. More failure modes for a budget-constrained project.

## Modules

1. Scheduling
2. PolicyKnowledge
3. AssistantOrchestration
4. Notifications
5. Audit
6. Patient

Billing and Lab can be introduced as new modules without violating boundaries.

## AI Safety Boundary

1. Assistant interprets intent.
2. Assistant calls approved tool contracts.
3. Application service validates command.
4. Domain policy enforces invariants.
5. Repository persists accepted decisions.
6. Audit sink records rationale and outcome.

AI can propose actions; only deterministic domain code can approve actions.

## Explainability

Every business action should log:

1. Initiator type (patient/staff/assistant)
2. Command payload hash or summary
3. Rule checks and outcomes
4. Final decision with reason code
5. Correlation ID and timestamp

## AI Downtime Strategy

1. Front-desk manual operations remain available through direct APIs/UI.
2. Domain and application modules have no hard dependency on LLM availability.
3. Assistant failures degrade gracefully to human workflow.
