using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.ComponentModel;

namespace Mediator.InquiryOtherBankIbanInfo
{
    public class RequestModel
    {
        [Description("شماره شبا مقصد")]
        [JsonProperty(Required = Required.Always, PropertyName = "iban")]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string Iban { get; set; }

        [Description("شناسه واریز")]
        [JsonProperty(PropertyName = "paymentId")]
        public string PaymentId { get; set; }
        public bool IsGovernmentAccount { get; set; } = false;

        public bool? PrintErrorInResultPage { get; set; } = false;
        [JsonConverter(typeof(ESBJsonConverter), "NumericString=>1038")]
        public string Amount { get; set; }

       // public string ApplicantBicCode { get; set; }
    }
}
