using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.ComponentModel;

namespace Mediator.Ex.Diba.InquiryOfSayadChequeStatus.Models
{
    public class InputRequest
    {
        [Description("شناسه استعلام چک صیاد")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313")]
        public string ChequeSerial { get; set; }
    }
}
