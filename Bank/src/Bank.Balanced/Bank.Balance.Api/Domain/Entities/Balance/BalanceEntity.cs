namespace Bank.Balance.Api.Domain.Entities.Balance
{
    /// <summary>
    /// Representa una entidad de Balance en el sistema bancario.
    /// Esta clase se mapea directamente a una tabla en la base de datos.
    /// </summary>
    public class BalanceEntity
    {
        public int Id { get; set; }
        public string CorrelationId { get; set; }
        public DateTime BalanceDate { get; set; }
        public string CurrentState { get; set; }
        public int CustomerId { get; set; }
    }
}