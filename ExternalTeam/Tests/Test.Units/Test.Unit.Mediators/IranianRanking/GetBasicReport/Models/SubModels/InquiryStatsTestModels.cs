namespace Test.Unit.Mediators.IranianRanking.GetBasicReport.Models.SubModels
{
    public class InquiryStatsResponseTest
    {
        public string OrganizationType { get; set; }
        public long? LastMonthInquiryCount { get; set; }
        public long? LastYearInquiryCount { get; set; }
        public long? PersonNegativeStatusCount { get; set; }
        public long? ContractNegativeStatusCount { get; set; }
    }
    public class InquiryStatsResultTest
    {
        public string OrganizationType { get; set; }
        public long? LastMonthInquiryCount { get; set; }
        public long? LastYearInquiryCount { get; set; }
        public long? PersonNegativeStatusCount { get; set; }
        public long? ContractNegativeStatusCount { get; set; }

        public static InquiryStatsResultTest Create(InquiryStatsResponseTest inquiryStats)
        {
            if (inquiryStats == null) return null;
            return new InquiryStatsResultTest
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
