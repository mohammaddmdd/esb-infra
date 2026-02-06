using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Core.InquiryCustomerLevel
{
    public class ResponseModel
    {
        [JsonProperty("customerNumber")]
        public long CustomerNumber { get; set; }

        [JsonProperty("customerLevel")]
        public int CustomerLevel { get; set; }
    }
}
