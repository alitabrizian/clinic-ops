using ClinicOps.Domain.Scheduling;
using ClinicOps.Infrastructure.Audit;

namespace ClinicOps.Application.Scheduling;

public sealed class BookingApplicationService
{
    private readonly IAppointmentRepository _repository;
    private readonly SchedulingPolicy _policy;
    private readonly IAuditSink _auditSink;

    public BookingApplicationService(
        IAppointmentRepository repository,
        SchedulingPolicy policy,
        IAuditSink auditSink)
    {
        _repository = repository;
        _policy = policy;
        _auditSink = auditSink;
    }

    public BookAppointmentResult Book(BookAppointmentCommand command, DateTimeOffset nowUtc)
    {
        try
        {
            _policy.ValidateBookingTime(nowUtc, command.RequestedStartUtc);

            var duration = _policy.GetDuration(command.ProcedureType);
            var requestedEnd = command.RequestedStartUtc + duration;

            var existingDoctorAppointments = _repository.GetDoctorAppointments(command.DoctorId);
            var conflict = existingDoctorAppointments.Any(a => a.Overlaps(command.RequestedStartUtc, requestedEnd));
            if (conflict)
            {
                _auditSink.Record(
                    "BookingRejected",
                    command.CorrelationId,
                    command.Initiator,
                    "Rule:DoctorCannotBeDoubleBooked");

                return new BookAppointmentResult(false, "Doctor is already booked for the requested time.");
            }

            var appointment = new Appointment(
                id: Guid.NewGuid(),
                doctorId: command.DoctorId,
                patientId: command.PatientId,
                procedureType: command.ProcedureType,
                startUtc: command.RequestedStartUtc,
                endUtc: requestedEnd);

            _repository.Add(appointment);

            _auditSink.Record(
                "BookingAccepted",
                command.CorrelationId,
                command.Initiator,
                $"AppointmentId:{appointment.Id}|DurationMinutes:{duration.TotalMinutes}");

            return new BookAppointmentResult(true, "Appointment booked.", appointment.Id);
        }
        catch (BusinessRuleViolationException ex)
        {
            _auditSink.Record(
                "BookingRejected",
                command.CorrelationId,
                command.Initiator,
                $"RuleViolation:{ex.Message}");

            return new BookAppointmentResult(false, ex.Message);
        }
    }
}
