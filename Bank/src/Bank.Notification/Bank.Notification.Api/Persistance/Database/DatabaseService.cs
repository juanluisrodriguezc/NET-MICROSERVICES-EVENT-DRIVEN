using Bank.Notification.Api.Application.Database;
using Bank.Notification.Api.Domain.Entities.Notification;
using Microsoft.Azure.Cosmos;

namespace Bank.Notification.Api.Persistance.Database
{
    // Clase principal que representa el contexto de base de datos (DbContext)
    // Hereda de DbContext y cumple con la interfaz IDatabaseService
    public class DatabaseService : IDatabaseService
    {
        private readonly CosmosClient cosmosClient;
        private readonly Container container;

        public DatabaseService(IConfiguration configuration)
        {
            string connectionString = configuration["NOTIFICATIONDBCONSTR"];
            string database = configuration["NOTIFICATIONDBNAME"];
            string containerName = configuration["NOTIFICATIONDBCONTAINER"];

            cosmosClient = new CosmosClient(connectionString);
            container = cosmosClient.GetContainer(database, containerName);
        }

        public async Task<bool> AddAsync(NotificationEntity entity)
        {
            entity.Id = Guid.NewGuid().ToString();
            entity.NotificationDate = DateTime.UtcNow;

            var respond = await container.CreateItemAsync(entity, new PartitionKey(entity.CorrelationId));
            if (respond.StatusCode == System.Net.HttpStatusCode.Created)
                return true;
            return false;
        }

        public async Task<List<NotificationEntity>> GetAllAsync()
        {
            var query = container.GetItemQueryIterator<NotificationEntity>("SELECT * FROM c");
            var list = new List<NotificationEntity>();

            while (query.HasMoreResults)
            {
                var response = await query.ReadNextAsync();
                list.AddRange(response);
            }
            return list;
        }
    }
}