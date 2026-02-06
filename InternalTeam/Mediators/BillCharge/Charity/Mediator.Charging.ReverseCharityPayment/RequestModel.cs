using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Charging.ReverseCharityPayment
{

    public class RequestModel
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string TransactionId { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string ClientGuid { get; set; }
        public long? TraceNo { get; set; }
        public long? ReferenceNo { get; set; }
        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(yyyyMMdd)")]
        public string RequestDate { get; set; }
        [JsonConverter(typeof(ESBJsonConverter), "DateTime(HHmmss)")]
        public string RequestTime { get; set; }

        public string CreateRequestModel(string senderName, string guid,string productId)
        {
            return new
            {
                Sender = senderName,
                Guid = guid,
                ProductId = int.Parse(productId),
                TraceNo,
                ReferenceNo,
                RequestDate,
                RequestTime,
            }.ToJson();
        }
    }
}
