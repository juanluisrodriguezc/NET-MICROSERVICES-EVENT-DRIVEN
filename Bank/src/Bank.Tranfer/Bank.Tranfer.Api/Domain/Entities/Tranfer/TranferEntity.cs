namespace Bank.Tranfer.Api.Domain.Entities.Tranfer
{
    /// <summary>
    /// Representa una entidad de Balance en el sistema bancario.
    /// Esta clase se mapea directamente a una tabla en la base de datos.
    /// </summary>
    public class TranferEntity
    {
        public int Id { get; set; }
        public string CorrelationId { get; set; }
        public DateTime TransferDate { get; set; }
        public string CurrentState { get; set; }
        public decimal Amount { get; set; }
        public string SourceAccount { get; set; }
        public string DestinationAccount { get; set; }
        public int CustomerId { get; set; }
    }
}