using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;

namespace Test.Unit.Mediators.Cbi.Chakad.InquiryChequeInfo.Models.SubModels
{
    public class ChainResponseTest
    {
        [JsonProperty("customers")]
        public List<CustomerResponseTest> Customers { get; set; }

        [JsonProperty("roleType")]
        public int? RoleType { get; set; }
    }

    public class ChainResultTest
    {
        public List<CustomerResultTest> Customers { get; set; }

        public int? RoleType { get; set; }

        public static ChainResultTest Set(ChainResponseTest chainResponse)
        {
            if (chainResponse == null) return null;

            return new ChainResultTest
            {
                RoleType = chainResponse.RoleType,
                Customers = chainResponse.Customers.Select(CustomerResultTest.Set).ToList()
            };
        }
    }
}
