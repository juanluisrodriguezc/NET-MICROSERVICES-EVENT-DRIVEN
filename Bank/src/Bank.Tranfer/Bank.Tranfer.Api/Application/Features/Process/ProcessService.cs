using Bank.Tranfer.Api.Application.Database;
using Bank.Tranfer.Api.Application.External.ServiceBusSender;
using Bank.Tranfer.Api.Application.Features.Process;
using Bank.Tranfer.Api.Domain.Constants;
using Bank.Tranfer.Api.Domain.Entities.Tranfer;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;

namespace Bank.Balance.Api.Application.Features.Process
{
    public class ProcessService : IProcessService
    {
        private readonly IDatabaseService _databaseService;
        private readonly IServiceBusSenderService _serviceBusSenderService;
        public ProcessService(IDatabaseService databaseService, IServiceBusSenderService serviceBusSenderService)
        {
            _databaseService = databaseService;
            _serviceBusSenderService = serviceBusSenderService;
        }

        public async Task Execute(string message)
        {
            await TranferInitiated(message);
        }

        private async Task TranferInitiated(string message)
        {
            var entity = JsonConvert.DeserializeObject<TranferEntity>(message);
            await ProcessDatabase(entity);

            var eventModel = new { entity.CorrelationId, entity.CustomerId };

            if (entity.Id != 0)
            {
                //MS TRANSACTION
                await _serviceBusSenderService.Execute(eventModel, SendSubscriptionConstants.TRANSFER_CONFIRMED);
            }
            else
            {
                //MS TRANSACTION
                await _serviceBusSenderService.Execute(eventModel, SendSubscriptionConstants.TRANSFER_FAILED);
            }
        }

        public async Task<TranferEntity> ProcessDatabase(TranferEntity entity)
        {
            entity.TransferDate = DateTime.UtcNow;
            entity.CurrentState = CurrentStateConstants.COMPLETED;
            await _databaseService.Transfer.AddAsync(entity);
            await _databaseService.SaveAsync();
            return entity;
        }
    }
}