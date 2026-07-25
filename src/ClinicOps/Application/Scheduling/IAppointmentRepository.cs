using ClinicOps.Domain.Scheduling;

namespace ClinicOps.Application.Scheduling;

public interface IAppointmentRepository
{
    IReadOnlyCollection<Appointment> GetDoctorAppointments(Guid doctorId);

    void Add(Appointment appointment);
}
