using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.ComponentModel;

namespace Mediator.Cbi.PolPay.ACMT022.Models.SubModels
{
    public class OriginalInfo
    {
        [Description("نام مشتری")]
        public string OriginalPartyName { get; set; }

        [Description("جنسیت")]
        public string OriginalPartyPrefix { get; set; }

        [Description("نام خانوادگی")]
        public string OriginalPartyFamilyName { get; set; }

        [Description("شماره موبایل ")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;")]
        public string OriginalPartyMobileNumber { get; set; }
    }
}
