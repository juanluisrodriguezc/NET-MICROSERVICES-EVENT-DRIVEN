using Bank.Balance.Api.Application.Database;
using Bank.Balance.Api.Application.External.ServiceBusSender;
using Bank.Balance.Api.Application.Features.Process;
using Bank.Balance.Api.Application.Handlers;
using Bank.Balance.Api.External.ServiceBusReceive;
using Bank.Balance.Api.External.ServiceBusSender;
using Bank.Balance.Api.Persistance.Database;
//using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<DatabaseService>(options =>
    options.UseSqlServer(builder.Configuration["BALANCESQLDBCONSTR"]));
builder.Services.AddScoped<IDatabaseService, DatabaseService>();

// Registra la interfaz con su implementación (patrón Repository)
builder.Services.AddScoped<IDatabaseService, DatabaseService>();
builder.Services.AddScoped<IProcessService, ProcessService>();
builder.Services.AddScoped<IServiceBusSenderService, ServiceBusSenderService>();

builder.Services.AddHostedService<ServiceBusReceiveService>();

builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssemblies(typeof(ProcessHandler).Assembly));

var app = builder.Build();


//app.MapGet("/balance",async ([FromServices] IDatabaseService _databaseService) =>
//{
//    var data = await _databaseService.Balance.ToListAsync();
//    return data;
//});

app.Run();
