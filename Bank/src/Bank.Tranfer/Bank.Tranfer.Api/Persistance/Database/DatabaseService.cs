using Bank.Tranfer.Api.Application.Database;
using Bank.Tranfer.Api.Domain.Entities.Tranfer;
using Microsoft.EntityFrameworkCore;

namespace Bank.Tranfer.Api.Persistance.Database
{
    // Clase principal que representa el contexto de base de datos (DbContext)
    // Hereda de DbContext y cumple con la interfaz IDatabaseService
    public class DatabaseService : DbContext, IDatabaseService
    {
        // Constructor que recibe las opciones de configuración (cadena de conexión, etc.)
        public DatabaseService(DbContextOptions options) : base(options)
        {
        }

        // DbSet representa la tabla Tranfer en la base de datos
        public DbSet<TranferEntity> Transfer { get; set; }

        // Método para guardar los cambios en la base de datos
        // Devuelve true si se guardó al menos un registro
        public async Task<bool> SaveAsync()
        {
            return await base.SaveChangesAsync() > 0;
        }

        // Se ejecuta cuando se está creando el modelo de la base de datos
        // Aquí se pueden configurar tablas, relaciones, índices, etc.
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
        }
    }
}