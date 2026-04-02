using Guevara_LopezC.Core.Enums;

namespace Guevara_LopezC.Core.Entities;

public class Appointment
{
    public Guid Id { get; private set; }
    public Guid PatientId { get; private set; }
    public Guid DentistId { get; private set; }
    public AppointmentStatus Status { get; private set; }

    public Appointment(Guid patientId, Guid dentistId)
    {
        if (patientId == Guid.Empty)
        {
            throw new BusinessRuleException($"El {nameof(patientId)} es requerido");
        }

        if (dentistId == Guid.Empty)
        {
            throw new BusinessRuleException($"El {nameof(dentistId)} es requerido");
        }

        Id = Guid.CreateVersion7();
        PatientId = patientId;
        DentistId = dentistId;
        Status = AppointmentStatus.Scheduled;
    }

    public void Cancel()
    {
        if (Status == AppointmentStatus.Completed)
        {
            throw new BusinessRuleException("No se puede cancelar una cita completada");
        }

        if (Status == AppointmentStatus.Cancelled)
        {
            throw new BusinessRuleException("La cita ya está cancelada");
        }

        Status = AppointmentStatus.Cancelled;
    }

    public void Complete()
    {
        if (Status == AppointmentStatus.Cancelled)
        {
            throw new BusinessRuleException("No se puede completar una cita cancelada");
        }

        if (Status == AppointmentStatus.Completed)
        {
            throw new BusinessRuleException("La cita ya está completada");
        }

        Status = AppointmentStatus.Completed;
    }
}

