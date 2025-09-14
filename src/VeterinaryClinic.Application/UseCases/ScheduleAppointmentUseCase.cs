using VeterinaryClinic.Application.DTOs;
using VeterinaryClinic.Application.Interfaces.Repositories;
using VeterinaryClinic.Domain.Entities;
using VeterinaryClinic.Domain.ValueObjects;

namespace VeterinaryClinic.Application.UseCases;

/// <summary>
/// Caso de uso para agendar una cita veterinaria.
/// 
/// Este caso de uso demuestra:
/// 1. Orquestación de múltiples entidades y repositorios
/// 2. Aplicación de reglas de negocio complejas
/// 3. Validaciones que cruzan múltiples agregados
/// 4. Manejo de conflictos de concurrencia (disponibilidad)
/// </summary>
public class ScheduleAppointmentUseCase
{
    protected readonly IAppointmentRepository _appointmentRepository;
    protected readonly IPetRepository _petRepository;

    // Duración por defecto para citas
    private static readonly TimeSpan DefaultDuration = TimeSpan.FromMinutes(30);

    public ScheduleAppointmentUseCase(
        IAppointmentRepository appointmentRepository,
        IPetRepository petRepository)
    {
        _appointmentRepository = appointmentRepository;
        _petRepository = petRepository;
    }

    /// <summary>
    /// Ejecuta el agendamiento de una cita.
    /// </summary>
    /// <param name="request">Datos de la cita a agendar</param>
    /// <param name="cancellationToken">Token de cancelación</param>
    /// <returns>Información de la cita agendada</returns>
    /// <exception cref="ArgumentException">Cuando los datos son inválidos</exception>
    /// <exception cref="InvalidOperationException">Cuando no se puede agendar la cita</exception>
    public async Task<ScheduleAppointmentResponse> ExecuteAsync(
        ScheduleAppointmentRequest request,
        CancellationToken cancellationToken = default)
    {
        // 1. Validar entrada
        if (request == null)
            throw new ArgumentNullException(nameof(request));

        // 2. Obtener y validar la mascota
        var petId = PetId.Create(request.PetId);
        var pet = await _petRepository.GetByIdAsync(petId, cancellationToken);
        
        if (pet == null)
            throw new InvalidOperationException($"Pet with ID {request.PetId} not found");

        if (!pet.IsActive)
            throw new InvalidOperationException("Cannot schedule appointments for inactive pets");

        // 3. Validar disponibilidad del veterinario
        var duration = request.Duration ?? DefaultDuration;
        var isAvailable = await _appointmentRepository.IsVeterinarianAvailableAsync(
            request.VeterinarianId,
            request.ScheduledDateTime,
            duration,
            cancellationToken: cancellationToken);

        if (!isAvailable)
            throw new InvalidOperationException(
                $"Veterinarian is not available at {request.ScheduledDateTime:yyyy-MM-dd HH:mm}");

        // 4. Aplicar reglas de negocio específicas
        await ApplyBusinessRules(pet, request, cancellationToken);

        // 5. Crear la cita (las validaciones de dominio se ejecutan aquí)
        var appointment = Appointment.Create(
            petId,
            request.VeterinarianId,
            request.ScheduledDateTime,
            duration,
            request.Reason);

        // 6. Guardar la cita
        await _appointmentRepository.SaveAsync(appointment, cancellationToken);

        // 7. Construir respuesta
        return new ScheduleAppointmentResponse
        {
            AppointmentId = appointment.Id,
            PetId = appointment.PetId.Value,
            PetName = pet.Name,
            VeterinarianId = appointment.VeterinarianId,
            ScheduledDateTime = appointment.ScheduledDateTime,
            Duration = appointment.Duration,
            EndTime = appointment.EndTime,
            Reason = appointment.Reason,
            Status = appointment.Status.ToString(),
            CreatedAt = appointment.CreatedAt
        };
    }

    /// <summary>
    /// Aplica reglas de negocio específicas para el agendamiento.
    /// </summary>
    private async Task ApplyBusinessRules(
        Pet pet, 
        ScheduleAppointmentRequest request, 
        CancellationToken cancellationToken)
    {
        // Regla: mascotas muy jóvenes requieren citas más largas
        if (pet.IsYoung && request.Duration.HasValue && request.Duration.Value < TimeSpan.FromMinutes(45))
        {
            throw new InvalidOperationException(
                "Young pets require appointments of at least 45 minutes");
        }

        // Regla: mascotas senior requieren evaluaciones más frecuentes
        if (pet.IsSenior)
        {
            var recentAppointments = await _appointmentRepository.GetByPetIdAsync(pet.Id, cancellationToken);
            var lastAppointment = recentAppointments
                .Where(a => a.Status == Domain.Enums.AppointmentStatus.Completed)
                .OrderByDescending(a => a.ScheduledDateTime)
                .FirstOrDefault();

            if (lastAppointment != null)
            {
                var daysSinceLastVisit = (DateTime.UtcNow - lastAppointment.ScheduledDateTime).TotalDays;
                if (daysSinceLastVisit > 180) // 6 meses
                {
                    // En un sistema real, esto podría disparar una notificación
                    // o sugerir exámenes adicionales
                }
            }
        }

        // Regla: no más de 2 citas por mascota por día
        var appointmentsToday = await _appointmentRepository.GetByDateAsync(
            request.ScheduledDateTime.Date, cancellationToken);
        
        var petAppointmentsToday = appointmentsToday
            .Where(a => a.PetId == pet.Id)
            .Where(a => a.Status != Domain.Enums.AppointmentStatus.Cancelled)
            .Count();

        if (petAppointmentsToday >= 2)
            throw new InvalidOperationException(
                "Pet cannot have more than 2 appointments per day");

        // Regla: casos de emergencia tienen prioridad
        if (pet.RequiresEmergencyCare(request.Reason))
        {
            // En un sistema real, esto podría:
            // - Notificar al veterinario inmediatamente
            // - Ajustar automáticamente la prioridad
            // - Sugerir una cita más temprana si está disponible
            
            if (request.ScheduledDateTime > DateTime.UtcNow.AddHours(24))
                throw new InvalidOperationException(
                    "Emergency cases should be scheduled within 24 hours");
        }
    }
}

/// <summary>
/// Caso de uso extendido que incluye funcionalidades adicionales de agendamiento.
/// </summary>
public class AdvancedScheduleAppointmentUseCase : ScheduleAppointmentUseCase
{
    private readonly IOwnerRepository _ownerRepository;

    public AdvancedScheduleAppointmentUseCase(
        IAppointmentRepository appointmentRepository,
        IPetRepository petRepository,
        IOwnerRepository ownerRepository)
        : base(appointmentRepository, petRepository)
    {
        _ownerRepository = ownerRepository;
    }

    /// <summary>
    /// Sugiere horarios alternativos cuando el horario solicitado no está disponible.
    /// </summary>
    public async Task<IEnumerable<TimeSlot>> SuggestAlternativeTimesAsync(
        Guid veterinarianId,
        DateTime preferredDate,
        TimeSpan duration,
        int maxSuggestions = 5,
        CancellationToken cancellationToken = default)
    {
        var availableSlots = await _appointmentRepository.GetAvailableTimeSlotsAsync(
            veterinarianId, preferredDate, duration, cancellationToken);

        return availableSlots.Take(maxSuggestions);
    }

    /// <summary>
    /// Agenda con notificación automática al dueño.
    /// </summary>
    public async Task<ScheduleAppointmentResponse> ExecuteWithNotificationAsync(
        ScheduleAppointmentRequest request,
        CancellationToken cancellationToken = default)
    {
        var response = await ExecuteAsync(request, cancellationToken);

        // En un sistema real, aquí se enviaría una notificación
        // usando un servicio de notificaciones (email, SMS, push)
        await NotifyOwnerAsync(response.PetId, response, cancellationToken);

        return response;
    }

    private async Task NotifyOwnerAsync(
        Guid petId, 
        ScheduleAppointmentResponse appointment, 
        CancellationToken cancellationToken)
    {
        var pet = await _petRepository.GetByIdAsync(PetId.Create(petId), cancellationToken);
        if (pet != null)
        {
            var owner = await _ownerRepository.GetByIdAsync(pet.OwnerId, cancellationToken);
            if (owner != null)
            {
                // Aquí se implementaría la lógica de notificación real
                // Por ahora, solo un placeholder
                System.Diagnostics.Debug.WriteLine(
                    $"Notification sent to {owner.Email}: Appointment scheduled for {pet.Name} on {appointment.ScheduledDateTime}");
            }
        }
    }
}