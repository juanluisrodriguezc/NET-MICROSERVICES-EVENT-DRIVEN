using Bank.Tranfer.Api.Application.Features.Process;
using Bank.Tranfer.Api.Domain.Events;
using MediatR;

namespace Bank.Tranfer.Api.Application.Handlers
{
    public class ProcessHandler : INotificationHandler<ProcessEvent>
    {
        private readonly IServiceProvider _serviceProvider;

        public ProcessHandler(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        public async Task Handle(ProcessEvent notification, CancellationToken cancellationToken)
        {
            using var scope = _serviceProvider.CreateScope();
            var processService = scope.ServiceProvider.GetRequiredService<IProcessService>();

            await processService.Execute(notification.Message);
        }
    }
}
