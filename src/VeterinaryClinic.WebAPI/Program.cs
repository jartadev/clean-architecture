using VeterinaryClinic.Infrastructure.Configuration;

var builder = WebApplication.CreateBuilder(args);

// ================================
// CONFIGURACIÓN DE CLEAN ARCHITECTURE
// ================================

// 1. Agregar servicios de las capas siguiendo Clean Architecture
//    Nota: Las dependencias van desde capas externas hacia internas
builder.Services.AddApplication();        // Casos de uso (Application layer)
builder.Services.AddInfrastructure();     // Repositorios y servicios externos

// 2. Para desarrollo, usar repositorios en memoria con datos de prueba
// En producción, esto sería AddSqlServerRepositories() o similar
if (builder.Environment.IsDevelopment())
{
    // Reemplazar con implementación en memoria que incluye datos de prueba
    builder.Services.AddInMemoryRepositoriesWithTestData(seedWithTestData: true);
}

// 3. Agregar servicios de ASP.NET Core
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddOpenApi();

// 4. Configurar CORS para desarrollo (opcional)
builder.Services.AddCors(options =>
{
    options.AddPolicy("DevelopmentCors", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

// ================================
// CONSTRUIR LA APLICACIÓN
// ================================

var app = builder.Build();

// ================================
// CONFIGURACIÓN DEL PIPELINE HTTP
// ================================

// 1. Configurar el pipeline para desarrollo
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseCors("DevelopmentCors");
    
    // Mostrar información de Clean Architecture en desarrollo
    app.MapGet("/", () => 
    {
        return Results.Ok(new
        {
            Application = "Veterinary Clinic - Clean Architecture Demo",
            Version = "1.0.0",
            Environment = app.Environment.EnvironmentName,
            Architecture = new
            {
                Pattern = "Clean Architecture",
                Layers = new[]
                {
                    "Domain (Entities, Value Objects, Business Rules)",
                    "Application (Use Cases, Interfaces)",
                    "Infrastructure (Repositories, External Services)",
                    "Presentation (Controllers, API)"
                },
                Benefits = new[]
                {
                    "Independence from frameworks",
                    "Testability without external dependencies",
                    "Independence from UI and database",
                    "Business rules are isolated and protected"
                }
            },
            AvailableEndpoints = new[]
            {
                "GET /api/pets - List all pets",
                "POST /api/pets - Register a new pet",
                "GET /api/owners - List all owners", 
                "POST /api/appointments - Schedule an appointment"
            }
        });
    }).WithName("GetApplicationInfo").WithOpenApi();
}

// 2. Configurar middleware
app.UseHttpsRedirection();
app.UseRouting();

// 3. Mapear controladores
app.MapControllers();

// ================================
// EJECUTAR LA APLICACIÓN
// ================================

Console.WriteLine("🐾 Veterinary Clinic API - Clean Architecture Demo");
Console.WriteLine("📚 Educational project demonstrating Clean Architecture principles");
Console.WriteLine("🌐 Navigate to /swagger for API documentation");
Console.WriteLine("ℹ️  Navigate to / for application information");

app.Run();