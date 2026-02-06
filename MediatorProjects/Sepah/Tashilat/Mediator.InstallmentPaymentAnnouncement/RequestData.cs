
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.ComponentModel;

namespace Mediator.InstallmentPaymentAnnouncement
{
    public class RequestData
    {
        [Description("شماره حساب مبدا")]
        [JsonProperty(Required = Required.Always, PropertyName = "SourceDepositNumber")]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        public string SourceDepositNumber { get; set; }
        [Description("مبلغ")]
        [JsonProperty(Required = Required.Always, PropertyName = "Amount")]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        public string Amount { get; set; }

        [Description("شماره قرارداد")]
        [JsonProperty(Required = Required.Always, PropertyName = "ContractNumber")]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        public string ContractNumber { get; set; }

        [Description("شماره اقساط")]
        [JsonProperty(Required = Required.Always, PropertyName = "InstallmentNumber")]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        public string InstallmentNumber { get; set; }

        [Description("تعداد اقساط")]
        [JsonProperty(Required = Required.Always, PropertyName = "InstallmentCount")]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        public string InstallmentCount { get; set; }

    }
}
