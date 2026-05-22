using Bank.Balance.Api.External.ServiceBusSender;
using Bank.Transaction.Api.Application.Database;
using Bank.Transaction.Api.Application.External.ServiceBusSender;
using Bank.Transaction.Api.Application.Features.Process;
using Bank.Transaction.Api.Application.Handlers;
using Bank.Transaction.Api.External.ServiceBusReceive;
using Bank.Transaction.Api.Persistance.Database;
//using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// ====================== CONFIGURACIÓN DE SERVICIOS ======================

// Registra el DbContext con SQL Server
// Lee la cadena de conexión desde appsettings.json (o variables de entorno)
builder.Services.AddDbContext<DatabaseService>(options =>
    options.UseSqlServer(builder.Configuration["TRANSACTIONSQLDBCONSTR"]));

// Registra la interfaz con su implementación (patrón Repository)
builder.Services.AddScoped<IDatabaseService, DatabaseService>();
builder.Services.AddScoped<IProcessService, ProcessService>();
builder.Services.AddScoped<IServiceBusSenderService, ServiceBusSenderService>();

builder.Services.AddHostedService<ServiceBusReceiveService>();

builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssemblies(typeof(ProcessHandler).Assembly));

var app = builder.Build();

//// ====================== ENDPOINTS ======================

//// Endpoint GET para obtener todas las transacciones
//app.MapGet("/transaction", async ([FromServices] IDatabaseService _databaseService) =>
//{
//    // Obtiene todas las transacciones de la base de datos
//    var data = await _databaseService.Transaction.ToListAsync();
//    return data;
//});

app.Run();