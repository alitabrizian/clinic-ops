# Semantic Kernel Integration Plan

Reference: https://learn.microsoft.com/en-us/semantic-kernel/get-started/quick-start-guide?pivots=programming-language-csharp

## Goal

Use Semantic Kernel for natural-language orchestration while preserving strict domain safety.

## Guarded Integration Pattern

1. SK handles intent understanding and tool selection.
2. SK tools call only application service contracts.
3. Application services enforce deterministic business rules.
4. Rule checks and outcomes are always audited.

## Minimum Plugin Surface

1. `BookAppointment`
2. `CancelAppointment`
3. `FindFirstAvailableSlot`
4. `GetPolicyAnswerWithCitations`

## Acceptance Criteria

1. Plugin cannot bypass domain services.
2. Conflicting bookings are always rejected.
3. Policy answers include citations or explicit uncertainty.
4. Every assistant action has correlation ID and audit event.

## Suggested Next Commands

1. Add package:
   - `dotnet add src/ClinicOps/ClinicOps.csproj package Microsoft.SemanticKernel`
2. Add adapter project/module:
   - `src/ClinicOps/Assistant/SemanticKernel`
3. Map SK functions to `BookingToolContract` and future policy contracts.
