using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.In.Hamyari.AcceptLegalCustomer.Models
{
    public interface IRequestBody { }

    public class InputRequestModel : IRequestBody
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string SerialNumber { get; set; }
       
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString")]
        public string RequestVersion { get; set; }
       
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string BankerCode { get; set; }

        public string Comment { get; set; }
        public string CommentForCustomer { get; set; }
    }
}
