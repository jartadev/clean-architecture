namespace VeterinaryClinic.Application.DTOs;

/// <summary>
/// DTO para la solicitud de agendamiento de cita.
/// </summary>
public record ScheduleAppointmentRequest
{
    public required Guid PetId { get; init; }
    public required Guid VeterinarianId { get; init; }
    public required DateTime ScheduledDateTime { get; init; }
    public TimeSpan? Duration { get; init; } // Si no se especifica, usa valor por defecto
    public required string Reason { get; init; }
}

/// <summary>
/// DTO para la respuesta del agendamiento de cita.
/// </summary>
public record ScheduleAppointmentResponse
{
    public required Guid AppointmentId { get; init; }
    public required Guid PetId { get; init; }
    public required string PetName { get; init; }
    public required Guid VeterinarianId { get; init; }
    public required DateTime ScheduledDateTime { get; init; }
    public required TimeSpan Duration { get; init; }
    public required DateTime EndTime { get; init; }
    public required string Reason { get; init; }
    public required string Status { get; init; }
    public required DateTime CreatedAt { get; init; }
}