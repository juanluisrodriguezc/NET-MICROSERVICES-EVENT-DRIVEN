using Newtonsoft.Json;
using System.Text.Json.Serialization;

namespace Bank.Notification.Api.Domain.Entities.Notification
{
    /// <summary>
    /// Representa una entidad de Balance en el sistema bancario.
    /// Esta clase se mapea directamente a una tabla en la base de datos.
    /// </summary>
    public class NotificationEntity
    {
        //CosmosDB requiere que la propiedad Id sea de tipo string y se mapee a la propiedad id en CosmosDB
        //Asi como el nombre de las propiedades debe coincidir con el nombre de las columnas en la base de datos
        //Y finalmente debe ser minuscula para que CosmosDB pueda mapearla correctamente
        //Para eso ocupamos el atributo JsonProperty (necesitamos instalar Newtonsoft) para mapear la propiedad Id a id en CosmosDB
      
        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("correlationId")]
        public string CorrelationId { get; set; }

        [JsonProperty("notificationDate")]
        public DateTime NotificationDate { get; set; }
        
        [JsonProperty("type")]
        public string Type { get; set; }
        
        [JsonProperty("content")]
        public string Content { get; set; }
        
        [JsonProperty("transactionState")]
        public bool TransactionState { get; set; }
        
        [JsonProperty("customerId")]
        public int CustomerId { get; set; }        
    }
}