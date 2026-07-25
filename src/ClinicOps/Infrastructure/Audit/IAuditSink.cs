namespace ClinicOps.Infrastructure.Audit;

public interface IAuditSink
{
    void Record(string eventName, string correlationId, string initiator, string details);
}
