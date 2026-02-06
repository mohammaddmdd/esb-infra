using System.Linq;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Ex.IranianRanking.GetInquiryStatsReport.Models.SubModels
{
    #region Response

    public class InquiryStatsViewModel
    {
        [JsonProperty("personInformation")]
        public PersonInformationResponse PersonInformation { get; set; }

        [JsonProperty("inquiryStats")]
        public List<InquiryStatsResponse> InquiryStats { get; set; }
               
        [JsonProperty("inquiryCreatedDate")]
        public string InquiryCreatedDate { get; set; }

        [JsonProperty("reportUniqueId")]
        public string ReportUniqueId { get; set; }
    }

    #endregion

    #region Result

    public class InquiryStatsReportResult
    {
        public List<InquiryStatsResult> InquiryStats { get; set; }       

        public string InquiryCreatedDate { get; set; }

        public string ReportUniqueId { get; set; }
    }

    public class RealInquiryStatsReportResult : InquiryStatsReportResult
    {
        public RealPersonInformationResult PersonInformation { get; set; }

        public static RealInquiryStatsReportResult Set(InquiryStatsViewModel scoreReport)
        {
            if (scoreReport is null) return null;

            return new RealInquiryStatsReportResult
            {
                PersonInformation = RealPersonInformationResult.Set(scoreReport.PersonInformation),
                InquiryStats = scoreReport.InquiryStats != null && scoreReport.InquiryStats.Any() ? scoreReport.InquiryStats.Select(InquiryStatsResult.Set).ToList() : null,
                InquiryCreatedDate = scoreReport.InquiryCreatedDate,
                ReportUniqueId = scoreReport.ReportUniqueId,
            };
        }
    }

    public class LegalInquiryStatsReportResult : InquiryStatsReportResult
    {
        public LegalPersonInformationResult PersonInformation { get; set; }

        public static LegalInquiryStatsReportResult Set(InquiryStatsViewModel scoreReport)
        {
            if (scoreReport is null) return null;

            return new LegalInquiryStatsReportResult
            {
                PersonInformation = LegalPersonInformationResult.Set(scoreReport.PersonInformation),
                InquiryStats = scoreReport.InquiryStats != null && scoreReport.InquiryStats.Any() ? scoreReport.InquiryStats.Select(InquiryStatsResult.Set).ToList() : null,
                InquiryCreatedDate = scoreReport.InquiryCreatedDate,
                ReportUniqueId = scoreReport.ReportUniqueId,
            };
        }
    }

    #endregion
}
