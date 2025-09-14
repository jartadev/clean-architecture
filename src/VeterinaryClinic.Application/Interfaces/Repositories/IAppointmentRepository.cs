using VeterinaryClinic.Domain.Entities;
using VeterinaryClinic.Domain.Enums;
using VeterinaryClinic.Domain.ValueObjects;

namespace VeterinaryClinic.Application.Interfaces.Repositories;

/// <summary>
/// Interface del repositorio de citas.
/// Incluye métodos específicos para consultas temporales y de estado.
/// </summary>
public interface IAppointmentRepository
{
    /// <summary>
    /// Obtiene una cita por su ID.
    /// </summary>
    Task<Appointment?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Obtiene todas las citas de una mascota específica.
    /// </summary>
    Task<IEnumerable<Appointment>> GetByPetIdAsync(PetId petId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Obtiene todas las citas de un veterinario específico.
    /// </summary>
    Task<IEnumerable<Appointment>> GetByVeterinarianIdAsync(Guid veterinarianId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Obtiene citas por fecha específica.
    /// </summary>
    Task<IEnumerable<Appointment>> GetByDateAsync(DateTime date, CancellationToken cancellationToken = default);

    /// <summary>
    /// Obtiene citas en un rango de fechas.
    /// </summary>
    Task<IEnumerable<Appointment>> GetByDateRangeAsync(
        DateTime startDate, 
        DateTime endDate, 
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Obtiene citas por estado específico.
    /// </summary>
    Task<IEnumerable<Appointment>> GetByStatusAsync(AppointmentStatus status, CancellationToken cancellationToken = default);

    /// <summary>
    /// Obtiene citas que requieren recordatorio (regla de negocio).
    /// </summary>
    Task<IEnumerable<Appointment>> GetRequiringReminderAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Obtiene citas de hoy para un veterinario específico.
    /// </summary>
    Task<IEnumerable<Appointment>> GetTodaysAppointmentsAsync(
        Guid veterinarianId, 
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Verifica disponibilidad de un veterinario en una fecha/hora específica.
    /// Regla de negocio: no puede tener citas superpuestas.
    /// </summary>
    Task<bool> IsVeterinarianAvailableAsync(
        Guid veterinarianId, 
        DateTime startTime, 
        TimeSpan duration,
        Guid? excludeAppointmentId = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Obtiene horarios disponibles para un veterinario en una fecha.
    /// </summary>
    Task<IEnumerable<TimeSlot>> GetAvailableTimeSlotsAsync(
        Guid veterinarianId,
        DateTime date,
        TimeSpan appointmentDuration,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Guarda una cita (crear o actualizar).
    /// </summary>
    Task SaveAsync(Appointment appointment, CancellationToken cancellationToken = default);

    /// <summary>
    /// Verifica si existe una cita con el ID especificado.
    /// </summary>
    Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Obtiene estadísticas de citas por estado.
    /// </summary>
    Task<Dictionary<AppointmentStatus, int>> GetAppointmentStatisticsAsync(
        DateTime? startDate = null,
        DateTime? endDate = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Elimina una cita.
    /// </summary>
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}

/// <summary>
/// Value Object para representar un slot de tiempo disponible.
/// Se define aquí porque es específico de la aplicación, no del dominio puro.
/// </summary>
public record TimeSlot(DateTime StartTime, DateTime EndTime)
{
    public TimeSpan Duration => EndTime - StartTime;
    
    public bool OverlapsWith(TimeSlot other)
    {
        return StartTime < other.EndTime && EndTime > other.StartTime;
    }
}