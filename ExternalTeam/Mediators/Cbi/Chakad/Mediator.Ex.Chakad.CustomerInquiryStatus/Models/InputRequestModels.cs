using Mediator.Ex.Chakad.CustomerInquiryStatus.Models.SubModels;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Ex.Chakad.CustomerInquiryStatus.Models
{
    public class InputRequest
    {
        [JsonProperty(Required = Required.Always)]
        public List<CustomerInputRequest> Customers { get; set; }
    }
}
