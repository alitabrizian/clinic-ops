namespace ClinicOps.Domain.Scheduling;

public sealed class SchedulingPolicy
{
    private readonly Dictionary<ProcedureType, TimeSpan> _procedureDurations = new()
    {
        [ProcedureType.GeneralConsultation] = TimeSpan.FromMinutes(20),
        [ProcedureType.Physiotherapy] = TimeSpan.FromMinutes(45),
        [ProcedureType.BloodTest] = TimeSpan.FromMinutes(15),
        [ProcedureType.Ultrasound] = TimeSpan.FromMinutes(30)
    };

    public TimeSpan LateCancellationWindow { get; init; } = TimeSpan.FromHours(24);

    public int NoShowEscalationThreshold { get; init; } = 3;

    public TimeSpan GetDuration(ProcedureType procedureType)
    {
        return _procedureDurations[procedureType];
    }

    public void ValidateBookingTime(DateTimeOffset nowUtc, DateTimeOffset startUtc)
    {
        if (startUtc <= nowUtc)
        {
            throw new BusinessRuleViolationException("Cannot book an appointment in the past.");
        }
    }

    public bool IsLateCancellation(DateTimeOffset nowUtc, DateTimeOffset startUtc)
    {
        return startUtc - nowUtc < LateCancellationWindow;
    }

    public bool ShouldEscalateNoShows(int noShowCount)
    {
        return noShowCount >= NoShowEscalationThreshold;
    }
}
