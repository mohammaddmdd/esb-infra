using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Collections.Generic;

namespace Mediator.In.Core.ManageLoanFileGuarantor.Models
{
    public class InputRequest
    {
        public List<string> Guarantor { get; set; }

        public List<int> GuarantorPercent { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string FileNumber { get; set; }
    }
}



