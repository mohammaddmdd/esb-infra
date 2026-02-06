using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Collections.Generic;

namespace Mediator.Core.SearchAssuranceForPod.Models
{
    public class InputRequest
    {
        public string Serial { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(yyyy/MM/dd)")]
        public string MinExpireDate { get; set; }

        public string CustomerNumber { get; set; }

        public List<string> AssuranceTypeCodes { get; set; }
    }
}
