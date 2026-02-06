using Mediator.Ex.Chakad.CustomerInquiryStatus.Models.SubModels;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Ex.Chakad.CustomerInquiryStatus.Models
{
    public class OutputRequest
    {
        [JsonProperty("customers")]
        public List<CustomerOutputRequest> Customers { get; set; }
        
        internal static OutputRequest Create(InputRequest inputRequest)
        {
            if (inputRequest == null) return null;

            return new OutputRequest()
            {
                Customers = inputRequest.Customers.Select(CustomerOutputRequest.Set).ToList()              
            };
        }
    }
}
