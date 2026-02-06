using Newtonsoft.Json;

namespace Mediator.Ex.IranianRanking.ContractAndPersonStats.Models.SubModels
{
    public class ContractAndPersonStateResponse
    {
        [JsonProperty("organizationName")]
        public string OrganizationName { get; set; }

        [JsonProperty("realPersonContractsCount")]
        public long? RealPersonContractsCount { get; set; }

        [JsonProperty("legalPersonContractsCount")]
        public long? LegalPersonContractsCount { get; set; }

        [JsonProperty("inProgressContractsCount")]
        public long? InProgressContractsCount { get; set; }

        [JsonProperty("terminatedContractsCount")]
        public long? TerminatedContractsCount { get; set; }
    }

    public class ContractAndPersonStateResult
    {
        public string OrganizationName { get; set; }

        public long? RealPersonContractsCount { get; set; }

        public long? LegalPersonContractsCount { get; set; }

        public long? InProgressContractsCount { get; set; }

        public long? TerminatedContractsCount { get; set; }

        public static ContractAndPersonStateResult Set(ContractAndPersonStateResponse response)
        {
            if (response is null) return null;

            return new ContractAndPersonStateResult
            {
                InProgressContractsCount = response.InProgressContractsCount,
                LegalPersonContractsCount = response.LegalPersonContractsCount,
                OrganizationName = response.OrganizationName,
                RealPersonContractsCount = response.RealPersonContractsCount,
                TerminatedContractsCount = response.TerminatedContractsCount,
            };
        }
    }
}
