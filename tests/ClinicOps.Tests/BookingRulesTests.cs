using ClinicOps.Application.Scheduling;
using ClinicOps.Domain.Scheduling;
using ClinicOps.Infrastructure.Audit;
using Xunit;

namespace ClinicOps.Tests;

public sealed class BookingRulesTests
{
    [Fact]
    public void Book_ShouldReject_WhenDoctorAlreadyBookedForOverlappingSlot()
    {
        var repository = new InMemoryAppointmentRepository();
        var policy = new SchedulingPolicy();
        var audit = new InMemoryAuditSink();
        var service = new BookingApplicationService(repository, policy, audit);

        var now = new DateTimeOffset(2026, 7, 25, 12, 0, 0, TimeSpan.Zero);
        var requestedStart = now.AddDays(1);
        var doctorId = Guid.NewGuid();

        var accepted = service.Book(new BookAppointmentCommand(
            RequestId: Guid.NewGuid(),
            DoctorId: doctorId,
            PatientId: Guid.NewGuid(),
            ProcedureType: ProcedureType.Physiotherapy,
            RequestedStartUtc: requestedStart,
            Initiator: "staff",
            CorrelationId: "test-corr-1"), now);

        var rejected = service.Book(new BookAppointmentCommand(
            RequestId: Guid.NewGuid(),
            DoctorId: doctorId,
            PatientId: Guid.NewGuid(),
            ProcedureType: ProcedureType.Physiotherapy,
            RequestedStartUtc: requestedStart,
            Initiator: "assistant",
            CorrelationId: "test-corr-2"), now);

        Assert.True(accepted.Success);
        Assert.False(rejected.Success);
        Assert.Contains("already booked", rejected.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Book_ShouldReject_WhenRequestedTimeIsInPast()
    {
        var repository = new InMemoryAppointmentRepository();
        var policy = new SchedulingPolicy();
        var audit = new InMemoryAuditSink();
        var service = new BookingApplicationService(repository, policy, audit);

        var now = new DateTimeOffset(2026, 7, 25, 12, 0, 0, TimeSpan.Zero);
        var result = service.Book(new BookAppointmentCommand(
            RequestId: Guid.NewGuid(),
            DoctorId: Guid.NewGuid(),
            PatientId: Guid.NewGuid(),
            ProcedureType: ProcedureType.GeneralConsultation,
            RequestedStartUtc: now.AddMinutes(-5),
            Initiator: "staff",
            CorrelationId: "test-corr-3"), now);

        Assert.False(result.Success);
        Assert.Contains("past", result.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Policy_ShouldMarkLateCancellation_WhenWithinWindow()
    {
        var policy = new SchedulingPolicy();
        var now = new DateTimeOffset(2026, 7, 25, 12, 0, 0, TimeSpan.Zero);
        var appointmentStart = now.AddHours(4);

        var isLate = policy.IsLateCancellation(now, appointmentStart);

        Assert.True(isLate);
    }

    [Theory]
    [InlineData(2, false)]
    [InlineData(3, true)]
    [InlineData(4, true)]
    public void Policy_ShouldEscalateNoShows_BasedOnThreshold(int noShows, bool expected)
    {
        var policy = new SchedulingPolicy();

        var shouldEscalate = policy.ShouldEscalateNoShows(noShows);

        Assert.Equal(expected, shouldEscalate);
    }
}
