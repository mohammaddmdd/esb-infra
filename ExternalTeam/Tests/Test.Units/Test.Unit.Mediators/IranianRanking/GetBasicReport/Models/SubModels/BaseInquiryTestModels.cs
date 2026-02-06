using System.Linq;
using System.Collections.Generic;

namespace Test.Unit.Mediators.IranianRanking.GetBasicReport.Models.SubModels
{
    #region RESPONSE

    public class BaseInquiryResponseTest
    {
        public List<InquiryStatsResponseTest> InquiryStats { get; set; }
        public List<PersonRoleResponseTest> PersonRoles { get; set; }
        public List<SummaryInformationRelatedToContractResponseTest> SummaryInformationRelatedToContracts { get; set; }
        public List<SummaryInformationRelatedToContractsSumResponseTest> SummaryInformationRelatedToContractsSum { get; set; }
        public string InquiryCreatedDate { get; set; }
        public string ReportUniqueId { get; set; }
        public PersonInformationResponseTest PersonInformation { get; set; }
    }

    #endregion
    #region RESULT
    public class BaseInquiryResultTest
    {
        public List<InquiryStatsResultTest> InquiryStats { get; set; }
        public List<PersonRoleResultTest> PersonRoles { get; set; }
        public List<SummaryInformationRelatedToContractResultTest> SummaryInformationRelatedToContracts { get; set; }
        public List<SummaryInformationRelatedToContractsSumResultTest> SummaryInformationRelatedToContractsSum { get; set; }
        public string InquiryCreatedDate { get; set; }
        public string ReportUniqueId { get; set; }


        #region METHODS


        public static List<SummaryInformationRelatedToContractResultTest> GetSummaryInformation(List<SummaryInformationRelatedToContractResponseTest> data)
        {
            var contracts = new List<SummaryInformationRelatedToContractResultTest>();
            if (data != null && data.Any())
            {
                data.ForEach(x =>
                {
                    contracts.Add(SummaryInformationRelatedToContractResultTest.Create(x));
                }
               );
            }
            else
                contracts = null;

            return contracts;
        }
        public static List<SummaryInformationRelatedToContractsSumResultTest> GetSummaryInformationSum(List<SummaryInformationRelatedToContractsSumResponseTest> data)
        {
            var sumList = new List<SummaryInformationRelatedToContractsSumResultTest>();
            if (data != null && data.Any())
            {
                data.ForEach(x =>
                {
                    sumList.Add(SummaryInformationRelatedToContractsSumResultTest.Create(x));
                }
               );
            }
            else
                sumList = null;

            return sumList;
        }

        public static List<PersonRoleResultTest> GetPersonRoleResult(List<PersonRoleResponseTest> roles)
        {
            var personRoles = new List<PersonRoleResultTest>();
            if (roles != null && roles.Any())
            {
                roles.ForEach(x =>
                {
                    personRoles.Add(PersonRoleResultTest.Create(x));
                }
               );
            }
            else
                personRoles = null;

            return personRoles;
        }

        public static List<InquiryStatsResultTest> GetInquiryStatsResult(List<InquiryStatsResponseTest> inquiryStats)
        {
            var inquiryStates = new List<InquiryStatsResultTest>();
            if (inquiryStats != null && inquiryStats.Any())
            {
                inquiryStats.ForEach(x =>
                {
                    inquiryStates.Add(InquiryStatsResultTest.Create(x));
                }
               );
            }
            else
                inquiryStates = null;
            return inquiryStates;
        }
        #endregion

    }
    public class BaseInquiryResultRealPersonTest : BaseInquiryResultTest
    {
        public PersonInformationResultRealPersonTest PersonInformation { get; set; }
        public static BaseInquiryResultRealPersonTest Create(BaseInquiryResponseTest baseInquiryResponse)
        {
            if (baseInquiryResponse == null)
                return null;

            var personRoles = GetPersonRoleResult(baseInquiryResponse.PersonRoles);
            var inquiryStates = GetInquiryStatsResult(baseInquiryResponse.InquiryStats);
            var summaryInformationSum = GetSummaryInformationSum(baseInquiryResponse.SummaryInformationRelatedToContractsSum);
            var summaryInformationRelatedToContracts = GetSummaryInformation(baseInquiryResponse.SummaryInformationRelatedToContracts);

            return new BaseInquiryResultRealPersonTest
            {
                InquiryCreatedDate = baseInquiryResponse.InquiryCreatedDate,
                ReportUniqueId = baseInquiryResponse.ReportUniqueId,
                InquiryStats = inquiryStates,
                PersonInformation = PersonInformationResultRealPersonTest.Create(baseInquiryResponse.PersonInformation),
                PersonRoles = personRoles,
                SummaryInformationRelatedToContracts = summaryInformationRelatedToContracts,
                SummaryInformationRelatedToContractsSum = summaryInformationSum
            };
        }

    }


    public class BaseInquiryResultLegalPersonTest : BaseInquiryResultTest
    {
        public PersonInformationResultLegalPersonTest PersonInformation { get; set; }
        public static BaseInquiryResultLegalPersonTest Create(BaseInquiryResponseTest baseInquiryResponse)
        {
            if (baseInquiryResponse == null)
                return null;

            var personRoles = GetPersonRoleResult(baseInquiryResponse.PersonRoles);
            var inquiryStates = GetInquiryStatsResult(baseInquiryResponse.InquiryStats);
            var summaryInformationSum = GetSummaryInformationSum(baseInquiryResponse.SummaryInformationRelatedToContractsSum);
            var summaryInformationRelatedToContracts = GetSummaryInformation(baseInquiryResponse.SummaryInformationRelatedToContracts);

            return new BaseInquiryResultLegalPersonTest
            {
                InquiryCreatedDate = baseInquiryResponse.InquiryCreatedDate,
                ReportUniqueId = baseInquiryResponse.ReportUniqueId,
                InquiryStats = inquiryStates,
                PersonInformation = PersonInformationResultLegalPersonTest.Create(baseInquiryResponse.PersonInformation),
                PersonRoles = personRoles,
                SummaryInformationRelatedToContracts = summaryInformationRelatedToContracts,
                SummaryInformationRelatedToContractsSum = summaryInformationSum
            };
        }

    }


    #endregion

}
