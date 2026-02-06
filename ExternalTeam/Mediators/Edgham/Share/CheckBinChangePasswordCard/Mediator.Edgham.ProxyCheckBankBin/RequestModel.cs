using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;


namespace Mediator.Edgham.ProxyCheckBankBin
{
    public class Request
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "WhiteList(0,1)=>1194")]
        public int ChangePasswordType { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyNumericString=>3064;Length(16:16)=>3199")]
        public string CardNumber { get; set; }

        public string BankBIN { get => CardNumber.Substring(0, 6); }
    }
}
