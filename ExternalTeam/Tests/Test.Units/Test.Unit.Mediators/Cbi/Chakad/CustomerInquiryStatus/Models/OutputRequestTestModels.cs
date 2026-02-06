using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;
using Test.Unit.Mediators.Cbi.Chakad.CustomerInquiryStatus.Models.SubModels;

namespace Test.Unit.Mediators.Cbi.Chakad.CustomerInquiryStatus.Models
{
    public class OutputRequestTest
    {
        [JsonProperty("customers")]
        public List<CustomerOutputRequestTest> Customers { get; set; }

        internal static OutputRequestTest Create(InputRequestTest inputRequest)
        {
            if (inputRequest == null) return null;

            return new OutputRequestTest()
            {
                Customers = inputRequest.Customers.Select(CustomerOutputRequestTest.Set).ToList()
            };
        }
    }
}
