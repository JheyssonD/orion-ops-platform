using Microsoft.EntityFrameworkCore;
using Orion.Api.Shared.Persistence;
using Serilog;
using MediatR;

var builder = WebApplication.CreateBuilder(args);

// ----------------------
// Logging
// ----------------------
builder.Host.UseSerilog((ctx, lc) =>
    lc.WriteTo.Console());

// ----------------------
// Services
// ----------------------
builder.Services.AddControllers();

// OpenAPI nativo
builder.Services.AddOpenApi();

// MediatR
builder.Services.AddMediatR(cfg =>
    cfg.RegisterServicesFromAssembly(typeof(Program).Assembly));

// DbContext
builder.Services.AddDbContext<OrionDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")
    ));

var app = builder.Build();

// ----------------------
// OpenAPI + Scalar UI
// ----------------------
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();     // JSON
    app.MapScalarApiReference(); // UI moderna
}

app.UseHttpsRedirection();

app.MapControllers();

app.Run();