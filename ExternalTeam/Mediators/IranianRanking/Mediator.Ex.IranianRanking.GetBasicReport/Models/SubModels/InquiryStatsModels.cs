namespace Mediator.Ex.IranianRanking.GetBasicReport.Models.SubModels
{
    public class InquiryStatsResponse
    {
        public string OrganizationType { get; set; }

        public long? LastMonthInquiryCount { get; set; }

        public long? LastYearInquiryCount { get; set; }

        public long? PersonNegativeStatusCount { get; set; }

        public long? ContractNegativeStatusCount { get; set; }
    }

    public class InquiryStatsResult
    {
        public string OrganizationType { get; set; }

        public long? LastMonthInquiryCount { get; set; }

        public long? LastYearInquiryCount { get; set; }

        public long? PersonNegativeStatusCount { get; set; }

        public long? ContractNegativeStatusCount { get; set; }

        public static InquiryStatsResult Create(InquiryStatsResponse inquiryStats)
        {
            if (inquiryStats == null) return null;

            return new InquiryStatsResult
            {
                ContractNegativeStatusCount = inquiryStats.ContractNegativeStatusCount,
                OrganizationType = inquiryStats.OrganizationType,
                LastMonthInquiryCount = inquiryStats.LastMonthInquiryCount,
                LastYearInquiryCount = inquiryStats.LastYearInquiryCount,
                PersonNegativeStatusCount = inquiryStats.PersonNegativeStatusCount
            };
        }
    }
}
