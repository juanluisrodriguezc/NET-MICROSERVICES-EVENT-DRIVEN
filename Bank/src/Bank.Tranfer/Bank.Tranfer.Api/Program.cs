using Bank.Balance.Api.Application.Features.Process;
using Bank.Tranfer.Api.Application.Database;
using Bank.Tranfer.Api.Application.External.ServiceBusSender;
using Bank.Tranfer.Api.Application.Features.Process;
using Bank.Tranfer.Api.Application.Handlers;
using Bank.Tranfer.Api.External.ServiceBusReceive;
using Bank.Tranfer.Api.External.ServiceBusSender;
using Bank.Tranfer.Api.Persistance.Database;
//using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<DatabaseService>(options =>
    options.UseSqlServer(builder.Configuration["TRANFERSQLDBCONSTR"]));

builder.Services.AddScoped<IDatabaseService,DatabaseService>();
builder.Services.AddScoped<IProcessService, ProcessService>();
builder.Services.AddScoped<IServiceBusSenderService, ServiceBusSenderService>();

builder.Services.AddHostedService<ServiceBusReceiveService>();

builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssemblies(typeof(ProcessHandler).Assembly));
var app = builder.Build();


//app.MapGet("/tranfer",async ([FromServices] IDatabaseService _databaseService) =>
//{
//    try
//    {
//        var data = await _databaseService.Transfer.ToListAsync();
//        return Results.Ok(data);           // Mejor que retornar solo "data"
//    }
//    catch (Exception ex)
//    {
//        // Aquí puedes loguear el error si tienes ILogger
//        return Results.Problem(
//            detail: ex.Message,
//            statusCode: StatusCodes.Status500InternalServerError,
//            title: "Error al consultar las transacciones"
//        );
//    }
//});

app.Run();

