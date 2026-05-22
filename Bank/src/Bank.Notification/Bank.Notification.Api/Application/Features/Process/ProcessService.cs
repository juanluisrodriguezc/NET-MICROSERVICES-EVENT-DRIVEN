using Bank.Notification.Api.Application.Database;
using Bank.Notification.Api.Application.External.SendGridEmail;
using Bank.Notification.Api.Application.Features.Process;
using Bank.Notification.Api.Application.Models;
using Bank.Notification.Api.Domain.Constants;
using Bank.Notification.Api.Domain.Entities.Notification;
using Newtonsoft.Json;

namespace Bank.Balance.Api.Application.Features.Process
{
    public class ProcessService : IProcessService
    {
        private readonly IDatabaseService _databaseService;
        private readonly ISendGridEmailService _sendGridEmailService;
        private readonly IConfiguration _configuration;
        public ProcessService(IDatabaseService databaseService, ISendGridEmailService sendGridEmailService, IConfiguration configuration)
        {
            _databaseService = databaseService;
            _sendGridEmailService = sendGridEmailService;
            _configuration = configuration;
        }

        public async Task Execute(string message, string subscription)
        {
            var entity = JsonConvert.DeserializeObject<NotificationEntity>(message);
            
            string emailPayload = String.Empty;
            string fromEmail = _configuration["SENDGRIDFROMEMAIL"];
            string toEmail = "johnnytesting0920@outlook.com";

            var eventModel = new { entity.CorrelationId, entity.CustomerId };

            if (subscription.Equals(ReceivedSubscriptionsConstants.TRANSACTION_COMPLETED))
            {
                entity.TransactionState = true;
                entity.Content = "Tu transferencia se ha procesado exitosamente";
                
                string status = "Transferencia Exitosa";
                emailPayload = CreateSendGridModel.Create(status, entity.Content, fromEmail, toEmail);
            }
            else
            {
                entity.TransactionState = false;
                entity.Content = "Lo siento ha ocurrido un error, intentalo mas tarde";

                string status = "Transferencia Fallida";
                emailPayload = CreateSendGridModel.Create(status, entity.Content, fromEmail, toEmail);
            }

            await ProcessDatabase(entity);
            await _sendGridEmailService.Execute(emailPayload);
        }

        public async Task ProcessDatabase(NotificationEntity entity)
        {
            entity.Type = "email";
            await _databaseService.AddAsync(entity);
        }
    }
}