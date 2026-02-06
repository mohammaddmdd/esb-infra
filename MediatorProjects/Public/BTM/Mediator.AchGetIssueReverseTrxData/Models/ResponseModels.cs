using Newtonsoft.Json;

namespace Mediator.AchGetIssueReverseTrxData.Models
{
    public class TransactionResponse
    {
        [JsonProperty(Required = Required.Always)]
        public string TransactionId { get; set; }

        public int State { get; set; }

        public string TransactionKindStep { get; set; }

        public string ReversedObject { get; set; }
    }    

    public class TransactionReverseObject
    {
        public string TransactionCode { get; set; }

        public string DocNumber { get; set; }
    }
}
