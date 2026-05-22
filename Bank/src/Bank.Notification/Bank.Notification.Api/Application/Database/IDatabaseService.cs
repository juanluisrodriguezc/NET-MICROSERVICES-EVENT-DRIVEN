using Bank.Notification.Api.Domain.Entities.Notification;

namespace Bank.Notification.Api.Application.Database
{
    /// <summary>
    /// Interfaz que define los métodos y propiedades para interactuar con la base de datos.
    /// Esto permite usar el "Repository Pattern" y facilita las pruebas (testing).
    /// </summary>
    public interface IDatabaseService
    {
        Task<bool> AddAsync(NotificationEntity entity);
    }
}