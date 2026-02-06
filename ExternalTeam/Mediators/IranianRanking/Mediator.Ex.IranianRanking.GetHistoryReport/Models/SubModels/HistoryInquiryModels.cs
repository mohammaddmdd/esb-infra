using System.Linq;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Ex.IranianRanking.GetHistoryReport.Models.SubModels
{    
    #region Response

    public class HistoryInquiryViewModel
    {
        [JsonProperty("personInformation")]
        public PersonInformationResponse PersonInformation { get; set; }

        [JsonProperty("inquiryStats")]
        public List<InquiryStatsResponse> InquiryStats { get; set; }

        [JsonProperty("histories")]
        public List<HistoryResponse> Histories { get; set; }

        [JsonProperty("personNegativeStatus")]
        public List<PersonNegativeStatusResponse> PersonNegativeStatus { get; set; }
              
        [JsonProperty("inquiryCreatedDate")]
        public string InquiryCreatedDate { get; set; }

        [JsonProperty("reportUniqueId")]
        public string ReportUniqueId { get; set; }
    }

    #endregion

    #region Result
    
    public class HistoryInquiryResult
    {
        public List<InquiryStatsResult> InquiryStats { get; set; }

        public List<HistoryResult> Histories { get; set; }
        
        public List<PersonNegativeStatusResult> PersonNegativeStatus { get; set; }                

        public string InquiryCreatedDate { get; set; }

        public string ReportUniqueId { get; set; }
    }

    public class RealHistoryInquiryResult : HistoryInquiryResult
    {
        public RealPersonInformationResult PersonInformation { get; set; }

        public static RealHistoryInquiryResult Set(HistoryInquiryViewModel scoreReport)
        {
            if (scoreReport is null) return null;

            return new RealHistoryInquiryResult
            {
                PersonInformation = RealPersonInformationResult.Set(scoreReport.PersonInformation),
                InquiryStats = scoreReport.InquiryStats != null && scoreReport.InquiryStats.Any() ? scoreReport.InquiryStats.Select(InquiryStatsResult.Set).ToList() : null,
                Histories = scoreReport.Histories != null && scoreReport.Histories.Any() ? scoreReport.Histories.Select(HistoryResult.Set).ToList() : null,
                PersonNegativeStatus = scoreReport.PersonNegativeStatus != null && scoreReport.PersonNegativeStatus.Any() ? scoreReport.PersonNegativeStatus.Select(PersonNegativeStatusResult.Set).ToList() : null,
                InquiryCreatedDate = scoreReport.InquiryCreatedDate,
                ReportUniqueId = scoreReport.ReportUniqueId,               
            };
        }
    }

    public class LegalHistoryInquiryResult : HistoryInquiryResult
    {
        public LegalPersonInformationResult PersonInformation { get; set; }

        public static LegalHistoryInquiryResult Set(HistoryInquiryViewModel scoreReport)
        {
            if (scoreReport is null) return null;

            return new LegalHistoryInquiryResult
            {               
                PersonInformation = LegalPersonInformationResult.Set(scoreReport.PersonInformation),                
                InquiryStats = scoreReport.InquiryStats != null && scoreReport.InquiryStats.Any() ? scoreReport.InquiryStats.Select(InquiryStatsResult.Set).ToList() : null,
                Histories = scoreReport.Histories != null && scoreReport.Histories.Any() ? scoreReport.Histories.Select(HistoryResult.Set).ToList() : null,
                PersonNegativeStatus = scoreReport.PersonNegativeStatus != null && scoreReport.PersonNegativeStatus.Any() ? scoreReport.PersonNegativeStatus.Select(PersonNegativeStatusResult.Set).ToList() : null,
                InquiryCreatedDate = scoreReport.InquiryCreatedDate,
                ReportUniqueId = scoreReport.ReportUniqueId,
            };
        }
    }

    #endregion
}
