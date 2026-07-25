namespace ClinicOps.Application.Scheduling;

public sealed record BookAppointmentResult(bool Success, string Message, Guid? AppointmentId = null);
