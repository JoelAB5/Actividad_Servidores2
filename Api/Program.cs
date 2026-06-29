using Api.Application.Common.Behaviours;
using Api.Application.Common.Interfaces;
using Api.Infrastructure.Data;
using Api.Infrastructure.Exceptions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// 1. Configurar base de datos (SQLite)
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection") ?? "Data Source=app.db"));

builder.Services.AddScoped<IApplicationDbContext>(provider =>
    provider.GetRequiredService<ApplicationDbContext>());

// 2. Configurar MediatR y FluentValidation
builder.Services.AddValidatorsFromAssembly(typeof(Program).Assembly);

builder.Services.AddMediatR(cfg =>
{
    cfg.RegisterServicesFromAssembly(typeof(Program).Assembly);
    cfg.AddOpenBehavior(typeof(ValidationBehaviour<,>)); // Pipeline para validar automáticamente
});

// 3. Manejo de errores global
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<CustomExceptionHandler>();

// 4. Servicios básicos de API
builder.Services.AddControllers();
builder.Services.AddOpenApi();

var app = builder.Build();

// 5. Configurar base de datos automática al iniciar y generar semillas (SQLite)
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    await context.Database.EnsureCreatedAsync();
    await ApplicationDbContextSeed.SeedAsync(context);
}

// 6. Pipeline HTTP
app.UseExceptionHandler(); // Habilita el manejador global de excepciones

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();

