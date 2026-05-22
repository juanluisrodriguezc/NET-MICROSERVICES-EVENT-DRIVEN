using Bank.Transaction.Api.Application.Features.Process;
using Bank.Transaction.Api.Domain.Events;
using MediatR;
using Microsoft.VisualBasic;

namespace Bank.Transaction.Api.Application.Handlers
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

            await processService.Execute(notification.Message, notification.Subscription);
        }
    }
}
