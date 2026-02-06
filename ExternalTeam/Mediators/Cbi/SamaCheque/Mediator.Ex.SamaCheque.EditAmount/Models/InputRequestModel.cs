using System.ComponentModel;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Ex.SamaCheque.EditAmount.Models
{
    public class InputRequest
    {
        [Description("اطلاعات اصلاح مبلغ")]
        [JsonProperty(Required = Required.Always)]
        public EditAmount EditAmount { get; set; }

        [Description("كد رهگيري درخواست")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string RequestInfo { get; set; }
    }

    public class EditAmount
    {
        [Description("كد رهگيري")]
        [JsonProperty(Required = Required.Always)]
        public long IdCheque { get; set; }

        [Description("كد بانك")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "Length(2:2)=>1417")]
        public int BankCode { get; set; }

        [Description("مبلغ چك")]
        [JsonProperty(Required = Required.Always)]
        public long Amount { get; set; }

        [Description("مبلغ برگشتي")]
        [JsonProperty(Required = Required.Always)]
        public long BouncedAmount { get; set; }
    }
}
