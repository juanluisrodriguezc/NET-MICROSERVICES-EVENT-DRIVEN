using Bank.Tranfer.Api.Domain.Entities.Tranfer;
using Microsoft.EntityFrameworkCore;

namespace Bank.Tranfer.Api.Application.Database
{
    /// <summary>
    /// Interfaz que define los métodos y propiedades para interactuar con la base de datos.
    /// Esto permite usar el "Repository Pattern" y facilita las pruebas (testing).
    /// </summary>
    public interface IDatabaseService
    {
        /// <summary>
        /// Propiedad que representa la tabla "Transactions" en la base de datos.
        /// A través de esta propiedad podemos hacer consultas (ToList, Where, etc.)
        /// y guardar entidades de tipo TransactionEntity.
        /// </summary>
        DbSet<TranferEntity> Transfer { get; set; }

        /// <summary>
        /// Método que guarda todos los cambios realizados en la base de datos.
        /// Devuelve "true" si se guardaron los cambios correctamente.
        /// </summary>
        Task<bool> SaveAsync();
    }
}