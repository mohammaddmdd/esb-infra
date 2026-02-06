using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;

namespace Mediator.Ex.IranianRanking.GetStandardReport.Models.SubModels
{
    #region Response
    public class StandardInquiryViewModelResponse
    {
        [JsonProperty("personInformation")]
        public PersonInformationResponse PersonInformation { get; set; }

        [JsonProperty("inquiryStats")]
        public List<InquiryStatsResponse> InquiryStats { get; set; }

        [JsonProperty("personRoles")]
        public List<PersonRoleResponse> PersonRoles { get; set; }

        [JsonProperty("summaryInformationRelatedToContracts")]
        public List<SummaryInformationRelatedToContractResponse> SummaryInformationRelatedToContracts { get; set; }

        [JsonProperty("summaryInformationRelatedToContractsSum")]
        public List<ContractsSumResponse> SummaryInformationRelatedToContractsSum { get; set; }

        [JsonProperty("summaryInformationRelatedToContractsWithRoleType")]
        public List<ContractsWithRoleTypeResponse> SummaryInformationRelatedToContractsWithRoleType { get; set; }
        
        [JsonProperty("summaryInformationRelatedToContractsSumWithRoleType")]
        public List<ContractsSumWithRoleTypeResponse> SummaryInformationRelatedToContractsSumWithRoleType { get; set; }

        [JsonProperty("directContracts")]
        public List<ContractResponse> DirectContracts { get; set; }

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

    public abstract class StandardInquiryViewModelResult
    {
        public List<InquiryStatsResult> InquiryStats { get; set; }
        public List<PersonRoleResult> PersonRoles { get; set; }
        public List<SummaryInformationRelatedToContractResult> SummaryInformationRelatedToContracts { get; set; }
        public List<ContractsSumResult> SummaryInformationRelatedToContractsSum { get; set; }
        public List<ContractsWithRoleTypeResult> SummaryInformationRelatedToContractsWithRoleType { get; set; }
        public List<ContractsSumWithRoleTypeResult> SummaryInformationRelatedToContractsSumWithRoleType { get; set; }
        public List<ContractResult> DirectContracts { get; set; }
        public List<ContractNegativeStatusResult> ContractNegativeStatus { get; set; }
        public List<PersonNegativeStatusResult> PersonNegativeStatus { get; set; }
        public string InquiryCreatedDate { get; set; }
        public string ReportUniqueId { get; set; }
    }

    public class RealPersonStandardInquiryViewModelResult : StandardInquiryViewModelResult
    {
        public RealPersonInformationResult PersonInformation { get; set; }

        public static RealPersonStandardInquiryViewModelResult Set(StandardInquiryViewModelResponse response)
        {
            if (response is null)
                return null;

            return new RealPersonStandardInquiryViewModelResult()
            {
                ContractNegativeStatus = response.ContractNegativeStatus != null && response.ContractNegativeStatus.Any() ? response.ContractNegativeStatus.Select(ContractNegativeStatusResult.Set).ToList() : null,
                DirectContracts = response.DirectContracts != null && response.DirectContracts.Any() ? response.DirectContracts.Select(ContractResult.Set).ToList() : null,
                InquiryCreatedDate = response.InquiryCreatedDate,
                InquiryStats = response.InquiryStats != null && response.InquiryStats.Any() ? response.InquiryStats.Select(InquiryStatsResult.Set).ToList() : null,
                PersonNegativeStatus = response.PersonNegativeStatus != null && response.PersonNegativeStatus.Any() ? response.PersonNegativeStatus.Select(PersonNegativeStatusResult.Set).ToList() : null,
                PersonRoles = response.PersonRoles != null && response.PersonRoles.Any() ? response.PersonRoles.Select(PersonRoleResult.Set).ToList() : null,
                ReportUniqueId = response.ReportUniqueId,
                SummaryInformationRelatedToContracts = response.SummaryInformationRelatedToContracts != null && response.SummaryInformationRelatedToContracts.Any() ? response.SummaryInformationRelatedToContracts.Select(SummaryInformationRelatedToContractResult.Set).ToList() : null,
                SummaryInformationRelatedToContractsSum = response.SummaryInformationRelatedToContractsSum != null && response.SummaryInformationRelatedToContractsSum.Any() ? response.SummaryInformationRelatedToContractsSum.Select(ContractsSumResult.Set).ToList() : null,
                PersonInformation = RealPersonInformationResult.Set(response.PersonInformation),
                SummaryInformationRelatedToContractsSumWithRoleType = response.SummaryInformationRelatedToContractsSumWithRoleType != null && response.SummaryInformationRelatedToContractsSumWithRoleType.Any() ? response.SummaryInformationRelatedToContractsSumWithRoleType.Select(ContractsSumWithRoleTypeResult.Set).ToList() : null,
                SummaryInformationRelatedToContractsWithRoleType = response.SummaryInformationRelatedToContractsWithRoleType != null && response.SummaryInformationRelatedToContractsWithRoleType.Any() ? response.SummaryInformationRelatedToContractsWithRoleType.Select(ContractsWithRoleTypeResult.Set).ToList() : null
            };
        }
    }

    public class LegalPersonStandardInquiryViewModelResult : StandardInquiryViewModelResult
    {
        public LegalPersonInformationResult PersonInformation { get; set; }

        public static LegalPersonStandardInquiryViewModelResult Set(StandardInquiryViewModelResponse response)
        {
            if (response is null)
                return null;

            return new LegalPersonStandardInquiryViewModelResult()
            {
                ContractNegativeStatus = response.ContractNegativeStatus != null && response.ContractNegativeStatus.Any() ? response.ContractNegativeStatus.Select(ContractNegativeStatusResult.Set).ToList() : null,
                DirectContracts = response.DirectContracts != null && response.DirectContracts.Any() ? response.DirectContracts.Select(ContractResult.Set).ToList() : null,
                InquiryCreatedDate = response.InquiryCreatedDate,
                InquiryStats = response.InquiryStats != null && response.InquiryStats.Any() ? response.InquiryStats.Select(InquiryStatsResult.Set).ToList() : null,
                PersonNegativeStatus = response.PersonNegativeStatus != null && response.PersonNegativeStatus.Any() ? response.PersonNegativeStatus.Select(PersonNegativeStatusResult.Set).ToList() : null,
                PersonRoles = response.PersonRoles != null && response.PersonRoles.Any() ? response.PersonRoles.Select(PersonRoleResult.Set).ToList() : null,
                ReportUniqueId = response.ReportUniqueId,
                SummaryInformationRelatedToContracts = response.SummaryInformationRelatedToContracts != null && response.SummaryInformationRelatedToContracts.Any() ? response.SummaryInformationRelatedToContracts.Select(SummaryInformationRelatedToContractResult.Set).ToList() : null,
                SummaryInformationRelatedToContractsSum = response.SummaryInformationRelatedToContractsSum != null && response.SummaryInformationRelatedToContractsSum.Any() ? response.SummaryInformationRelatedToContractsSum.Select(ContractsSumResult.Set).ToList() : null,
                PersonInformation = LegalPersonInformationResult.Set(response.PersonInformation),
                SummaryInformationRelatedToContractsSumWithRoleType = response.SummaryInformationRelatedToContractsSumWithRoleType != null && response.SummaryInformationRelatedToContractsSumWithRoleType.Any() ? response.SummaryInformationRelatedToContractsSumWithRoleType.Select(ContractsSumWithRoleTypeResult.Set).ToList() : null,
                SummaryInformationRelatedToContractsWithRoleType = response.SummaryInformationRelatedToContractsWithRoleType != null && response.SummaryInformationRelatedToContractsWithRoleType.Any() ? response.SummaryInformationRelatedToContractsWithRoleType.Select(ContractsWithRoleTypeResult.Set).ToList() : null
            };
        }
    }

    #endregion
}
