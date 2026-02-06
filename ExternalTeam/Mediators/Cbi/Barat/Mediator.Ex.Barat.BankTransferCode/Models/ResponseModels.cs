using Mediator.Ex.Barat.BankTransferCode.Models.SubModels;
using Newtonsoft.Json;

namespace Mediator.Ex.Barat.BankTransferCode.Models
{
    public class Response
    {
        [JsonProperty("dateTime")]
        public string DateTime { get; set; }
        
        [JsonProperty("retCode")]
        public string ReturnCode { get; set; }
        
        [JsonProperty("retDesc")]
        public string ReturnDescription { get; set; }
        
        [JsonProperty("httpStatus")]
        public string HttpStatus { get; set; }
        
        [JsonProperty("baratTransferId")]
        public long? BaratTransferId { get; set; }
        
    }
}
