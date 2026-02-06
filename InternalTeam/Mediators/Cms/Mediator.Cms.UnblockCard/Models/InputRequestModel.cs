using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Cms.UnblockCard.Models
{
    public interface IRequestBody { }

    public class InputRequestModel : IRequestBody
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyNumericStringConverter))]
        public string CardNumber { get; set; }

        public string ClientType { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string FeePayType { get; set; }

        public string FeeDepositNumber { get; set; }

        public string DeviceIP { get; set; }

        public string TerminalId { get; set; }

        public string TerminalTypeCode { get; set; }
    }
}
