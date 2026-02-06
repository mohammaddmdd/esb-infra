using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.ComponentModel;

namespace Mediator.Ex.Hovita.Barat.PublishRequestInquiry.Models
{
    public class InputRequest
    {
        [Description("رشته ی شامل اطلاعات کارگزار")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string ClientInfo { get; set; }

        [Description(" شماره/شناسه مل ي فرد مورد نظر  ")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString=>1194;")]
        public string NationalNumber { get; set; }

        [Description("شناسه يکتای 13 رقمي درخواست")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;")]
        public string RequestId { get; set; }
    }
}
