using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Ex.Chakad.InquiryChequeInfo.Models.SubModels
{
    public class ChainResponse
    {
        [JsonProperty("customers")]
        public List<CustomerResponse> Customers { get; set; }

        [JsonProperty("roleType")]
        public int? RoleType { get; set; }
    }

    public class ChainResult
    {        
        public List<CustomerResult> Customers { get; set; }
     
        public int? RoleType { get; set; }

        public static ChainResult Set(ChainResponse chainResponse)
        {
            if(chainResponse == null) return null;

            return new ChainResult
            {
                RoleType = chainResponse.RoleType,
                Customers = chainResponse.Customers.Select(CustomerResult.Set).ToList()
            };
        }
    }
}
