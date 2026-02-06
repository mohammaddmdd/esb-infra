using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Charging.TopUpChargeReverse
{
    public class RequestModel
    {

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        public string ClientGuid { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        public string TraceNo { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        public string ReferenceNo { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int TopupType { get; set; }

        public BcpRequestModel AsBcpRequestModel(string sender, string guid)
        {
            return new BcpRequestModel
            {
                ProductId = "03",
                ReferenceNo = ReferenceNo,
                TraceNo = TraceNo,
                Guid = guid,
                Sender = sender,
                TopupType = TopupType.ToString()
            };
        }
    }

}
