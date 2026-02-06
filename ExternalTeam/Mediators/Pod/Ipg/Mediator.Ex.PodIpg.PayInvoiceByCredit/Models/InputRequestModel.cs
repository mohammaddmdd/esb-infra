using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.ComponentModel;

namespace Mediator.Ex.PodIpg.PayInvoiceByCredit.Models
{
    public class InputRequest
    {
        [Description("شناسه فاکتور")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string InvoiceId { get; set; }

        [Description("شناسه تفویض کنندگان")]
        public string[] DelegatorId { get; set; }

        [Description("کد تفویض")]
        public string[] DelegationHash { get; set; }

        [Description("پرداخت فقط از طریق تفویض")]
        public string ForceDelegation { get; set; }

        [Description("کد حساب دیجیتال")]
        public string Wallet { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string Token { get; set; }
    }
}
