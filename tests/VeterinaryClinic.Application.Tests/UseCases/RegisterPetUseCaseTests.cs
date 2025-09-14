using Moq;
using VeterinaryClinic.Application.DTOs;
using VeterinaryClinic.Application.Interfaces.Repositories;
using VeterinaryClinic.Application.UseCases;
using VeterinaryClinic.Domain.Entities;
using VeterinaryClinic.Domain.Enums;
using VeterinaryClinic.Domain.ValueObjects;

namespace VeterinaryClinic.Application.Tests.UseCases;

/// <summary>
/// Tests unitarios para RegisterPetUseCase.
/// 
/// Demuestra las ventajas clave de Clean Architecture para testing:
/// 1. Tests aislados - usando mocks para las dependencias
/// 2. Tests rápidos - sin base de datos ni servicios externos
/// 3. Tests enfocados - solo testan la lógica del caso de uso
/// 4. Tests que documentan el comportamiento esperado
/// 5. Easy to maintain - cambios en infraestructura no rompen estos tests
/// </summary>
public class RegisterPetUseCaseTests
{
    private readonly Mock<IPetRepository> _petRepositoryMock;
    private readonly Mock<IOwnerRepository> _ownerRepositoryMock;
    private readonly RegisterPetUseCase _useCase;

    public RegisterPetUseCaseTests()
    {
        _petRepositoryMock = new Mock<IPetRepository>();
        _ownerRepositoryMock = new Mock<IOwnerRepository>();
        _useCase = new RegisterPetUseCase(_petRepositoryMock.Object, _ownerRepositoryMock.Object);
    }

    [Fact]
    public async Task ExecuteAsync_WithValidData_ShouldRegisterPet()
    {
        // Arrange
        var owner = Owner.Create(
            "Juan", 
            "Pérez", 
            "juan.perez@email.com", 
            "1234567890", 
            "Calle Principal 123");

        var request = new RegisterPetRequest
        {
            Name = "Buddy",
            Species = Species.Dog,
            DateOfBirth = DateTime.UtcNow.AddYears(-2),
            Breed = "Golden Retriever",
            OwnerEmail = "juan.perez@email.com"
        };

        // Setup mocks
        _ownerRepositoryMock
            .Setup(x => x.GetByEmailAsync(It.IsAny<Email>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(owner);

        _petRepositoryMock
            .Setup(x => x.SaveAsync(It.IsAny<Pet>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        _ownerRepositoryMock
            .Setup(x => x.SaveAsync(It.IsAny<Owner>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        // Act
        var response = await _useCase.ExecuteAsync(request);

        // Assert
        Assert.NotNull(response);
        Assert.Equal(request.Name, response.Name);
        Assert.Equal(request.Species, response.Species);
        Assert.Equal(request.Breed, response.Breed);
        Assert.Equal(request.DateOfBirth, response.DateOfBirth);
        Assert.Equal(owner.Id.Value, response.OwnerId);
        Assert.Equal(owner.FullName, response.OwnerName);
        Assert.NotEqual(Guid.Empty, response.PetId);

        // Verificar que se llamaron los métodos correctos
        _ownerRepositoryMock.Verify(
            x => x.GetByEmailAsync(It.IsAny<Email>(), It.IsAny<CancellationToken>()), 
            Times.Once);
        
        _petRepositoryMock.Verify(
            x => x.SaveAsync(It.IsAny<Pet>(), It.IsAny<CancellationToken>()), 
            Times.Once);
        
        _ownerRepositoryMock.Verify(
            x => x.SaveAsync(It.IsAny<Owner>(), It.IsAny<CancellationToken>()), 
            Times.Once);
    }

    [Fact]
    public async Task ExecuteAsync_WithNullRequest_ShouldThrowArgumentNullException()
    {
        // Arrange
        RegisterPetRequest? nullRequest = null;

        // Act & Assert
        var exception = await Assert.ThrowsAsync<ArgumentNullException>(
            () => _useCase.ExecuteAsync(nullRequest!));
        
        Assert.Equal("request", exception.ParamName);
    }

    [Fact]
    public async Task ExecuteAsync_WithNonExistentOwner_ShouldThrowInvalidOperationException()
    {
        // Arrange
        var request = new RegisterPetRequest
        {
            Name = "Buddy",
            Species = Species.Dog,
            DateOfBirth = DateTime.UtcNow.AddYears(-2),
            Breed = "Golden Retriever",
            OwnerEmail = "nonexistent@email.com"
        };

        // Setup mock to return null (owner not found)
        _ownerRepositoryMock
            .Setup(x => x.GetByEmailAsync(It.IsAny<Email>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Owner?)null);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => _useCase.ExecuteAsync(request));
        
        Assert.Contains("Owner with email nonexistent@email.com not found", exception.Message);
    }

    [Fact]
    public async Task ExecuteAsync_WithInactiveOwner_ShouldThrowInvalidOperationException()
    {
        // Arrange
        var owner = Owner.Create(
            "Juan", 
            "Pérez", 
            "juan.perez@email.com", 
            "1234567890", 
            "Calle Principal 123");
        
        owner.Deactivate(); // Desactivar el dueño

        var request = new RegisterPetRequest
        {
            Name = "Buddy",
            Species = Species.Dog,
            DateOfBirth = DateTime.UtcNow.AddYears(-2),
            Breed = "Golden Retriever",
            OwnerEmail = "juan.perez@email.com"
        };

        _ownerRepositoryMock
            .Setup(x => x.GetByEmailAsync(It.IsAny<Email>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(owner);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => _useCase.ExecuteAsync(request));
        
        Assert.Contains("Cannot register pets for inactive owners", exception.Message);
    }

    [Fact]
    public async Task ExecuteAsync_WithOwnerAtMaxPets_ShouldThrowInvalidOperationException()
    {
        // Arrange
        var owner = Owner.Create(
            "Juan", 
            "Pérez", 
            "juan.perez@email.com", 
            "1234567890", 
            "Calle Principal 123");

        // Agregar 10 mascotas (máximo permitido)
        for (int i = 0; i < 10; i++)
        {
            owner.AddPet(PetId.Create());
        }

        var request = new RegisterPetRequest
        {
            Name = "Buddy",
            Species = Species.Dog,
            DateOfBirth = DateTime.UtcNow.AddYears(-2),
            Breed = "Golden Retriever",
            OwnerEmail = "juan.perez@email.com"
        };

        _ownerRepositoryMock
            .Setup(x => x.GetByEmailAsync(It.IsAny<Email>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(owner);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => _useCase.ExecuteAsync(request));
        
        Assert.Contains("Owner has reached the maximum number of pets", exception.Message);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("A")]
    [InlineData("ThisNameIsWayTooLongForAPetAndExceedsFiftyCharactersLimit")]
    public async Task ExecuteAsync_WithInvalidPetData_ShouldThrowArgumentException(string invalidName)
    {
        // Arrange
        var owner = Owner.Create(
            "Juan", 
            "Pérez", 
            "juan.perez@email.com", 
            "1234567890", 
            "Calle Principal 123");

        var request = new RegisterPetRequest
        {
            Name = invalidName,
            Species = Species.Dog,
            DateOfBirth = DateTime.UtcNow.AddYears(-2),
            Breed = "Golden Retriever",
            OwnerEmail = "juan.perez@email.com"
        };

        _ownerRepositoryMock
            .Setup(x => x.GetByEmailAsync(It.IsAny<Email>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(owner);

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(
            () => _useCase.ExecuteAsync(request));
    }

    [Fact]
    public async Task ExecuteAsync_ShouldUpdateOwnerWithNewPet()
    {
        // Arrange
        var owner = Owner.Create(
            "Juan", 
            "Pérez", 
            "juan.perez@email.com", 
            "1234567890", 
            "Calle Principal 123");

        var initialPetCount = owner.PetIds.Count;

        var request = new RegisterPetRequest
        {
            Name = "Buddy",
            Species = Species.Dog,
            DateOfBirth = DateTime.UtcNow.AddYears(-2),
            Breed = "Golden Retriever",
            OwnerEmail = "juan.perez@email.com"
        };

        _ownerRepositoryMock
            .Setup(x => x.GetByEmailAsync(It.IsAny<Email>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(owner);

        _petRepositoryMock
            .Setup(x => x.SaveAsync(It.IsAny<Pet>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        _ownerRepositoryMock
            .Setup(x => x.SaveAsync(It.IsAny<Owner>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        // Act
        await _useCase.ExecuteAsync(request);

        // Assert
        Assert.Equal(initialPetCount + 1, owner.PetIds.Count);
        
        _ownerRepositoryMock.Verify(
            x => x.SaveAsync(It.Is<Owner>(o => o.PetIds.Count == initialPetCount + 1), 
                It.IsAny<CancellationToken>()), 
            Times.Once);
    }

    [Fact]
    public async Task ExecuteAsync_WithRepositoryFailure_ShouldPropagateException()
    {
        // Arrange
        var owner = Owner.Create(
            "Juan", 
            "Pérez", 
            "juan.perez@email.com", 
            "1234567890", 
            "Calle Principal 123");

        var request = new RegisterPetRequest
        {
            Name = "Buddy",
            Species = Species.Dog,
            DateOfBirth = DateTime.UtcNow.AddYears(-2),
            Breed = "Golden Retriever",
            OwnerEmail = "juan.perez@email.com"
        };

        _ownerRepositoryMock
            .Setup(x => x.GetByEmailAsync(It.IsAny<Email>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(owner);

        // Simular falla en el repositorio
        _petRepositoryMock
            .Setup(x => x.SaveAsync(It.IsAny<Pet>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new Exception("Database connection failed"));

        // Act & Assert
        var exception = await Assert.ThrowsAsync<Exception>(
            () => _useCase.ExecuteAsync(request));
        
        Assert.Contains("Database connection failed", exception.Message);
    }

    [Fact]
    public async Task ExecuteAsync_ShouldCalculateCorrectAgeInResponse()
    {
        // Arrange
        var owner = Owner.Create(
            "Juan", 
            "Pérez", 
            "juan.perez@email.com", 
            "1234567890", 
            "Calle Principal 123");

        var twoYearsAgo = DateTime.UtcNow.AddYears(-2);
        var request = new RegisterPetRequest
        {
            Name = "Buddy",
            Species = Species.Dog,
            DateOfBirth = twoYearsAgo,
            Breed = "Golden Retriever",
            OwnerEmail = "juan.perez@email.com"
        };

        _ownerRepositoryMock
            .Setup(x => x.GetByEmailAsync(It.IsAny<Email>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(owner);

        _petRepositoryMock
            .Setup(x => x.SaveAsync(It.IsAny<Pet>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        _ownerRepositoryMock
            .Setup(x => x.SaveAsync(It.IsAny<Owner>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        // Act
        var response = await _useCase.ExecuteAsync(request);

        // Assert
        Assert.True(response.AgeInMonths >= 23); // Aproximadamente 24 meses
        Assert.True(response.AgeInMonths <= 25); // Con algo de tolerancia
    }
}