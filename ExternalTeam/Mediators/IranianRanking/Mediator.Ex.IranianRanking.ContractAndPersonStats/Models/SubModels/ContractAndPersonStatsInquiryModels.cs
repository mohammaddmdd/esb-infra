using System.Linq;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Ex.IranianRanking.ContractAndPersonStats.Models.SubModels
{
    public class ContractAndPersonStatsInquiryViewModel
    {
        [JsonProperty("contractAndPersonStats")]
        public List<ContractAndPersonStateResponse> ContractAndPersonStats { get; set; }

        [JsonProperty("realPersonContractsCount")]
        public long? RealPersonContractsCount { get; set; }

        [JsonProperty("legalPersonContractsCount")]
        public long? LegalPersonContractsCount { get; set; }

        [JsonProperty("inProgressContractsCount")]
        public long? InProgressContractsCount { get; set; }

        [JsonProperty("terminatedContractsCount")]
        public long? TerminatedContractsCount { get; set; }
    }

    public class ContractAndPersonStatsInquiryResult
    {
        public List<ContractAndPersonStateResult> ContractAndPersonStats { get; set; }

        public long? RealPersonContractsCount { get; set; }

        public long? LegalPersonContractsCount { get; set; }

        public long? InProgressContractsCount { get; set; }

        public long? TerminatedContractsCount { get; set; }

        public static ContractAndPersonStatsInquiryResult Set(ContractAndPersonStatsInquiryViewModel response)
        {
            if (response is null) return null;

            return new ContractAndPersonStatsInquiryResult
            {
                ContractAndPersonStats = response.ContractAndPersonStats != null && response.ContractAndPersonStats.Any() ? response.ContractAndPersonStats.Select(ContractAndPersonStateResult.Set).ToList() : null,
                InProgressContractsCount = response.InProgressContractsCount ,
                LegalPersonContractsCount = response.LegalPersonContractsCount ,
                RealPersonContractsCount = response.RealPersonContractsCount ,
                TerminatedContractsCount = response.TerminatedContractsCount ,
            };
        }
    }
}
