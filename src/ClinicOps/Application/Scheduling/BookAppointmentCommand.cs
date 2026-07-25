using ClinicOps.Domain.Scheduling;

namespace ClinicOps.Application.Scheduling;

public sealed record BookAppointmentCommand(
    Guid RequestId,
    Guid DoctorId,
    Guid PatientId,
    ProcedureType ProcedureType,
    DateTimeOffset RequestedStartUtc,
    string Initiator,
    string CorrelationId);
