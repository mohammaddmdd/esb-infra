using Mediator.Ex.Sitaad.Stamp.OfflineRevoke.Models.SubModels;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.ComponentModel;
using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Stamp.OfflineRevoke.Models
{
    public class InputRequest
    {
        [Description("شماره ملی/شناسه ملی/شماره اتباع فراگیر خارجی مصرف کننده")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString=>1194")]
        public string RequestNationalId { get; set; }

        [Description("شناسه یکتای ایجاد شده در خرید تمبر")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString=>1194")]
        public string UsedTrackingCode { get; set; }

        [Description("اطلاعات تمبر")]
        [JsonProperty(Required = Required.Always)]
        public List<UsedInfoInputRequest> UsedInfo { get; set; }
    }
}
