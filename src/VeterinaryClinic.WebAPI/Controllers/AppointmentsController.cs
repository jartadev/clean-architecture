using Microsoft.AspNetCore.Mvc;
using VeterinaryClinic.Application.DTOs;
using VeterinaryClinic.Application.UseCases;

namespace VeterinaryClinic.WebAPI.Controllers;

/// <summary>
/// Controlador para la gestión de citas veterinarias.
/// Demuestra los mismos principios que PetsController.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class AppointmentsController : ControllerBase
{
    private readonly ScheduleAppointmentUseCase _scheduleAppointmentUseCase;
    private readonly AdvancedScheduleAppointmentUseCase _advancedScheduleAppointmentUseCase;

    public AppointmentsController(
        ScheduleAppointmentUseCase scheduleAppointmentUseCase,
        AdvancedScheduleAppointmentUseCase advancedScheduleAppointmentUseCase)
    {
        _scheduleAppointmentUseCase = scheduleAppointmentUseCase;
        _advancedScheduleAppointmentUseCase = advancedScheduleAppointmentUseCase;
    }

    /// <summary>
    /// Agenda una nueva cita veterinaria.
    /// </summary>
    /// <param name="request">Datos de la cita a agendar</param>
    /// <param name="cancellationToken">Token de cancelación</param>
    /// <returns>Información de la cita agendada</returns>
    /// <response code="201">Cita agendada exitosamente</response>
    /// <response code="400">Datos de entrada inválidos</response>
    /// <response code="404">Mascota o veterinario no encontrado</response>
    /// <response code="409">Conflicto de horario o reglas de negocio</response>
    [HttpPost]
    [ProducesResponseType(typeof(ScheduleAppointmentResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ScheduleAppointmentResponse>> ScheduleAppointment(
        [FromBody] ScheduleAppointmentRequest request,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var response = await _scheduleAppointmentUseCase.ExecuteAsync(request, cancellationToken);
            
            return CreatedAtAction(
                nameof(GetAppointmentById), 
                new { id = response.AppointmentId }, 
                response);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new ProblemDetails
            {
                Title = "Validation Error",
                Detail = ex.Message,
                Status = StatusCodes.Status400BadRequest
            });
        }
        catch (InvalidOperationException ex) when (ex.Message.Contains("not found"))
        {
            return NotFound(new ProblemDetails
            {
                Title = "Resource Not Found",
                Detail = ex.Message,
                Status = StatusCodes.Status404NotFound
            });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new ProblemDetails
            {
                Title = "Scheduling Conflict or Business Rule Violation",
                Detail = ex.Message,
                Status = StatusCodes.Status409Conflict
            });
        }
    }

    /// <summary>
    /// Agenda una cita con notificación automática al dueño.
    /// Demuestra cómo diferentes casos de uso pueden tener diferentes comportamientos.
    /// </summary>
    /// <param name="request">Datos de la cita a agendar</param>
    /// <param name="cancellationToken">Token de cancelación</param>
    /// <returns>Información de la cita agendada</returns>
    [HttpPost("with-notification")]
    [ProducesResponseType(typeof(ScheduleAppointmentResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ScheduleAppointmentResponse>> ScheduleAppointmentWithNotification(
        [FromBody] ScheduleAppointmentRequest request,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var response = await _advancedScheduleAppointmentUseCase
                .ExecuteWithNotificationAsync(request, cancellationToken);
            
            return CreatedAtAction(
                nameof(GetAppointmentById), 
                new { id = response.AppointmentId }, 
                response);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new ProblemDetails
            {
                Title = "Validation Error",
                Detail = ex.Message,
                Status = StatusCodes.Status400BadRequest
            });
        }
        catch (InvalidOperationException ex) when (ex.Message.Contains("not found"))
        {
            return NotFound(new ProblemDetails
            {
                Title = "Resource Not Found",
                Detail = ex.Message,
                Status = StatusCodes.Status404NotFound
            });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new ProblemDetails
            {
                Title = "Scheduling Conflict or Business Rule Violation",
                Detail = ex.Message,
                Status = StatusCodes.Status409Conflict
            });
        }
    }

    /// <summary>
    /// Sugiere horarios alternativos cuando el horario solicitado no está disponible.
    /// Demuestra cómo los controladores pueden exponer funcionalidad auxiliar de casos de uso.
    /// </summary>
    /// <param name="veterinarianId">ID del veterinario</param>
    /// <param name="date">Fecha preferida</param>
    /// <param name="durationMinutes">Duración de la cita en minutos</param>
    /// <param name="maxSuggestions">Máximo número de sugerencias</param>
    /// <param name="cancellationToken">Token de cancelación</param>
    /// <returns>Lista de horarios disponibles</returns>
    [HttpGet("suggest-times")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult> SuggestAlternativeTimes(
        [FromQuery] Guid veterinarianId,
        [FromQuery] DateTime date,
        [FromQuery] int durationMinutes = 30,
        [FromQuery] int maxSuggestions = 5,
        CancellationToken cancellationToken = default)
    {
        try
        {
            if (durationMinutes < 15 || durationMinutes > 240)
            {
                return BadRequest(new ProblemDetails
                {
                    Title = "Invalid Duration",
                    Detail = "Duration must be between 15 and 240 minutes",
                    Status = StatusCodes.Status400BadRequest
                });
            }

            var duration = TimeSpan.FromMinutes(durationMinutes);
            var suggestions = await _advancedScheduleAppointmentUseCase
                .SuggestAlternativeTimesAsync(veterinarianId, date, duration, maxSuggestions, cancellationToken);

            return Ok(new
            {
                VeterinarianId = veterinarianId,
                Date = date.ToString("yyyy-MM-dd"),
                RequestedDuration = duration,
                AvailableSlots = suggestions.Select(slot => new
                {
                    StartTime = slot.StartTime.ToString("HH:mm"),
                    EndTime = slot.EndTime.ToString("HH:mm"),
                    Duration = slot.Duration.TotalMinutes
                })
            });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new ProblemDetails
            {
                Title = "Invalid Parameters",
                Detail = ex.Message,
                Status = StatusCodes.Status400BadRequest
            });
        }
    }

    /// <summary>
    /// Obtiene una cita por su ID (placeholder).
    /// </summary>
    /// <param name="id">ID de la cita</param>
    /// <param name="cancellationToken">Token de cancelación</param>
    /// <returns>Información de la cita</returns>
    [HttpGet("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult> GetAppointmentById(
        Guid id, 
        CancellationToken cancellationToken = default)
    {
        // TODO: Implementar GetAppointmentByIdUseCase
        return Ok(new { 
            Message = $"Get appointment with ID {id} - Not implemented yet",
            Note = "This would use a GetAppointmentByIdUseCase in a complete implementation"
        });
    }

    /// <summary>
    /// Obtiene todas las citas (endpoint de demostración).
    /// </summary>
    /// <returns>Lista de citas</returns>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public ActionResult GetAllAppointments()
    {
        return Ok(new { 
            Message = "Get all appointments - Not implemented yet",
            Suggestion = "In practice, this would be paginated and filtered",
            UseCaseExample = "GetAppointmentsByDateRangeUseCase, GetAppointmentsByStatusUseCase, etc."
        });
    }

    /// <summary>
    /// Endpoint educativo que explica las reglas de negocio de las citas.
    /// </summary>
    /// <returns>Información sobre reglas de negocio</returns>
    [HttpGet("business-rules")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public ActionResult GetBusinessRules()
    {
        return Ok(new
        {
            AppointmentBusinessRules = new
            {
                Scheduling = new[]
                {
                    "Appointments can only be scheduled during business hours (8 AM - 6 PM)",
                    "No appointments on Sundays",
                    "Cannot schedule appointments in the past",
                    "Cannot schedule more than a year in advance"
                },
                Duration = new[]
                {
                    "Minimum duration: 15 minutes",
                    "Maximum duration: 4 hours",
                    "Young pets require at least 45-minute appointments"
                },
                Veterinarian = new[]
                {
                    "Veterinarians cannot have overlapping appointments",
                    "Each veterinarian can only be in one place at a time"
                },
                Pet = new[]
                {
                    "No more than 2 appointments per pet per day",
                    "Emergency cases should be scheduled within 24 hours",
                    "Inactive pets cannot have appointments scheduled"
                }
            },
            WhereRulesAreImplemented = new
            {
                DomainLayer = "Basic validation rules (in Appointment entity)",
                ApplicationLayer = "Complex business rules (in Use Cases)",
                PresentationLayer = "Input format validation only"
            }
        });
    }
}