using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Collections.Generic;

namespace Mediator.In.ModernBanking.SendTransferOtp.Models
{
    public class RequestModel
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string SourceDepositNumber { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString=>1038")]
        public string TransactionType { get; set; }

        [JsonProperty(Required = Required.Always)]
        public List<TransferData> TransferData { get; set; }
    }

    public class TransferData
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string DestDepositNumber { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941;NumericString=>1038")]
        public string Amount { get; set; }
    }

    public class TransferDataForServise
    {
        public string destination { get; set; }
        public int amount { get; set; }
    }
}
