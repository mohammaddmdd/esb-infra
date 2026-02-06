using System.Linq;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Ex.IranianRanking.GetCreditScoreReport.Models.SubModels
{
    #region Response

    public class ScoreReportModel
    {
        [JsonProperty("personInformation")]
        public PersonInformationResponse PersonInformation { get; set; }

        [JsonProperty("scoreCodes")]
        public List<ScoreCodeResponse> ScoreCodes { get; set; }

        [JsonProperty("score")]
        public int? Score { get; set; }

        [JsonProperty("perviouScoreDate")]
        public string PerviouScoreDate { get; set; }

        [JsonProperty("perviouScore")]
        public bool? PerviouScore { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("risk")]
        public string Risk { get; set; }

        [JsonProperty("inquiryCreatedDate")]
        public string InquiryCreatedDate { get; set; }

        [JsonProperty("reportUniqueId")]
        public string ReportUniqueId { get; set; }
    }

    #endregion

    #region Result

    public class ScoreReportResult
    {        
        public List<ScoreCodeResult> ScoreCodes { get; set; }

        public int? Score { get; set; }

        public string PreviousScoreDate { get; set; }

        public bool? PreviousScore { get; set; }

        public string Description { get; set; }

        public string Risk { get; set; }

        public string InquiryCreatedDate { get; set; }

        public string ReportUniqueId { get; set; }
    }

    public class RealScoreReportResult : ScoreReportResult
    {
        public RealPersonInformationResult PersonInformation { get; set; }

        public static RealScoreReportResult Set(ScoreReportModel scoreReport)
        {
            if (scoreReport is null) return null;

            return new RealScoreReportResult
            {
                Description = scoreReport.Description,
                InquiryCreatedDate = scoreReport.InquiryCreatedDate,
                PersonInformation = RealPersonInformationResult.Set(scoreReport.PersonInformation),
                PreviousScore = scoreReport.PerviouScore,
                PreviousScoreDate = scoreReport.PerviouScoreDate,
                ReportUniqueId = scoreReport.ReportUniqueId,
                Risk = scoreReport.Risk,
                Score = scoreReport.Score,
                ScoreCodes = scoreReport.ScoreCodes != null && scoreReport.ScoreCodes.Any()  ? scoreReport.ScoreCodes.Select(ScoreCodeResult.Set).ToList() : null
            };
        }
    }

    public class LegalScoreReportResult : ScoreReportResult
    {
        public LegalPersonInformationResult PersonInformation { get; set; }

        public static LegalScoreReportResult Set(ScoreReportModel scoreReport)
        {
            if(scoreReport is null) return null;

            return new LegalScoreReportResult
            { 
                Description = scoreReport.Description,
                InquiryCreatedDate = scoreReport.InquiryCreatedDate,
                PersonInformation = LegalPersonInformationResult.Set(scoreReport.PersonInformation),
                PreviousScore = scoreReport.PerviouScore,
                PreviousScoreDate = scoreReport.PerviouScoreDate,
                ReportUniqueId = scoreReport.ReportUniqueId,
                Risk = scoreReport.Risk,
                Score = scoreReport.Score,
                ScoreCodes = scoreReport.ScoreCodes != null && scoreReport.ScoreCodes.Any() ? scoreReport.ScoreCodes.Select(ScoreCodeResult.Set).ToList() : null
            };
        }
    }

    #endregion
}
