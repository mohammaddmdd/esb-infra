using Newtonsoft.Json;

namespace Mediator.Ex.IranianRanking.AccountLogin.Models
{
    public class OutputRequest
    {
        /// <summary>
        /// شناسه کلاینت 
        /// </summary>        
        [JsonProperty("clientId")]
        public string ClientId { get; set; }

        public static OutputRequest Create(string clientId)
        {
            return new OutputRequest { ClientId = clientId };
        }
    }
}
