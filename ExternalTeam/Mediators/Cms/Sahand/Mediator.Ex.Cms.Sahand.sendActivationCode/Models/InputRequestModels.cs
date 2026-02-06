using Newtonsoft.Json;
using System.ComponentModel;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;

namespace Mediator.Ex.Cms.Sahand.SendActivationCode.Models
{
    public class InputRequest
    {
        [Description("کد پیگیری ارسالی")]
        [JsonProperty("trace", Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;Length(:8)=>1114")]
        public string Trace { get; set; }

        [Description("شناسه دنا")]
        [JsonProperty("tokenRequestorId", Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;Length(11:11)=>1114")]
        public string TokenRequestorId { get; set; }

        [Description("شناسه نشانه")]
        [JsonProperty("tokenUniqueReference", Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;Length(:50)=>1114")]
        public string TokenUniqueReference { get; set; }

        [JsonProperty("encDeviceInfo", Required = Required.Always)]
        public string EncDeviceInfo { get; set; }

        [JsonProperty("encActivationMethod", Required = Required.Always)]
        public string EncActivationMethod { get; set; }

        [Description("کد فعال سازی")]
        [JsonProperty("encActivationCode", Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;Length(:32)=>1114")]
        public string EncActivationCode { get; set; }

        [Description("تاریخ و زمان انقضا")]
        [JsonProperty("dataValidUntilTimestamp", Required = Required.Always)]
       // [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;DateTime(yyyy-MM-ddThh:mm:sszzz)=>1207")]
	   //[JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string DataValidUntilTimestamp { get; set; }
    }   
}
