using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Ex.FavaCar.GetUserRejecttionAdvocacyList.Models
{
    public class InputRequest
    {
        //[JsonProperty(Required = Required.Always)]
        //[JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString=>1194;")]
        public string NationalCode { get; set; }
        public string DateTime { get; set; }
        public string AccountNumber { get; set; }
        public string ShabaNumber { get; set; }
    }
}
