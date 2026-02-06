using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.ComponentModel;

namespace Mediator.Charging.ReverseTransaction
{
    public class RequestModel
    {
        [Description("شناسه یکتا")]
        public string Guid { get; set; }

        [Description("کد محصول")]
        public string ProductId { get; set; }

        [Description("شناسه محصول")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        public string ProductItems { get; set; }

        [Description("شماره پیگیری")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        public string TraceNo { get; set; }

        [Description("شماره ارجاع")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        public string ReferenceNo { get; set; }

        [Description("تاریخ درخواست")]
        public string RequestDate { get; set; }

        [Description("زمان درخواست")]
        public string RequestTime { get; set; }
        public string ClientGuid { get; set; }
        public string Sender { get; set; }
    }   
}
