using Newtonsoft.Json;
using System.ComponentModel;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Ex.SamaCheque.GetBouncedChequesByPersonInfo.Models
{
    public class InputRequest
    {
        [Description("اطلاعات شخص")]
        [JsonProperty(Required = Required.Always)]
        public PersonInfo PersonInfo { get; set; }

        [Description("كد رهگيري درخواست")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string RequestInfo { get; set; }
    }

    public class PersonInfo
    {
        [Description("کد ملی")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string NationalId { get; set; }

        [Description("نوع شخص")]
        [JsonProperty(Required = Required.Always)]
        public int PersonType { get; set; }
    }
}
