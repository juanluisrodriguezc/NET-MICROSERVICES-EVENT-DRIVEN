using Bank.Balance.Api.Domain.Constants;
using Bank.Balance.Api.Application.Database;
using Newtonsoft.Json;
using Bank.Balance.Api.Domain.Entities.Balance;
using Microsoft.EntityFrameworkCore;
using Bank.Balance.Api.Application.External.ServiceBusSender;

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

        public async Task Execute(string message, string subscription)
        {
            switch (subscription)
            {
                case ReceivedSubscriptionsConstants.BALANCE_INITIATED:
                    // Lógica para manejar el evento de balance iniciado
                    await BalancedInitiated(message);
                    break;  

                case ReceivedSubscriptionsConstants.TRANSFER_CONFIRMED_BALANCE:
                    // Lógica para manejar el evento de balance confirmado
                    await TranferConfirmedBalance(message);
                    break;

                case ReceivedSubscriptionsConstants.TRANSFER_FAILED_BALANCE:
                    // Lógica para manejar el evento de balance fallido
                    await TranferFailedBalance(message);
                    break;
            }
        }

        private async Task BalancedInitiated(string message)
        {
            var entity = JsonConvert.DeserializeObject<BalanceEntity>(message);
            entity.CurrentState = CurrentStateConstants.PENDING;

            var saveEntity = await ProcessDatabase(entity);

            //Solo mandamos esos 2 cam pos por que son los unicos que estaran en la tabla de transaccion,
            //y no queremos mandar datos que no tenemos o que no son necesarios para el proceso
            var eventModel = new { saveEntity.CorrelationId, saveEntity.CustomerId };

            if (saveEntity.Id != 0)
            {
                //MS TRANSACTION
                await _serviceBusSenderService.Execute(eventModel, SendSubscriptionConstants.BALANCE_CONFIRMED);
            }
            else
            {
                //MS TRANSACTION
                await _serviceBusSenderService.Execute(eventModel, SendSubscriptionConstants.BALANCE_FAILED);
            }
        }
        private async Task TranferConfirmedBalance(string message)
        {
            var entity = JsonConvert.DeserializeObject<BalanceEntity>(message);
            entity.CurrentState = CurrentStateConstants.COMPLETED;
            await ProcessDatabase(entity);
        }

        private async Task TranferFailedBalance(string message)
        {
            var entity = JsonConvert.DeserializeObject<BalanceEntity>(message);
            entity.CurrentState = CurrentStateConstants.CANCELED;
            await ProcessDatabase(entity);
        }
        public async Task<BalanceEntity> ProcessDatabase(BalanceEntity entity)
        {
            var entityExist = await _databaseService.Balance
                .FirstOrDefaultAsync(x => x.CorrelationId == entity.CorrelationId);

            if (entityExist == null)
            {
                entity.BalanceDate = DateTime.UtcNow;
                await _databaseService.Balance.AddAsync(entity);
                await _databaseService.SaveAsync();
                return entity;
            }

            else 
            {
                entityExist.BalanceDate = DateTime.UtcNow;
                entityExist.CurrentState = entity.CurrentState;
                _databaseService.Balance.Update(entityExist);
                await _databaseService.SaveAsync();
                return entityExist;
            }
        }
    }
}
