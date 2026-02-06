using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.ComponentModel;

namespace Mediator.CMS.HotCard.Models
{
    public class InputRequestModel
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        [Description("شماره کارت")]
        public string CardPan { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        [Description("نوع درخواست")]
        public string Cause { get; set; }

        public string ClientType { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string FeePayType { get; set; }

        public string PayFeeAccountNumber { get; set; }
        public string TransactionId { get; set; }

    }
}

