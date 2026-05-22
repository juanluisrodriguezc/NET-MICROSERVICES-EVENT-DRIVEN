using Azure.Messaging.ServiceBus;
using Bank.Transaction.Api.Application.External.ServiceBusSender;
using System.Text.Json;

namespace Bank.Balance.Api.External.ServiceBusSender
{
    public class ServiceBusSenderService : IServiceBusSenderService
    {
        private readonly ServiceBusClient _serviceBusClient;
        private readonly string _topicName;

        public ServiceBusSenderService(IConfiguration _configuration)
        {
            _serviceBusClient = new ServiceBusClient(_configuration["SERVICEBUSCONSTR"]);
            _topicName = _configuration["SERVICEBUSTOPIC"];
        }

        public async Task Execute(object eventModel, string subscription)
        {
            await using var send = _serviceBusClient.CreateSender(_topicName);
            string messageBody = JsonSerializer.Serialize(eventModel);

            ServiceBusMessage busMessage = new ServiceBusMessage(messageBody);
            busMessage.ContentType = "application/json";
            busMessage.Subject = subscription;

            await send.SendMessageAsync(busMessage);
        }

    }
}
