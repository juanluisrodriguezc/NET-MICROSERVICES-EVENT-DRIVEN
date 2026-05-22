using Bank.Transaction.Api.Application.Database;
using Bank.Transaction.Api.Domain.Entities.Transaction;
using Microsoft.EntityFrameworkCore;

namespace Bank.Transaction.Api.Persistance.Database
{
    // Clase principal que representa el contexto de base de datos (DbContext)
    // Hereda de DbContext y cumple con la interfaz IDatabaseService
    public class DatabaseService : DbContext, IDatabaseService
    {
        // Constructor que recibe las opciones de configuración (cadena de conexión, etc.)
        public DatabaseService(DbContextOptions options) : base(options)
        {
        }

        // DbSet representa la tabla Transaction en la base de datos
        public DbSet<TransactionEntity> Transaction { get; set; }

        // Método para guardar los cambios en la base de datos
        // Devuelve true si se guardó al menos un registro
        public async Task<bool> SaveAsync()
        {
            try
            {
                return await base.SaveChangesAsync() > 0;
            }
            catch (Exception ex)
            {
                return false;
            }
            
        }

        // Se ejecuta cuando se está creando el modelo de la base de datos
        // Aquí se pueden configurar tablas, relaciones, índices, etc.
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
        }
    }
}