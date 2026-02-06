using ServiceBus.ApiGateway.Core.Business.Helper;
using System.ComponentModel;
using Newtonsoft.Json;

namespace Mediator.SabteAhval.InquiryPersonByNidBirthDate.Models
{
    public class RequestModel
    {
        [Description("تاریخ تولد")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        public string BirthDate { get; set; }

        [Description("شماره ملی")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        public string NationalId { get; set; }
    }
}

   
