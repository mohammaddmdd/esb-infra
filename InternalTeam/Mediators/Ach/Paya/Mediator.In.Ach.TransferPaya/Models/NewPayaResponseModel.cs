using Newtonsoft.Json;

namespace Mediator.In.Ach.TransferPaya.Models
{
    public class NewPayaResponseModel
    {
        [JsonProperty("IsSuccess")]
        public bool IsSuccess { get; set; }

        [JsonProperty("RsCode")]
        public int RsCode { get; set; }

        [JsonProperty("Message")]
        public string Message { get; set; }

        [JsonProperty("ResultData")]
        public ResultData ResultData { get; set; }
    }

    public partial class ResultData
    {
        [JsonProperty("Amount")]
        public string Amount { get; set; }

        [JsonProperty("RecieverFullName")]
        public string RecieverFullName { get; set; }

        [JsonProperty("DestinationIban")]
        public string DestinationIban { get; set; }

        [JsonProperty("Description")]
        public string Description { get; set; }

        [JsonProperty("TransactionDate")]
        public string TransactionDate { get; set; }

        [JsonProperty("TransactionId")]
        public string TransactionId { get; set; }

        [JsonProperty("EndToEndId")]
        public string EndToEndId { get; set; }

        [JsonProperty("TransactionCode")]
        public string TransactionCode { get; set; }

        [JsonProperty("RegistrationDate")]
        public string RegistrationDate { get; set; }
    }
}
