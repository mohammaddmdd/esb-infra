using System.Linq;
using System.Collections.Generic;

namespace Mediator.Ex.IranianRanking.GetBasicReport.Models.SubModels
{
    #region RESPONSE

    public class BaseInquiryResponse
    {
        public List<InquiryStatsResponse> InquiryStats { get; set; }

        public List<PersonRoleResponse> PersonRoles { get; set; }

        public List<ContractResponse> SummaryInformationRelatedToContracts { get; set; }

        public List<ContractsSumResponse> SummaryInformationRelatedToContractsSum { get; set; }

        public List<ContractWithRoleTypeResponse> SummaryInformationRelatedToContractsWithRoleType { get; set; }

        public List<ContractsSumWithRoleTypeResponse> SummaryInformationRelatedToContractsSumWithRoleType { get; set; }

        public string InquiryCreatedDate { get; set; }

        public string ReportUniqueId { get; set; }

        public PersonInformationResponse PersonInformation { get; set; }
    }

    #endregion
    #region RESULT

    public class BaseInquiryResult
    {
        public List<InquiryStatsResult> InquiryStats { get; set; }

        public List<PersonRoleResult> PersonRoles { get; set; }

        public List<ContractResult> SummaryInformationRelatedToContracts { get; set; }

        public List<ContractsSumResult> SummaryInformationRelatedToContractsSum { get; set; }

        public List<ContractWithRoleTypeResult> SummaryInformationRelatedToContractsWithRoleType { get; set; }

        public List<ContractsSumWithRoleTypeResult> SummaryInformationRelatedToContractsSumWithRoleType { get; set; }

        public string InquiryCreatedDate { get; set; }

        public string ReportUniqueId { get; set; }       

        #region METHODS

        public static List<ContractResult> GetSummaryInformation(List<ContractResponse> data)
        {
            var contracts = new List<ContractResult>();
            if (data != null && data.Any())
            {
                data.ForEach(x =>
                {
                    contracts.Add(ContractResult.Create(x));
                }
               );
            }
            else
                contracts = null;

            return contracts;
        }

        public static List<ContractsSumResult> GetSummaryInformationSum(List<ContractsSumResponse> data)
        {
            var sumList = new List<ContractsSumResult>();
            if (data != null && data.Any())
            {
                data.ForEach(x =>
                {
                    sumList.Add(ContractsSumResult.Create(x));
                }
               );
            }
            else
                sumList = null;

            return sumList;
        }

        public static List<PersonRoleResult> GetPersonRoleResult(List<PersonRoleResponse> roles)
        {
            var personRoles = new List<PersonRoleResult>();
            if (roles != null && roles.Any())
            {
                roles.ForEach(x =>
                {
                    personRoles.Add(PersonRoleResult.Create(x));
                }
               );
            }
            else
                personRoles = null;

            return personRoles;
        }

        public static List<InquiryStatsResult> GetInquiryStatsResult(List<InquiryStatsResponse> inquiryStats)
        {
            var inquiryStates = new List<InquiryStatsResult>();
            if (inquiryStats != null && inquiryStats.Any())
            {
                inquiryStats.ForEach(x =>
                {
                    inquiryStates.Add(InquiryStatsResult.Create(x));
                }
               );
            }
            else
                inquiryStates = null;
            return inquiryStates;
        }
        
        public static List<ContractWithRoleTypeResult> GetContractWithRoleType(List<ContractWithRoleTypeResponse> contractWithRoleType)
        {
            var contractWithRoleTypes = new List<ContractWithRoleTypeResult>();
            if (contractWithRoleType != null && contractWithRoleType.Any())
            {
                contractWithRoleType.ForEach(x =>
                {
                    contractWithRoleTypes.Add(ContractWithRoleTypeResult.Create(x));
                }
               );
            }
            else
                contractWithRoleTypes = null;
            return contractWithRoleTypes;
        }

        public static List<ContractsSumWithRoleTypeResult> GetContractSumWithRoleType(List<ContractsSumWithRoleTypeResponse> contractSumWithRoleType)
        {
            var contractSumWithRoleTypes = new List<ContractsSumWithRoleTypeResult>();
            if (contractSumWithRoleType != null && contractSumWithRoleType.Any())
            {
                contractSumWithRoleType.ForEach(x =>
                {
                    contractSumWithRoleTypes.Add(ContractsSumWithRoleTypeResult.Create(x));
                }
               );
            }
            else
                contractSumWithRoleTypes = null;
            return contractSumWithRoleTypes;
        }

        #endregion
    }
    public class BaseInquiryResultRealPerson: BaseInquiryResult
    {
        public PersonInformationResultRealPerson PersonInformation { get; set; }

        public static BaseInquiryResultRealPerson Create(BaseInquiryResponse baseInquiryResponse)
        {
            if (baseInquiryResponse == null)
                return null;

            var personRoles = GetPersonRoleResult(baseInquiryResponse.PersonRoles);
            var inquiryStates = GetInquiryStatsResult(baseInquiryResponse.InquiryStats);
            var summaryInformationSum = GetSummaryInformationSum(baseInquiryResponse.SummaryInformationRelatedToContractsSum);
            var summaryInformationRelatedToContracts = GetSummaryInformation(baseInquiryResponse.SummaryInformationRelatedToContracts);
            var summaryInformationRelatedToContractWithRoleType = GetContractWithRoleType(baseInquiryResponse.SummaryInformationRelatedToContractsWithRoleType);
            var summaryInformationRelatedToContractsSumWithRoleType = GetContractSumWithRoleType(baseInquiryResponse.SummaryInformationRelatedToContractsSumWithRoleType);

            return new BaseInquiryResultRealPerson
            {
                InquiryCreatedDate = baseInquiryResponse.InquiryCreatedDate,
                ReportUniqueId = baseInquiryResponse.ReportUniqueId,
                InquiryStats = inquiryStates,
                PersonInformation = PersonInformationResultRealPerson.Create(baseInquiryResponse.PersonInformation),
                PersonRoles = personRoles,
                SummaryInformationRelatedToContracts = summaryInformationRelatedToContracts,
                SummaryInformationRelatedToContractsSum = summaryInformationSum,
                SummaryInformationRelatedToContractsWithRoleType = summaryInformationRelatedToContractWithRoleType,
                SummaryInformationRelatedToContractsSumWithRoleType = summaryInformationRelatedToContractsSumWithRoleType
            };
        }

    }

    public class BaseInquiryResultLegalPerson : BaseInquiryResult
    {
        public PersonInformationResultLegalPerson PersonInformation { get; set; }

        public static BaseInquiryResultLegalPerson Create(BaseInquiryResponse baseInquiryResponse)
        {
            if (baseInquiryResponse == null)
                return null;

            var personRoles = GetPersonRoleResult(baseInquiryResponse.PersonRoles);
            var inquiryStates = GetInquiryStatsResult(baseInquiryResponse.InquiryStats);
            var summaryInformationSum = GetSummaryInformationSum(baseInquiryResponse.SummaryInformationRelatedToContractsSum);
            var summaryInformationRelatedToContracts = GetSummaryInformation(baseInquiryResponse.SummaryInformationRelatedToContracts);
            var summaryInformationRelatedToContractWithRoleType = GetContractWithRoleType(baseInquiryResponse.SummaryInformationRelatedToContractsWithRoleType);
            var summaryInformationRelatedToContractsSumWithRoleType = GetContractSumWithRoleType(baseInquiryResponse.SummaryInformationRelatedToContractsSumWithRoleType);

            return new BaseInquiryResultLegalPerson
            {
                InquiryCreatedDate = baseInquiryResponse.InquiryCreatedDate,
                ReportUniqueId = baseInquiryResponse.ReportUniqueId,
                InquiryStats = inquiryStates,
                PersonInformation = PersonInformationResultLegalPerson.Create(baseInquiryResponse.PersonInformation),
                PersonRoles = personRoles,
                SummaryInformationRelatedToContracts = summaryInformationRelatedToContracts,
                SummaryInformationRelatedToContractsSum = summaryInformationSum,
                SummaryInformationRelatedToContractsWithRoleType = summaryInformationRelatedToContractWithRoleType,
                SummaryInformationRelatedToContractsSumWithRoleType = summaryInformationRelatedToContractsSumWithRoleType
            };
        }

    }

    #endregion
}
