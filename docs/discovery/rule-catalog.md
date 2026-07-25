# Scheduling Rule Catalog (Initial)

Status: Draft for stakeholder validation

## Invariants

1. A doctor cannot be double-booked for overlapping times.
2. Appointment length is derived from procedure type.
3. Appointments cannot be booked in the past.
4. Cancellations within the configured late window are flagged for consequences.
5. Repeated no-shows trigger escalation status.
6. Waitlist offers are processed by deterministic priority rules.
7. Appointment changes must preserve resource availability.
8. Only authorized roles can override conflict rules.
9. Every booking/cancellation/no-show action is auditable.
10. Assistant-originated operations use the same rule pipeline as staff operations.

## Open Questions

1. Exact late cancellation threshold by department.
2. Penalty model for no-shows by patient category.
3. Waitlist ranking policy (time waiting, urgency, insurance constraints).
4. Overbooking policy exceptions (if any).
5. Department-specific slot templates and blackout times.
