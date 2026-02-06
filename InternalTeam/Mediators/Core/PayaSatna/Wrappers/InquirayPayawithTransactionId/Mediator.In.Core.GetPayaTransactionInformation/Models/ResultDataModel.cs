using Newtonsoft.Json;

namespace Mediator.In.Core.GetPayaTransactionInformation.Models
{
    public class ResultDataModel
    {
        [JsonProperty("TransactionId")]
        public string TransactionId { get; set; }
        [JsonProperty("TransactionCode")]
        public string TransactionCode { get; set; }
        [JsonProperty("EndToEndId")]
        public string EndToEndId { get; set; }
        [JsonProperty("IsSuccess")]
        public bool? IsSuccess { get; set; }
        [JsonProperty("RsCode")]
        public int? RsCode { get; set; }
    }

    
}
