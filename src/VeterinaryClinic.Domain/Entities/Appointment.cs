using VeterinaryClinic.Domain.Enums;
using VeterinaryClinic.Domain.ValueObjects;

namespace VeterinaryClinic.Domain.Entities;

/// <summary>
/// Entidad Appointment que representa una cita en la clínica.
/// Demuestra:
/// - Máquina de estados (AppointmentStatus)
/// - Reglas complejas de negocio
/// - Validaciones temporales
/// - Transiciones válidas de estado
/// </summary>
public class Appointment
{
    public Guid Id { get; private set; }
    public PetId PetId { get; private set; }
    public Guid VeterinarianId { get; private set; }
    public DateTime ScheduledDateTime { get; private set; }
    public TimeSpan Duration { get; private set; }
    public string Reason { get; private set; }
    public AppointmentStatus Status { get; private set; }
    public string? Notes { get; private set; }
    public Money? Cost { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? CompletedAt { get; private set; }

    // Propiedades calculadas
    public DateTime EndTime => ScheduledDateTime.Add(Duration);
    public bool IsToday => ScheduledDateTime.Date == DateTime.Today;
    public bool IsPast => DateTime.UtcNow > EndTime;
    public bool IsUpcoming => DateTime.UtcNow < ScheduledDateTime && Status == AppointmentStatus.Scheduled;

    private Appointment(
        Guid id,
        PetId petId,
        Guid veterinarianId,
        DateTime scheduledDateTime,
        TimeSpan duration,
        string reason)
    {
        Id = id;
        PetId = petId;
        VeterinarianId = veterinarianId;
        ScheduledDateTime = scheduledDateTime;
        Duration = duration;
        Reason = reason;
        Status = AppointmentStatus.Scheduled;
        CreatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Factory method para crear una nueva cita.
    /// </summary>
    public static Appointment Create(
        PetId petId,
        Guid veterinarianId,
        DateTime scheduledDateTime,
        TimeSpan duration,
        string reason)
    {
        // Validaciones de negocio
        ValidateScheduledDateTime(scheduledDateTime);
        ValidateDuration(duration);
        ValidateReason(reason);

        return new Appointment(
            Guid.NewGuid(),
            petId,
            veterinarianId,
            scheduledDateTime,
            duration,
            reason.Trim());
    }

    /// <summary>
    /// Factory method para restaurar desde persistencia.
    /// </summary>
    public static Appointment Restore(
        Guid id,
        PetId petId,
        Guid veterinarianId,
        DateTime scheduledDateTime,
        TimeSpan duration,
        string reason,
        AppointmentStatus status,
        DateTime createdAt,
        string? notes = null,
        Money? cost = null,
        DateTime? completedAt = null)
    {
        var appointment = new Appointment(id, petId, veterinarianId, scheduledDateTime, duration, reason)
        {
            Status = status,
            CreatedAt = createdAt,
            Notes = notes,
            Cost = cost,
            CompletedAt = completedAt
        };

        return appointment;
    }

    /// <summary>
    /// Regla de negocio: confirmar cita.
    /// </summary>
    public void Confirm()
    {
        if (Status != AppointmentStatus.Scheduled)
            throw new InvalidOperationException($"Cannot confirm appointment in {Status} status");

        if (IsPast)
            throw new InvalidOperationException("Cannot confirm past appointments");

        Status = AppointmentStatus.Confirmed;
    }

    /// <summary>
    /// Regla de negocio: iniciar cita (cuando llega el paciente).
    /// </summary>
    public void Start()
    {
        var validStatuses = new[] { AppointmentStatus.Scheduled, AppointmentStatus.Confirmed };
        if (!validStatuses.Contains(Status))
            throw new InvalidOperationException($"Cannot start appointment in {Status} status");

        Status = AppointmentStatus.InProgress;
    }

    /// <summary>
    /// Regla de negocio: completar cita con costo y notas.
    /// </summary>
    public void Complete(Money cost, string? notes = null)
    {
        if (Status != AppointmentStatus.InProgress)
            throw new InvalidOperationException($"Cannot complete appointment in {Status} status");

        Status = AppointmentStatus.Completed;
        Cost = cost;
        Notes = notes?.Trim();
        CompletedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Regla de negocio: cancelar cita.
    /// </summary>
    public void Cancel(string? reason = null)
    {
        var validStatuses = new[] { 
            AppointmentStatus.Scheduled, 
            AppointmentStatus.Confirmed 
        };
        
        if (!validStatuses.Contains(Status))
            throw new InvalidOperationException($"Cannot cancel appointment in {Status} status");

        Status = AppointmentStatus.Cancelled;
        Notes = reason?.Trim();
    }

    /// <summary>
    /// Regla de negocio: marcar como no show (no se presentó).
    /// </summary>
    public void MarkAsNoShow()
    {
        var validStatuses = new[] { 
            AppointmentStatus.Scheduled, 
            AppointmentStatus.Confirmed 
        };
        
        if (!validStatuses.Contains(Status))
            throw new InvalidOperationException($"Cannot mark as no-show appointment in {Status} status");

        if (!IsPast)
            throw new InvalidOperationException("Cannot mark as no-show before appointment time has passed");

        Status = AppointmentStatus.NoShow;
    }

    /// <summary>
    /// Regla de negocio: reprogramar cita.
    /// </summary>
    public void Reschedule(DateTime newDateTime, TimeSpan? newDuration = null)
    {
        var validStatuses = new[] { 
            AppointmentStatus.Scheduled, 
            AppointmentStatus.Confirmed 
        };
        
        if (!validStatuses.Contains(Status))
            throw new InvalidOperationException($"Cannot reschedule appointment in {Status} status");

        ValidateScheduledDateTime(newDateTime);
        
        if (newDuration.HasValue)
            ValidateDuration(newDuration.Value);

        ScheduledDateTime = newDateTime;
        if (newDuration.HasValue)
            Duration = newDuration.Value;

        // Volver a estado inicial después de reprogramar
        Status = AppointmentStatus.Scheduled;
    }

    /// <summary>
    /// Regla de negocio: puede ser modificada.
    /// </summary>
    public bool CanBeModified()
    {
        return Status is AppointmentStatus.Scheduled or AppointmentStatus.Confirmed && !IsPast;
    }

    /// <summary>
    /// Regla de negocio: requiere recordatorio.
    /// </summary>
    public bool RequiresReminder()
    {
        if (Status != AppointmentStatus.Scheduled && Status != AppointmentStatus.Confirmed)
            return false;

        var hoursUntilAppointment = (ScheduledDateTime - DateTime.UtcNow).TotalHours;
        return hoursUntilAppointment <= 24 && hoursUntilAppointment > 0;
    }

    /// <summary>
    /// Agregar o actualizar notas.
    /// </summary>
    public void AddNotes(string notes)
    {
        if (string.IsNullOrWhiteSpace(notes))
            return;

        Notes = string.IsNullOrEmpty(Notes) 
            ? notes.Trim() 
            : $"{Notes}\n{notes.Trim()}";
    }

    // Métodos de validación privados
    private static void ValidateScheduledDateTime(DateTime scheduledDateTime)
    {
        if (scheduledDateTime <= DateTime.UtcNow)
            throw new ArgumentException("Appointment cannot be scheduled in the past");

        var daysDifference = (scheduledDateTime - DateTime.UtcNow).TotalDays;
        if (daysDifference > 365)
            throw new ArgumentException("Appointment cannot be scheduled more than a year in advance");

        // Regla de negocio: solo horario laboral (8:00 - 18:00)
        if (scheduledDateTime.Hour < 8 || scheduledDateTime.Hour >= 18)
            throw new ArgumentException("Appointments can only be scheduled between 8:00 AM and 6:00 PM");

        // Regla de negocio: no domingos
        if (scheduledDateTime.DayOfWeek == DayOfWeek.Sunday)
            throw new ArgumentException("Appointments cannot be scheduled on Sundays");
    }

    private static void ValidateDuration(TimeSpan duration)
    {
        if (duration <= TimeSpan.Zero)
            throw new ArgumentException("Duration must be positive");

        if (duration > TimeSpan.FromHours(4))
            throw new ArgumentException("Appointment duration cannot exceed 4 hours");

        if (duration < TimeSpan.FromMinutes(15))
            throw new ArgumentException("Appointment duration must be at least 15 minutes");
    }

    private static void ValidateReason(string reason)
    {
        if (string.IsNullOrWhiteSpace(reason))
            throw new ArgumentException("Appointment reason cannot be empty");

        if (reason.Length > 500)
            throw new ArgumentException("Appointment reason cannot exceed 500 characters");
    }

    public override string ToString() => 
        $"Appointment {Id:N} - {ScheduledDateTime:yyyy-MM-dd HH:mm} ({Status})";
}