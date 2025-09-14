using Microsoft.AspNetCore.Mvc;
using VeterinaryClinic.Application.DTOs;
using VeterinaryClinic.Application.UseCases;
using VeterinaryClinic.Domain.ValueObjects;

namespace VeterinaryClinic.WebAPI.Controllers;

/// <summary>
/// Controlador para la gestión de mascotas.
/// 
/// Demuestra los principios de Clean Architecture en la capa de presentación:
/// 1. El controlador es solo un adaptador (Interface Adapter)
/// 2. No contiene lógica de negocio, solo orquesta casos de uso
/// 3. Convierte entre formatos HTTP y DTOs de aplicación
/// 4. Maneja errores de manera consistente
/// 5. Es fácil de testear porque delega toda la lógica
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class PetsController : ControllerBase
{
    private readonly RegisterPetUseCase _registerPetUseCase;
    private readonly RegisterPetWithValidationsUseCase _registerPetWithValidationsUseCase;

    public PetsController(
        RegisterPetUseCase registerPetUseCase,
        RegisterPetWithValidationsUseCase registerPetWithValidationsUseCase)
    {
        _registerPetUseCase = registerPetUseCase;
        _registerPetWithValidationsUseCase = registerPetWithValidationsUseCase;
    }

    /// <summary>
    /// Registra una nueva mascota en el sistema.
    /// </summary>
    /// <param name="request">Datos de la mascota a registrar</param>
    /// <param name="cancellationToken">Token de cancelación</param>
    /// <returns>Información de la mascota registrada</returns>
    /// <response code="201">Mascota registrada exitosamente</response>
    /// <response code="400">Datos de entrada inválidos</response>
    /// <response code="404">Dueño no encontrado</response>
    /// <response code="409">Conflicto - reglas de negocio no cumplidas</response>
    [HttpPost]
    [ProducesResponseType(typeof(RegisterPetResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<RegisterPetResponse>> RegisterPet(
        [FromBody] RegisterPetRequest request,
        CancellationToken cancellationToken = default)
    {
        try
        {
            // El controlador simplemente delega al caso de uso
            // Toda la lógica de negocio está en la capa de Application
            var response = await _registerPetUseCase.ExecuteAsync(request, cancellationToken);
            
            // Retornar 201 Created con la ubicación del recurso creado
            return CreatedAtAction(
                nameof(GetPetById), 
                new { id = response.PetId }, 
                response);
        }
        catch (ArgumentException ex)
        {
            // Errores de validación de entrada
            return BadRequest(new ProblemDetails
            {
                Title = "Validation Error",
                Detail = ex.Message,
                Status = StatusCodes.Status400BadRequest
            });
        }
        catch (InvalidOperationException ex) when (ex.Message.Contains("not found"))
        {
            // Recurso no encontrado
            return NotFound(new ProblemDetails
            {
                Title = "Resource Not Found",
                Detail = ex.Message,
                Status = StatusCodes.Status404NotFound
            });
        }
        catch (InvalidOperationException ex)
        {
            // Conflictos de reglas de negocio
            return Conflict(new ProblemDetails
            {
                Title = "Business Rule Violation",
                Detail = ex.Message,
                Status = StatusCodes.Status409Conflict
            });
        }
    }

    /// <summary>
    /// Registra una nueva mascota con validaciones adicionales.
    /// Demuestra cómo se pueden tener diferentes endpoints para diferentes variaciones de casos de uso.
    /// </summary>
    /// <param name="request">Datos de la mascota a registrar</param>
    /// <param name="cancellationToken">Token de cancelación</param>
    /// <returns>Información de la mascota registrada</returns>
    [HttpPost("with-validations")]
    [ProducesResponseType(typeof(RegisterPetResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<RegisterPetResponse>> RegisterPetWithValidations(
        [FromBody] RegisterPetRequest request,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var response = await _registerPetWithValidationsUseCase
                .ExecuteWithValidationsAsync(request, cancellationToken);
            
            return CreatedAtAction(
                nameof(GetPetById), 
                new { id = response.PetId }, 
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
                Title = "Business Rule Violation",
                Detail = ex.Message,
                Status = StatusCodes.Status409Conflict
            });
        }
    }

    /// <summary>
    /// Obtiene una mascota por su ID.
    /// Placeholder para demostrar el endpoint referenciado en CreatedAtAction.
    /// </summary>
    /// <param name="id">ID de la mascota</param>
    /// <param name="cancellationToken">Token de cancelación</param>
    /// <returns>Información de la mascota</returns>
    [HttpGet("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult> GetPetById(
        Guid id, 
        CancellationToken cancellationToken = default)
    {
        // TODO: Implementar GetPetByIdUseCase
        // Por ahora, solo un placeholder
        return Ok(new { 
            Message = $"Get pet with ID {id} - Not implemented yet",
            Note = "This endpoint demonstrates Clean Architecture structure"
        });
    }

    /// <summary>
    /// Obtiene todas las mascotas (endpoint de demostración).
    /// </summary>
    /// <returns>Lista de mascotas</returns>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public ActionResult GetAllPets()
    {
        // TODO: Implementar GetAllPetsUseCase
        return Ok(new { 
            Message = "Get all pets - Not implemented yet",
            Note = "In a real application, this would use a GetAllPetsUseCase",
            CleanArchitectureNote = "Notice how controllers are thin and delegate to use cases"
        });
    }

    /// <summary>
    /// Endpoint de demostración que explica la arquitectura del controlador.
    /// </summary>
    /// <returns>Información sobre Clean Architecture en controladores</returns>
    [HttpGet("architecture-info")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public ActionResult GetArchitectureInfo()
    {
        return Ok(new
        {
            ControllerRole = "Interface Adapter - converts HTTP requests to Use Case calls",
            Responsibilities = new[]
            {
                "Receive HTTP requests",
                "Validate request format",
                "Call appropriate Use Cases",
                "Convert Use Case responses to HTTP responses",
                "Handle errors and return appropriate HTTP status codes"
            },
            WhatItDoesNOT = new[]
            {
                "Contain business logic",
                "Access database directly",
                "Validate business rules (that's in Use Cases and Entities)"
            },
            Benefits = new[]
            {
                "Easy to test (mock the Use Cases)",
                "Easy to change (new UI? Just new controllers)",
                "Clear separation of concerns"
            }
        });
    }
}