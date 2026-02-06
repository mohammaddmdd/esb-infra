using Mediator.Dgt.Bi.CalculateCustomerScore.Models.ResponseModels;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Dgt.Bi.CalculateCustomerScore.Models
{
    public class Response
    {
        [JsonProperty("Report")]
        public List<ResponseReport> Report { get; set; }
    }
}