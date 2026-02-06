using ServiceBus.ApiGateway.Core.Business.Helper;
using System.ComponentModel;
using Newtonsoft.Json;

namespace Mediator.Ex.Sayah.GetNumberOfAccounts.Models
{
    public class InputRequest
    {
        [Description("نوع متقاضی")]
        [JsonProperty(Required = Required.Always)]
        public int CustomerType { get; set; }
        
        [Description("کد/شناسه ملی")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string NationalOrLegalId { get; set; }

    }
}
