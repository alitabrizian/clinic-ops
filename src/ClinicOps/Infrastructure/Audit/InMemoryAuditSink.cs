namespace ClinicOps.Infrastructure.Audit;

public sealed class InMemoryAuditSink : IAuditSink
{
    private readonly List<string> _events = new();

    public IReadOnlyList<string> Events => _events;

    public void Record(string eventName, string correlationId, string initiator, string details)
    {
        _events.Add($"{DateTimeOffset.UtcNow:O}|{eventName}|{correlationId}|{initiator}|{details}");
    }
}
