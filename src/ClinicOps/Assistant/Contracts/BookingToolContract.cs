using ClinicOps.Application.Scheduling;

namespace ClinicOps.Assistant.Contracts;

public sealed class BookingToolContract
{
    private readonly BookingApplicationService _bookingService;

    public BookingToolContract(BookingApplicationService bookingService)
    {
        _bookingService = bookingService;
    }

    public BookAppointmentToolOutput BookAppointment(BookAppointmentToolInput input, DateTimeOffset nowUtc)
    {
        var command = new BookAppointmentCommand(
            RequestId: Guid.NewGuid(),
            DoctorId: input.DoctorId,
            PatientId: input.PatientId,
            ProcedureType: input.ProcedureType,
            RequestedStartUtc: input.RequestedStartUtc,
            Initiator: "assistant",
            CorrelationId: input.CorrelationId);

        var result = _bookingService.Book(command, nowUtc);
        return new BookAppointmentToolOutput(result.Success, result.Message, result.AppointmentId);
    }
}
