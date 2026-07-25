namespace ClinicOps.Assistant.Contracts;

public sealed record BookAppointmentToolOutput(
    bool Success,
    string Message,
    Guid? AppointmentId);
