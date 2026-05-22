using Bank.Balance.Api.Application.Features.Process;
using Bank.Notification.Api.Application.Database;
using Bank.Notification.Api.Application.External.SendGridEmail;
using Bank.Notification.Api.Application.Features.Process;
using Bank.Notification.Api.Application.Handlers;
using Bank.Notification.Api.External.SendGridEmail;
using Bank.Notification.Api.Persistance.Database;
using Bank.Tranfer.Api.External.ServiceBusReceive;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddScoped<IDatabaseService, DatabaseService>();
builder.Services.AddScoped<IProcessService, ProcessService>();

builder.Services.AddSingleton<ISendGridEmailService, SendGridEmailService>();

builder.Services.AddHostedService<ServiceBusReceiveService>();

builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssemblies(typeof(ProcessHandler).Assembly));

var app = builder.Build();


//app.MapGet("/notification", async ([FromServices] IDatabaseService _databaseService) =>
//{
//    var entity = new NotificationEntity
//    {
//        CorrelationId = Guid.NewGuid().ToString(),
//        Content = "Mensaje de prueba",
//        TransactionState = true,
//        Type = "email",
//        CustomerId = 1,
//    };

//    await _databaseService.AddAsync(entity);

//    var data = await _databaseService.GetAllAsync();

//    return Results.Ok(data);
//});

app.Run();
