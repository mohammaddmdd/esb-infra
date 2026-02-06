using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.ComponentModel;

namespace Mediator.Ex.Hovita.Barat.EndorsementInquiry.Models
{
    public class InputRequest
    {
        [Description("شناسه 16 رقمي برات")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string DraftId { get; set; }


        [Description("كد/شناسه ملی دارنده واحد ظهرنويسي برات")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string OwnerNationalNumber { get; set; }


        [Description("شناسه 10 رقمی منحصربه فرد هر واحد ظهرنويسی بخشی")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string EndorsementSerialNumber { get; set; }


        [Description("اطلاعات كارگزار")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string ClientInfo { get; set; }
    }

}
