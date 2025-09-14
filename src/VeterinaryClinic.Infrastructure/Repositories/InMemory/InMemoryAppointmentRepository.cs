using System.Collections.Concurrent;
using VeterinaryClinic.Application.Interfaces.Repositories;
using VeterinaryClinic.Domain.Entities;
using VeterinaryClinic.Domain.Enums;
using VeterinaryClinic.Domain.ValueObjects;

namespace VeterinaryClinic.Infrastructure.Repositories.InMemory;

/// <summary>
/// Implementación en memoria del repositorio de citas.
/// Esta implementación es más compleja porque incluye consultas temporales
/// y lógica de disponibilidad de veterinarios.
/// </summary>
public class InMemoryAppointmentRepository : IAppointmentRepository
{
    private readonly ConcurrentDictionary<Guid, Appointment> _appointments = new();

    public Task<Appointment?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        
        _appointments.TryGetValue(id, out var appointment);
        return Task.FromResult(appointment);
    }

    public Task<IEnumerable<Appointment>> GetByPetIdAsync(PetId petId, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        
        var appointments = _appointments.Values
            .Where(a => a.PetId == petId)
            .OrderByDescending(a => a.ScheduledDateTime)
            .ToList();
            
        return Task.FromResult<IEnumerable<Appointment>>(appointments);
    }

    public Task<IEnumerable<Appointment>> GetByVeterinarianIdAsync(Guid veterinarianId, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        
        var appointments = _appointments.Values
            .Where(a => a.VeterinarianId == veterinarianId)
            .OrderBy(a => a.ScheduledDateTime)
            .ToList();
            
        return Task.FromResult<IEnumerable<Appointment>>(appointments);
    }

    public Task<IEnumerable<Appointment>> GetByDateAsync(DateTime date, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        
        var appointments = _appointments.Values
            .Where(a => a.ScheduledDateTime.Date == date.Date)
            .OrderBy(a => a.ScheduledDateTime)
            .ToList();
            
        return Task.FromResult<IEnumerable<Appointment>>(appointments);
    }

    public Task<IEnumerable<Appointment>> GetByDateRangeAsync(DateTime startDate, DateTime endDate, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        
        var appointments = _appointments.Values
            .Where(a => a.ScheduledDateTime.Date >= startDate.Date && 
                       a.ScheduledDateTime.Date <= endDate.Date)
            .OrderBy(a => a.ScheduledDateTime)
            .ToList();
            
        return Task.FromResult<IEnumerable<Appointment>>(appointments);
    }

    public Task<IEnumerable<Appointment>> GetByStatusAsync(AppointmentStatus status, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        
        var appointments = _appointments.Values
            .Where(a => a.Status == status)
            .OrderBy(a => a.ScheduledDateTime)
            .ToList();
            
        return Task.FromResult<IEnumerable<Appointment>>(appointments);
    }

    public Task<IEnumerable<Appointment>> GetRequiringReminderAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        
        var appointments = _appointments.Values
            .Where(a => a.RequiresReminder())
            .OrderBy(a => a.ScheduledDateTime)
            .ToList();
            
        return Task.FromResult<IEnumerable<Appointment>>(appointments);
    }

    public Task<IEnumerable<Appointment>> GetTodaysAppointmentsAsync(Guid veterinarianId, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        
        var today = DateTime.Today;
        var appointments = _appointments.Values
            .Where(a => a.VeterinarianId == veterinarianId && a.ScheduledDateTime.Date == today)
            .OrderBy(a => a.ScheduledDateTime)
            .ToList();
            
        return Task.FromResult<IEnumerable<Appointment>>(appointments);
    }

    public Task<bool> IsVeterinarianAvailableAsync(
        Guid veterinarianId, 
        DateTime startTime, 
        TimeSpan duration,
        Guid? excludeAppointmentId = null,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        
        var endTime = startTime.Add(duration);
        
        // Obtener todas las citas del veterinario que no estén canceladas
        var conflicts = _appointments.Values
            .Where(a => a.VeterinarianId == veterinarianId)
            .Where(a => excludeAppointmentId == null || a.Id != excludeAppointmentId)
            .Where(a => a.Status != AppointmentStatus.Cancelled && a.Status != AppointmentStatus.NoShow)
            .Where(a => 
                // Verificar superposición de horarios
                (startTime < a.EndTime && endTime > a.ScheduledDateTime))
            .Any();
            
        return Task.FromResult(!conflicts);
    }

    public Task<IEnumerable<TimeSlot>> GetAvailableTimeSlotsAsync(
        Guid veterinarianId,
        DateTime date,
        TimeSpan appointmentDuration,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        
        var availableSlots = new List<TimeSlot>();
        
        // Horario de trabajo: 8:00 AM a 6:00 PM
        var workStart = date.Date.AddHours(8);
        var workEnd = date.Date.AddHours(18);
        
        // Obtener citas existentes del día
        var existingAppointments = _appointments.Values
            .Where(a => a.VeterinarianId == veterinarianId)
            .Where(a => a.ScheduledDateTime.Date == date.Date)
            .Where(a => a.Status != AppointmentStatus.Cancelled && a.Status != AppointmentStatus.NoShow)
            .OrderBy(a => a.ScheduledDateTime)
            .ToList();

        var currentTime = workStart;
        
        foreach (var appointment in existingAppointments)
        {
            // Si hay tiempo libre antes de la próxima cita
            if (currentTime.Add(appointmentDuration) <= appointment.ScheduledDateTime)
            {
                availableSlots.Add(new TimeSlot(currentTime, appointment.ScheduledDateTime));
            }
            
            currentTime = appointment.EndTime;
        }
        
        // Agregar tiempo libre después de la última cita del día
        if (currentTime.Add(appointmentDuration) <= workEnd)
        {
            availableSlots.Add(new TimeSlot(currentTime, workEnd));
        }
        
        // Dividir slots largos en intervalos de la duración de la cita
        var finalSlots = new List<TimeSlot>();
        foreach (var slot in availableSlots)
        {
            var slotStart = slot.StartTime;
            while (slotStart.Add(appointmentDuration) <= slot.EndTime)
            {
                finalSlots.Add(new TimeSlot(slotStart, slotStart.Add(appointmentDuration)));
                slotStart = slotStart.Add(appointmentDuration);
            }
        }
        
        return Task.FromResult<IEnumerable<TimeSlot>>(finalSlots);
    }

    public Task SaveAsync(Appointment appointment, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        
        if (appointment == null)
            throw new ArgumentNullException(nameof(appointment));

        _appointments.AddOrUpdate(appointment.Id, appointment, (key, oldValue) => appointment);
        
        return Task.CompletedTask;
    }

    public Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        
        var exists = _appointments.ContainsKey(id);
        return Task.FromResult(exists);
    }

    public Task<Dictionary<AppointmentStatus, int>> GetAppointmentStatisticsAsync(
        DateTime? startDate = null, 
        DateTime? endDate = null, 
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        
        var query = _appointments.Values.AsEnumerable();
        
        if (startDate.HasValue)
            query = query.Where(a => a.ScheduledDateTime.Date >= startDate.Value.Date);
            
        if (endDate.HasValue)
            query = query.Where(a => a.ScheduledDateTime.Date <= endDate.Value.Date);
            
        var statistics = query
            .GroupBy(a => a.Status)
            .ToDictionary(g => g.Key, g => g.Count());
            
        // Asegurar que todos los estados estén representados
        foreach (var status in Enum.GetValues<AppointmentStatus>())
        {
            if (!statistics.ContainsKey(status))
                statistics[status] = 0;
        }
        
        return Task.FromResult(statistics);
    }

    public Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        
        _appointments.TryRemove(id, out _);
        return Task.CompletedTask;
    }

    // Métodos auxiliares para testing y desarrollo

    public void Clear()
    {
        _appointments.Clear();
    }

    public int Count => _appointments.Count;

    public IEnumerable<Appointment> GetAll() => _appointments.Values.ToList();

    public void SeedWithTestData()
    {
        // En una implementación real, esto requeriría datos de mascotas y veterinarios
        // Por simplicidad, se omite en este ejemplo
    }
}