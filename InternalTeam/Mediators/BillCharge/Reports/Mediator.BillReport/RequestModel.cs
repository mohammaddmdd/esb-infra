using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.ComponentModel;

namespace Mediator.BillReport
{
    public class RequestModel
    {
        [Description("شماره حساب")]
        public string AccountNumber{ get; set; }

        [Description("شماره کارت")]
        public string Pan { get; set; }

        [Description("تاریخ ابتدا")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        public string FromDate { get; set; }

        [Description("تاریخ انتها")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        public string ToDate { get; set; }
    }
}
