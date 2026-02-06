using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Business.Models.AsyncInquiry
{
    public class AsyncInquiryResponseDto
    {
        [JsonProperty("State")]
        public int State { get; set; }
        [JsonProperty("TotalCount")]
        public int TotalCount { get; set; }
        [JsonProperty("InquiryResults")]
        public List<object> InquiryResults { get; set; } = new();
    }

    public class AsyncInquiryResponseEmptyDto
    {

    }
}
