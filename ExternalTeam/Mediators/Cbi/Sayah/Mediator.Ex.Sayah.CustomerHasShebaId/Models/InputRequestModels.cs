using ServiceBus.ApiGateway.Core.Business.Helper;
using System.ComponentModel;
using Newtonsoft.Json;

namespace Mediator.Ex.Sayah.CustomerHasShebaId.Models
{
    public class InputRequest
    {
        [Description("نوع متقاضی")]
        [JsonProperty(Required = Required.Always)]
        public long AccountOwnerType { get; set; }
        
        [Description("شماره ملی شخص حقیقی")]
        [JsonConverter(typeof(ESBJsonConverter), "NumericString=>1194")]
        public string NationalId { get; set; }

        [Description("شناسه حقوقی اشخاص حقوقی یا کد فیدای اتباع خارجی")]
        [JsonConverter(typeof(ESBJsonConverter), "NumericString=>1194")]
        public string LegalId { get; set; }

        [Description("شماره شبای حساب")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string ShebaId { get; set; }
    }
}
