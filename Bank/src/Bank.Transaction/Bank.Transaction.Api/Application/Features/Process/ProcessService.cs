using Bank.Transaction.Api.Application.Database;
using Bank.Transaction.Api.Application.External.ServiceBusSender;
using Bank.Transaction.Api.Domain.Constants;
using Bank.Transaction.Api.Domain.Entities.Transaction;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;

namespace Bank.Transaction.Api.Application.Features.Process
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
                case ReceivedSubscriptionsConstants.TRANSACTION_INITIATED:
                    // Lógica para manejar el evento de transacción iniciada
                    await TransactionInitiated(message);
                    break;  

                case ReceivedSubscriptionsConstants.BALANCE_CONFIRMED:
                    // Lógica para manejar el evento de balance confirmado
                    await BalanceConfirmed(message);
                    break;

                case ReceivedSubscriptionsConstants.BALANCE_FAILED:
                    // Lógica para manejar el evento de balance fallido
                    await BalanceFailed(message);
                    break;

                case ReceivedSubscriptionsConstants.TRANSFER_FAILED:
                    // Lógica para manejar el evento de transferencia fallida
                    await TranferFailed(message);
                    break;

                case ReceivedSubscriptionsConstants.TRANSFER_CONFIRMED:
                    // Lógica para manejar el evento de transferencia confirmada
                    await TranferConfirmed(message);
                    break;
            }
        }

        private async Task TransactionInitiated(string message)
        {
            var entity = JsonConvert.DeserializeObject<TransactionEntity>(message);
            entity.CurrentState = CurrentStateConstants.PENDING;

            var saveEntity = await ProcessDatabase(entity);

            //Solo mandamos esos 2 cam pos por que son los unicos que estaran en la tabla de transaccion,
            //y no queremos mandar datos que no tenemos o que no son necesarios para el proceso
            var eventModel = new { saveEntity.CorrelationId, saveEntity.CustomerId };

            if (saveEntity.Id != 0)
            {
                //MS BALANCE
                await _serviceBusSenderService.Execute(eventModel, SendSubscriptionConstants.BALANCE_INITIATED);
            }
            else
            {
                //MS NOTIFICATION
                await _serviceBusSenderService.Execute(eventModel, SendSubscriptionConstants.TRANSACTION_FAILED);
            }
        }

        private async Task BalanceConfirmed(string message)
        {
            var entity = JsonConvert.DeserializeObject<TransactionEntity>(message);
            entity.CurrentState = CurrentStateConstants.PENDING;

            var saveEntity = await ProcessDatabase(entity);

            var eventModel = new { saveEntity.CorrelationId, saveEntity.Amount, saveEntity.SourceAccount, 
                saveEntity.DestinationAccount, saveEntity.CustomerId };

            //MS TRANSACTION
            await _serviceBusSenderService.Execute(eventModel, SendSubscriptionConstants.TRANSFER_INITIATED);

        }
        private async Task BalanceFailed(string message)
        {
            var entity = JsonConvert.DeserializeObject<TransactionEntity>(message);
            entity.CurrentState = CurrentStateConstants.CANCELED;

            var saveEntity = await ProcessDatabase(entity);

            var eventModel = new
            {
                saveEntity.CorrelationId,
                saveEntity.Amount,
                saveEntity.CustomerId
            };

            //MS NOTIFICATION
            await _serviceBusSenderService.Execute(eventModel, SendSubscriptionConstants.TRANSACTION_FAILED);
        }

        private async Task TranferConfirmed(string message)
        {
            var entity = JsonConvert.DeserializeObject<TransactionEntity>(message);
            entity.CurrentState = CurrentStateConstants.COMPLETED;

            var saveEntity = await ProcessDatabase(entity);

            var eventModel = new
            {
                saveEntity.CorrelationId,
                saveEntity.Amount,
                saveEntity.CustomerId
            };

            //MS NOTIFICATION
            await _serviceBusSenderService.Execute(eventModel, SendSubscriptionConstants.TRANSACTION_COMPLETED);
            //MS BALANCE
            await _serviceBusSenderService.Execute(eventModel, SendSubscriptionConstants.TRANSFER_CONFIRMED_BALANCE);
        }

        private async Task TranferFailed(string message)
        {
            var entity = JsonConvert.DeserializeObject<TransactionEntity>(message);
            entity.CurrentState = CurrentStateConstants.CANCELED;

            var saveEntity = await ProcessDatabase(entity);

            var eventModel = new
            {
                saveEntity.CorrelationId,
                saveEntity.Amount,
                saveEntity.CustomerId
            };

            //MS NOTIFICATION
            await _serviceBusSenderService.Execute(eventModel, SendSubscriptionConstants.TRANSACTION_FAILED);
            //MS BALANCE
            await _serviceBusSenderService.Execute(eventModel, SendSubscriptionConstants.TRANSFER_FAILED_BALANCE);
        }

        public async Task<TransactionEntity> ProcessDatabase(TransactionEntity entity)
        {
            var entityExist = await _databaseService.Transaction
                .FirstOrDefaultAsync(x => x.CorrelationId == entity.CorrelationId);

            if (entityExist == null)
            {
                entity.TransactionDate = DateTime.UtcNow;
                await _databaseService.Transaction.AddAsync(entity);
                await _databaseService.SaveAsync();
                return entity;
            }

            else 
            {
                entityExist.TransactionDate = DateTime.UtcNow;
                entityExist.CurrentState = entity.CurrentState;
                _databaseService.Transaction.Update(entityExist);
                await _databaseService.SaveAsync();
                return entityExist;
            }
        }
    }
}
