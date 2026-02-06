using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Ex.Chakad.NonPaymentWarrantInquiry.Models.SubModels
{
    public class ChainResponse
    {
        [JsonProperty("customers")]
        public List<CustomerResponse> CustomersResponse { get; set; }

        [JsonProperty("roleType")]
        public int? RoleType { get; set; }
    }

    public class ChainResult
    {
        public List<CustomerResult> Customers { get; set; }

        public int? RoleType { get; set; }

        public static ChainResult Create(ChainResponse chain)
        {
            if (chain is null)
                return null;

            return new ChainResult
            {
                Customers = chain.CustomersResponse.AnyNotNull() ? chain.CustomersResponse.Select(CustomerResult.Create).ToList() : null,
                RoleType = chain.RoleType,
            };

        }
    }
}
