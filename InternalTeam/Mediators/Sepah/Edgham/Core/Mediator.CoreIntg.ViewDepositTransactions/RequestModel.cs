using Newtonsoft.Json;
using System.ComponentModel;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.CoreIntg.ViewDepositTransactions
{
    public class RequestModel : CoreEdghamRequest
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        [Description("شماره سپرده")]
        public string DepositNumber { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        [Description("از تاریخ")]
        public string FromDate { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        [Description("تا تاریخ")]
        public string ToDate { get; set; }

        [Description("نام کاربری")]
        public string UserName { get; set; }

        [Description("نام بانک")]
        public string BankName { get; set; }

        [Description("آدرس شبکه")]
        public string IPAdresess { get; set; }

        [Description("کد شعبه")]
        public string BranchCode { get; set; }
    }
}
