using Newtonsoft.Json;
using System.ComponentModel;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Ex.Nix.SabteAhval.GetEstelam14.Models
{
    public class InputRequest
    {
        [Description("شماره ملی")]        
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString=>1194;")]
        public string NationalId { get; set; }

        [Description("تاریخ تولد")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString=>1194;")]
        public string BirthDate { get; set; }
        
        [Description("نام کاربر درخواست کننده")]
        public string EndUserName { get; set; }

        [Description("آدرس کاربر درخواست کننده")]
        public string EndUserIp { get; set; }
    }
}
