using ConstruBudget.API.Mappings;
using ConstruBudget.API.Middleware;
using ConstruBudget.DataAccess.Context;
using ConstruBudget.DataAccess.Repositories;
using ConstruBudget.DataAccess.Seeders;
using ConstruBudget.Domain.Interfaces;
using ConstruBudget.Domain.Services;
using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

const string FrontendCorsPolicy = "frontend";

// ---------------------------------------------------------------- Controllers + JSON
builder.Services
    .AddControllers()
    .AddJsonOptions(options =>
    {
        // Serializa los enums como string (M2, Cemento, Active...) en vez de números.
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "ConstruBudget API", Version = "v1" });
});

// ---------------------------------------------------------------- Base de datos (EF Core)
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(connectionString));

// ---------------------------------------------------------------- Inyección de dependencias
// Repositorios
builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
builder.Services.AddScoped<IProjectRepository, ProjectRepository>();
builder.Services.AddScoped<IActivityRepository, ActivityRepository>();

// Servicios de dominio (implementados en la capa Domain)
builder.Services.AddScoped<IChapterService, ChapterService>();
builder.Services.AddScoped<IClientService, ClientService>();
builder.Services.AddScoped<IMaterialService, MaterialService>();
builder.Services.AddScoped<IActivityService, ActivityService>();
builder.Services.AddScoped<IProjectActivityService, ProjectActivityService>();
builder.Services.AddScoped<IProjectService, ProjectService>();
builder.Services.AddScoped<IBudgetService, BudgetService>();

// ---------------------------------------------------------------- AutoMapper
builder.Services.AddAutoMapper(cfg => cfg.AddProfile<MappingProfile>());

// ---------------------------------------------------------------- FluentValidation (validación de entrada)
builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddValidatorsFromAssemblyContaining<Program>();

// ---------------------------------------------------------------- CORS (frontend Vite)
builder.Services.AddCors(options =>
{
    options.AddPolicy(FrontendCorsPolicy, policy =>
        policy.WithOrigins("http://localhost:5173")
              .AllowAnyHeader()
              .AllowAnyMethod());
});

var app = builder.Build();

// ---------------------------------------------------------------- Auto-migración + seed
// "Clonar y ejecutar": crea la BD, aplica migraciones y puebla datos al arrancar.
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();
    DataSeeder.Seed(db);
}

// ---------------------------------------------------------------- Pipeline HTTP
// Middleware global de excepciones primero, para atrapar todo lo que siga.
app.UseMiddleware<ExceptionHandlingMiddleware>();

// Swagger habilitado siempre (también fuera de Development) para facilitar la revisión.
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "ConstruBudget API v1");
});

app.UseCors(FrontendCorsPolicy);

app.UseAuthorization();

app.MapControllers();

app.Run();
