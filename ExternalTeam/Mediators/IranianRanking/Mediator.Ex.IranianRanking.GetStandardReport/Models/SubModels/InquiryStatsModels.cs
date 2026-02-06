using Newtonsoft.Json;

namespace Mediator.Ex.IranianRanking.GetStandardReport.Models.SubModels
{
    #region Response
    public class InquiryStatsResponse
    {
        [JsonProperty("organizationType")]
        public string OrganizationType { get; set; }

        //[JsonProperty("organizationTypeCode")]
        //public string OrganizationTypeCode { get; set; }

        [JsonProperty("lastMonthInquiryCount")]
        public long? LastMonthInquiryCount { get; set; }

        [JsonProperty("lastYearInquiryCount")]
        public long? LastYearInquiryCount { get; set; }

        [JsonProperty("personNegativeStatusCount")]
        public long? PersonNegativeStatusCount { get; set; }

        [JsonProperty("contractNegativeStatusCount")]
        public long? ContractNegativeStatusCount { get; set; }
    }
    #endregion

    #region Result
    public class InquiryStatsResult
    {
        public string OrganizationType { get; set; }
        public long? LastMonthInquiryCount { get; set; }
        public long? LastYearInquiryCount { get; set; }
        public long? PersonNegativeStatusCount { get; set; }
        public long? ContractNegativeStatusCount { get; set; }

        public static InquiryStatsResult Set(InquiryStatsResponse inquiryStatsResponse)
        {
            if (inquiryStatsResponse is null)
                return null;

            return new InquiryStatsResult()
            {
                ContractNegativeStatusCount = inquiryStatsResponse.ContractNegativeStatusCount,
                LastMonthInquiryCount = inquiryStatsResponse.LastMonthInquiryCount,
                LastYearInquiryCount = inquiryStatsResponse.LastYearInquiryCount,
                OrganizationType = inquiryStatsResponse.OrganizationType,
                PersonNegativeStatusCount = inquiryStatsResponse.PersonNegativeStatusCount
            };
        }
    }
    #endregion
}
