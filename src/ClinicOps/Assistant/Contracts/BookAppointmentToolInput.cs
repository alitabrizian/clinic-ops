using ClinicOps.Domain.Scheduling;

namespace ClinicOps.Assistant.Contracts;

public sealed record BookAppointmentToolInput(
    Guid DoctorId,
    Guid PatientId,
    ProcedureType ProcedureType,
    DateTimeOffset RequestedStartUtc,
    string CorrelationId);
