namespace VeterinaryClinic.Domain.Enums;

/// <summary>
/// Estados válidos para una cita en la clínica.
/// Representa las transiciones de estado válidas en el negocio.
/// </summary>
public enum AppointmentStatus
{
    Scheduled = 1,
    Confirmed = 2,
    InProgress = 3,
    Completed = 4,
    Cancelled = 5,
    NoShow = 6
}