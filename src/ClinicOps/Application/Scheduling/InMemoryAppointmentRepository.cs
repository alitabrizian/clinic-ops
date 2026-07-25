using ClinicOps.Domain.Scheduling;

namespace ClinicOps.Application.Scheduling;

public sealed class InMemoryAppointmentRepository : IAppointmentRepository
{
    private readonly List<Appointment> _appointments = new();

    public IReadOnlyCollection<Appointment> GetDoctorAppointments(Guid doctorId)
    {
        return _appointments.Where(a => a.DoctorId == doctorId).ToArray();
    }

    public void Add(Appointment appointment)
    {
        _appointments.Add(appointment);
    }
}
