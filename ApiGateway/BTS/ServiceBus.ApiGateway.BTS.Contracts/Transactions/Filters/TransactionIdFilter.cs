using Newtonsoft.Json;

namespace ServiceBus.ApiGateway.BTS.Contracts.Transactions.Filters
{
    public class TransactionIdFilter
    {
        [JsonProperty(Required = Required.Always)]
        public string TransactionId { get; set; }

        public bool BypassTrxDate { get; set; } = false;
    }
}
