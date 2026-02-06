using System.Linq;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Ex.IranianRanking.GetAdvanceReport.Models.SubModels
{
    #region Response

    public class AdvanceInquiryViewModelResponse
    {
        [JsonProperty("personInformation")]
        public PersonInformationResponse PersonInformation { get; set; }

        [JsonProperty("inquiryStats")]
        public List<InquiryStatsResponse> InquiryStats { get; set; }

        [JsonProperty("personRoles")]
        public List<PersonRoleResponse> PersonRoles { get; set; }

        [JsonProperty("summaryInformationRelatedToContracts")]
        public List<SummaryInformationRelatedToContractResponse> SummaryInformationRelatedToContracts { get; set; }

        [JsonProperty("summaryInformationRelatedToContractsWithRoleType")]
        public List<ContractsWithRoleTypeResponse> SummaryInformationRelatedToContractsWithRoleType { get; set; }
        
        [JsonProperty("summaryInformationRelatedToContractsSumWithRoleType")]
        public List<ContractSumWithRoleTypeResponse> SummaryInformationRelatedToContractsSumWithRoleType { get; set; }

        [JsonProperty("summaryInformationRelatedToContractsSum")]
        public List<SummaryInformationRelatedToContractsSumResponse> SummaryInformationRelatedToContractsSum { get; set; }

        [JsonProperty("directContracts")]
        public List<ContractResponse> DirectContracts { get; set; }

        [JsonProperty("indirectContracts")]
        public List<ContractResponse> IndirectContracts { get; set; }

        [JsonProperty("contractNegativeStatus")]
        public List<ContractNegativeStatusResponse> ContractNegativeStatus { get; set; }

        [JsonProperty("personNegativeStatus")]
        public List<PersonNegativeStatusResponse> PersonNegativeStatus { get; set; }

        [JsonProperty("inquiryCreatedDate")]
        public string InquiryCreatedDate { get; set; }

        [JsonProperty("reportUniqueId")]
        public string ReportUniqueId { get; set; }
    }

    #endregion

    #region Result

    public abstract class AdvanceInquiryViewModelResult
    {
        public List<InquiryStatsResult> InquiryStats { get; set; }

        public List<PersonRoleResult> PersonRoles { get; set; }

        public List<SummaryInformationRelatedToContractResult> SummaryInformationRelatedToContracts { get; set; }

        public List<SummaryInformationRelatedToContractsSumResult> SummaryInformationRelatedToContractsSum { get; set; }

        public List<ContractsWithRoleTypeResult> SummaryInformationRelatedToContractsWithRoleType { get; set; }

        public List<ContractSumWithRoleTypeResult> SummaryInformationRelatedToContractsSumWithRoleType { get; set; }

        public List<DirectContractResult> DirectContracts { get; set; }

        public List<IndirectContractResult> IndirectContracts { get; set; }

        public List<ContractNegativeStatusResult> ContractNegativeStatus { get; set; }

        public List<PersonNegativeStatusResult> PersonNegativeStatus { get; set; }

        public string InquiryCreatedDate { get; set; }

        public string ReportUniqueId { get; set; }
    }

    public class RealPersonAdvanceInquiryViewModelResult : AdvanceInquiryViewModelResult
    {
        public RealPersonInformationResult PersonInformation { get; set; }

        public static RealPersonAdvanceInquiryViewModelResult Set(AdvanceInquiryViewModelResponse response)
        {
            if (response is null)
                return null;

            return new RealPersonAdvanceInquiryViewModelResult()
            {
                PersonInformation = RealPersonInformationResult.Set(response.PersonInformation),
                InquiryStats = response.InquiryStats != null && response.InquiryStats.Any() ? response.InquiryStats.Select(InquiryStatsResult.Set).ToList() : null,
                PersonRoles = response.PersonRoles != null && response.PersonRoles.Any() ? response.PersonRoles.Select(PersonRoleResult.Set).ToList() : null,
                SummaryInformationRelatedToContracts = response.SummaryInformationRelatedToContracts != null && response.SummaryInformationRelatedToContracts.Any() ? response.SummaryInformationRelatedToContracts.Select(SummaryInformationRelatedToContractResult.Set).ToList() : null,
                SummaryInformationRelatedToContractsSumWithRoleType = response.SummaryInformationRelatedToContractsSumWithRoleType != null && response.SummaryInformationRelatedToContractsSumWithRoleType.Any() ? response.SummaryInformationRelatedToContractsSumWithRoleType.Select(ContractSumWithRoleTypeResult.Set).ToList(): null,
                SummaryInformationRelatedToContractsWithRoleType= response.SummaryInformationRelatedToContractsWithRoleType != null && response.SummaryInformationRelatedToContractsWithRoleType.Any() ? response.SummaryInformationRelatedToContractsWithRoleType.Select(ContractsWithRoleTypeResult.Set).ToList() : null,
                SummaryInformationRelatedToContractsSum = response.SummaryInformationRelatedToContractsSum != null && response.SummaryInformationRelatedToContractsSum.Any() ? response.SummaryInformationRelatedToContractsSum.Select(SummaryInformationRelatedToContractsSumResult.Set).ToList() : null,
                DirectContracts = response.DirectContracts != null && response.DirectContracts.Any() ? response.DirectContracts.Select(DirectContractResult.Set).ToList() : null,
                IndirectContracts = response.IndirectContracts != null && response.IndirectContracts.Any() ? response.IndirectContracts.Select(IndirectContractResult.Set).ToList() : null,
                ContractNegativeStatus = response.ContractNegativeStatus != null && response.ContractNegativeStatus.Any() ? response.ContractNegativeStatus.Select(ContractNegativeStatusResult.Set).ToList() : null,
                PersonNegativeStatus = response.PersonNegativeStatus != null && response.PersonNegativeStatus.Any() ? response.PersonNegativeStatus.Select(PersonNegativeStatusResult.Set).ToList() : null,
                InquiryCreatedDate = response.InquiryCreatedDate,
                ReportUniqueId = response.ReportUniqueId,
            };
        }
    }

    public class LegalPersonAdvanceInquiryViewModelResult : AdvanceInquiryViewModelResult
    {
        public LegalPersonInformationResult PersonInformation { get; set; }

        public static LegalPersonAdvanceInquiryViewModelResult Set(AdvanceInquiryViewModelResponse response)
        {
            if (response is null)
                return null;

            return new LegalPersonAdvanceInquiryViewModelResult()
            {
                PersonInformation = LegalPersonInformationResult.Set(response.PersonInformation),
                InquiryStats = response.InquiryStats != null && response.InquiryStats.Any() ? response.InquiryStats.Select(InquiryStatsResult.Set).ToList() : null,
                PersonRoles = response.PersonRoles != null && response.PersonRoles.Any() ? response.PersonRoles.Select(PersonRoleResult.Set).ToList() : null,
                SummaryInformationRelatedToContracts = response.SummaryInformationRelatedToContracts != null && response.SummaryInformationRelatedToContracts.Any() ? response.SummaryInformationRelatedToContracts.Select(SummaryInformationRelatedToContractResult.Set).ToList() : null,
                SummaryInformationRelatedToContractsSum = response.SummaryInformationRelatedToContractsSum != null && response.SummaryInformationRelatedToContractsSum.Any() ? response.SummaryInformationRelatedToContractsSum.Select(SummaryInformationRelatedToContractsSumResult.Set).ToList() : null,
                SummaryInformationRelatedToContractsSumWithRoleType = response.SummaryInformationRelatedToContractsSumWithRoleType != null && response.SummaryInformationRelatedToContractsSumWithRoleType.Any() ? response.SummaryInformationRelatedToContractsSumWithRoleType.Select(ContractSumWithRoleTypeResult.Set).ToList() : null,
                SummaryInformationRelatedToContractsWithRoleType = response.SummaryInformationRelatedToContractsWithRoleType != null && response.SummaryInformationRelatedToContractsWithRoleType.Any() ? response.SummaryInformationRelatedToContractsWithRoleType.Select(ContractsWithRoleTypeResult.Set).ToList() : null,
                DirectContracts = response.DirectContracts != null && response.DirectContracts.Any() ? response.DirectContracts.Select(DirectContractResult.Set).ToList() : null,
                IndirectContracts = response.IndirectContracts != null && response.IndirectContracts.Any() ? response.IndirectContracts.Select(IndirectContractResult.Set).ToList() : null,
                ContractNegativeStatus = response.ContractNegativeStatus != null && response.ContractNegativeStatus.Any() ? response.ContractNegativeStatus.Select(ContractNegativeStatusResult.Set).ToList() : null,
                PersonNegativeStatus = response.PersonNegativeStatus != null && response.PersonNegativeStatus.Any() ? response.PersonNegativeStatus.Select(PersonNegativeStatusResult.Set).ToList() : null,
                InquiryCreatedDate = response.InquiryCreatedDate,
                ReportUniqueId = response.ReportUniqueId,
            };
        }
    }

    #endregion    
}
