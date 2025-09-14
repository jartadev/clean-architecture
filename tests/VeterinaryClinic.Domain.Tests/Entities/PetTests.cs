using VeterinaryClinic.Domain.Entities;
using VeterinaryClinic.Domain.Enums;
using VeterinaryClinic.Domain.ValueObjects;

namespace VeterinaryClinic.Domain.Tests.Entities;

/// <summary>
/// Tests unitarios para la entidad Pet.
/// 
/// Demuestra las ventajas de Clean Architecture para testing:
/// 1. Tests rápidos - sin dependencias de base de datos o servicios externos
/// 2. Tests aislados - solo testan la lógica de dominio
/// 3. Tests claros - cada test verifica una regla de negocio específica
/// 4. Tests confiables - no fallan por problemas de infraestructura
/// </summary>
public class PetTests
{
    private readonly OwnerId _validOwnerId = OwnerId.Create();

    [Fact]
    public void Create_WithValidData_ShouldCreatePet()
    {
        // Arrange
        var name = "Buddy";
        var species = Species.Dog;
        var dateOfBirth = DateTime.UtcNow.AddYears(-2);
        var breed = "Golden Retriever";

        // Act
        var pet = Pet.Create(name, species, dateOfBirth, _validOwnerId, breed);

        // Assert
        Assert.NotNull(pet);
        Assert.Equal(name, pet.Name);
        Assert.Equal(species, pet.Species);
        Assert.Equal(dateOfBirth, pet.DateOfBirth);
        Assert.Equal(_validOwnerId, pet.OwnerId);
        Assert.Equal(breed, pet.Breed);
        Assert.True(pet.IsActive);
        Assert.True(pet.Id.Value != Guid.Empty);
        Assert.True(pet.RegistrationDate <= DateTime.UtcNow);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData(null)]
    public void Create_WithInvalidName_ShouldThrowArgumentException(string? invalidName)
    {
        // Arrange
        var species = Species.Dog;
        var dateOfBirth = DateTime.UtcNow.AddYears(-2);

        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(
            () => Pet.Create(invalidName, species, dateOfBirth, _validOwnerId));
        
        Assert.Contains("Pet name cannot be empty", exception.Message);
    }

    [Theory]
    [InlineData("A")] // Muy corto
    [InlineData("ThisNameIsWayTooLongForAPetAndExceedsFiftyCharactersLimit")] // Muy largo
    public void Create_WithInvalidNameLength_ShouldThrowArgumentException(string invalidName)
    {
        // Arrange
        var species = Species.Dog;
        var dateOfBirth = DateTime.UtcNow.AddYears(-2);

        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(
            () => Pet.Create(invalidName, species, dateOfBirth, _validOwnerId));
        
        Assert.Contains("Pet name must be between 2 and 50 characters", exception.Message);
    }

    [Fact]
    public void Create_WithFutureDateOfBirth_ShouldThrowArgumentException()
    {
        // Arrange
        var name = "Buddy";
        var species = Species.Dog;
        var futureDateOfBirth = DateTime.UtcNow.AddDays(1);

        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(
            () => Pet.Create(name, species, futureDateOfBirth, _validOwnerId));
        
        Assert.Contains("Date of birth cannot be in the future", exception.Message);
    }

    [Fact]
    public void Create_WithVeryOldDateOfBirth_ShouldThrowArgumentException()
    {
        // Arrange
        var name = "Ancient";
        var species = Species.Dog;
        var tooOldDateOfBirth = DateTime.UtcNow.AddYears(-31);

        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(
            () => Pet.Create(name, species, tooOldDateOfBirth, _validOwnerId));
        
        Assert.Contains("Pet cannot be older than 30 years", exception.Message);
    }

    [Theory]
    [InlineData(6, true)]   // 6 meses - joven
    [InlineData(11, true)]  // 11 meses - joven
    [InlineData(12, false)] // 12 meses - no joven
    [InlineData(24, false)] // 24 meses - no joven
    public void IsYoung_BasedOnAge_ShouldReturnCorrectValue(int ageInMonths, bool expectedIsYoung)
    {
        // Arrange
        var dateOfBirth = DateTime.UtcNow.AddDays(-ageInMonths * 30.44);
        var pet = Pet.Create("Test", Species.Dog, dateOfBirth, _validOwnerId);

        // Act & Assert
        Assert.Equal(expectedIsYoung, pet.IsYoung);
    }

    [Theory]
    [InlineData(Species.Dog, 85, true)]   // Perro de 85 meses - senior
    [InlineData(Species.Dog, 83, false)]  // Perro de 83 meses - no senior
    [InlineData(Species.Cat, 97, true)]   // Gato de 97 meses - senior
    [InlineData(Species.Cat, 95, false)]  // Gato de 95 meses - no senior
    public void IsSenior_BasedOnSpeciesAndAge_ShouldReturnCorrectValue(
        Species species, 
        int ageInMonths, 
        bool expectedIsSenior)
    {
        // Arrange
        var dateOfBirth = DateTime.UtcNow.AddDays(-ageInMonths * 30.44);
        var pet = Pet.Create("Test", species, dateOfBirth, _validOwnerId);

        // Act & Assert
        Assert.Equal(expectedIsSenior, pet.IsSenior);
    }

    [Theory]
    [InlineData(1, false)]  // 1 mes - muy joven para vacunar
    [InlineData(2, true)]   // 2 meses - puede ser vacunado
    [InlineData(12, true)]  // 12 meses - puede ser vacunado
    public void CanBeVaccinated_BasedOnAge_ShouldReturnCorrectValue(int ageInMonths, bool expectedCanBeVaccinated)
    {
        // Arrange
        var dateOfBirth = DateTime.UtcNow.AddDays(-ageInMonths * 30.44);
        var pet = Pet.Create("Test", Species.Dog, dateOfBirth, _validOwnerId);

        // Act & Assert
        Assert.Equal(expectedCanBeVaccinated, pet.CanBeVaccinated());
    }

    [Fact]
    public void CanBeVaccinated_WhenInactive_ShouldReturnFalse()
    {
        // Arrange
        var pet = Pet.Create("Test", Species.Dog, DateTime.UtcNow.AddYears(-1), _validOwnerId);
        pet.Deactivate();

        // Act & Assert
        Assert.False(pet.CanBeVaccinated());
    }

    [Fact]
    public void AddVaccination_WithValidData_ShouldAddVaccination()
    {
        // Arrange
        var pet = Pet.Create("Test", Species.Dog, DateTime.UtcNow.AddYears(-1), _validOwnerId);
        var vaccineName = "Rabies";
        var administrationDate = DateTime.UtcNow.AddDays(-1);

        // Act
        pet.AddVaccination(vaccineName, administrationDate);

        // Assert
        Assert.Single(pet.Vaccinations);
        Assert.Contains(vaccineName, pet.Vaccinations[0]);
        Assert.Contains(administrationDate.ToString("yyyy-MM-dd"), pet.Vaccinations[0]);
    }

    [Fact]
    public void AddVaccination_WhenCannotBeVaccinated_ShouldThrowInvalidOperationException()
    {
        // Arrange - mascota muy joven
        var pet = Pet.Create("Test", Species.Dog, DateTime.UtcNow.AddDays(-30), _validOwnerId);
        var vaccineName = "Rabies";
        var administrationDate = DateTime.UtcNow.AddDays(-1);

        // Act & Assert
        var exception = Assert.Throws<InvalidOperationException>(
            () => pet.AddVaccination(vaccineName, administrationDate));
        
        Assert.Contains("Pet cannot be vaccinated at this time", exception.Message);
    }

    [Fact]
    public void AddMedicalEntry_WithValidData_ShouldAddEntry()
    {
        // Arrange
        var pet = Pet.Create("Test", Species.Dog, DateTime.UtcNow.AddYears(-1), _validOwnerId);
        var entry = "Regular checkup - healthy";

        // Act
        pet.AddMedicalEntry(entry);

        // Assert
        Assert.Single(pet.MedicalHistory);
        Assert.Contains(entry, pet.MedicalHistory[0]);
        Assert.Contains(DateTime.UtcNow.ToString("yyyy-MM-dd"), pet.MedicalHistory[0]);
    }

    [Theory]
    [InlineData("sangre en la orina", true)]
    [InlineData("vómito excesivo", true)]
    [InlineData("diarrea severa", true)]
    [InlineData("convulsión esta mañana", true)]
    [InlineData("posible fractura en pata", true)]
    [InlineData("consulta de rutina", false)]
    [InlineData("vacunación programada", false)]
    public void RequiresEmergencyCare_WithDifferentSymptoms_ShouldReturnCorrectValue(
        string symptoms, 
        bool expectedRequiresEmergency)
    {
        // Arrange
        var pet = Pet.Create("Test", Species.Dog, DateTime.UtcNow.AddYears(-1), _validOwnerId);

        // Act
        var result = pet.RequiresEmergencyCare(symptoms);

        // Assert
        Assert.Equal(expectedRequiresEmergency, result);
    }

    [Fact]
    public void RequiresEmergencyCare_WhenInactive_ShouldReturnFalse()
    {
        // Arrange
        var pet = Pet.Create("Test", Species.Dog, DateTime.UtcNow.AddYears(-1), _validOwnerId);
        pet.Deactivate();

        // Act
        var result = pet.RequiresEmergencyCare("sangre");

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void UpdateInformation_WithValidData_ShouldUpdateInformation()
    {
        // Arrange
        var pet = Pet.Create("OldName", Species.Dog, DateTime.UtcNow.AddYears(-1), _validOwnerId, "OldBreed");
        var newName = "NewName";
        var newBreed = "NewBreed";

        // Act
        pet.UpdateInformation(newName, newBreed);

        // Assert
        Assert.Equal(newName, pet.Name);
        Assert.Equal(newBreed, pet.Breed);
    }

    [Fact]
    public void Deactivate_ShouldSetIsActiveToFalse()
    {
        // Arrange
        var pet = Pet.Create("Test", Species.Dog, DateTime.UtcNow.AddYears(-1), _validOwnerId);
        Assert.True(pet.IsActive);

        // Act
        pet.Deactivate();

        // Assert
        Assert.False(pet.IsActive);
    }

    [Fact]
    public void Reactivate_ShouldSetIsActiveToTrue()
    {
        // Arrange
        var pet = Pet.Create("Test", Species.Dog, DateTime.UtcNow.AddYears(-1), _validOwnerId);
        pet.Deactivate();
        Assert.False(pet.IsActive);

        // Act
        pet.Reactivate();

        // Assert
        Assert.True(pet.IsActive);
    }

    [Fact]
    public void ToString_ShouldReturnFormattedString()
    {
        // Arrange
        var pet = Pet.Create("Buddy", Species.Dog, DateTime.UtcNow.AddMonths(-24), _validOwnerId);

        // Act
        var result = pet.ToString();

        // Assert
        Assert.Contains("Buddy", result);
        Assert.Contains("Dog", result);
        Assert.Contains("months", result);
    }
}