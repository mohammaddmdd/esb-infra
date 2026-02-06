using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Charging.InqueryCharityPayment
{

    public class RequestModel
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string ClientGuid { get; set; }
        [JsonProperty(Required = Required.Always)]
        public long Amount { get; set; }
        [JsonProperty(Required = Required.Always)]
        public int CompanyCode { get; set; }
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyNumericString=>1038")]
        public string TerminalType { get; set; }

        public string CreateRequestModel(string senderName, string guid, string productId)
        {
            return new
            {
                Sender = senderName,
                Guid = guid,
                ProductId = int.Parse(productId),
                Amount,
                CompanyCode,
                TerminalType = int.Parse(TerminalType)

            }.ToJson();
        }
    }
}
