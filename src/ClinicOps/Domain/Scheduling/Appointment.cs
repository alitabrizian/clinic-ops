namespace ClinicOps.Domain.Scheduling;

public sealed class Appointment
{
    public Guid Id { get; }
    public Guid DoctorId { get; }
    public Guid PatientId { get; }
    public ProcedureType ProcedureType { get; }
    public DateTimeOffset StartUtc { get; }
    public DateTimeOffset EndUtc { get; }
    public AppointmentStatus Status { get; private set; }

    public Appointment(
        Guid id,
        Guid doctorId,
        Guid patientId,
        ProcedureType procedureType,
        DateTimeOffset startUtc,
        DateTimeOffset endUtc)
    {
        Id = id;
        DoctorId = doctorId;
        PatientId = patientId;
        ProcedureType = procedureType;
        StartUtc = startUtc;
        EndUtc = endUtc;
        Status = AppointmentStatus.Scheduled;
    }

    public void Cancel()
    {
        if (Status != AppointmentStatus.Scheduled)
        {
            throw new BusinessRuleViolationException("Only scheduled appointments can be cancelled.");
        }

        Status = AppointmentStatus.Cancelled;
    }

    public bool Overlaps(DateTimeOffset otherStartUtc, DateTimeOffset otherEndUtc)
    {
        return StartUtc < otherEndUtc && otherStartUtc < EndUtc && Status == AppointmentStatus.Scheduled;
    }
}
