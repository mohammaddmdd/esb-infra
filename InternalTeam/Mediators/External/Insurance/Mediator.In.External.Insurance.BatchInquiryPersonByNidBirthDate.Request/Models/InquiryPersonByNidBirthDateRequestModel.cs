using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.ComponentModel;

namespace Mediator.In.External.Insurance.BatchInquiryPersonByNidBirthDate.Request.Models
{
    public class InquiryPersonByNidBirthDateRequestModel
    {
        [Description("تاریخ تولد")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string BirthDate { get; set; }

        [Description("شماره ملی")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string NationalId { get; set; }
    }
}
