using System.Linq;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Ex.IranianRanking.GetCreditScoreCalcReport.Models.SubModels
{
    #region Response

    public class ScoreReportModel
    {
        [JsonProperty("personInformation")]
        public PersonInformationResponse PersonInformation { get; set; }

        [JsonProperty("scoreCodes")]
        public List<ScoreCodeResponse> ScoreCodes { get; set; }

        [JsonProperty("score")]
        public long? Score { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("risk")]
        public string Risk { get; set; }

        [JsonProperty("inquiryCreatedDate")]
        public string InquiryCreatedDate { get; set; }

        [JsonProperty("calculationDatas")]
        public string CalculationDatas { get; set; }

        [JsonProperty("reportUniqueId")]
        public string ReportUniqueId { get; set; }
    }

    #endregion

    #region Result

    public class ScoreCalcDataReportResult
    {
        public List<ScoreCodeResult> ScoreCodes { get; set; }

        public long? Score { get; set; }

        public string Description { get; set; }

        public string Risk { get; set; }

        public string InquiryCreatedDate { get; set; }

        public string CalculationDatas { get; set; }

        public string ReportUniqueId { get; set; }
    }

    public class RealScoreReportResult : ScoreCalcDataReportResult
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
                CalculationDatas = scoreReport.CalculationDatas,
                ReportUniqueId = scoreReport.ReportUniqueId,
                Risk = scoreReport.Risk,
                Score = scoreReport.Score,
                ScoreCodes = scoreReport.ScoreCodes != null && scoreReport.ScoreCodes.Any() ? scoreReport.ScoreCodes.Select(ScoreCodeResult.Set).ToList() : null
            };
        }
    }

    public class LegalScoreReportResult : ScoreCalcDataReportResult
    {
        public LegalPersonInformationResult PersonInformation { get; set; }

        public static LegalScoreReportResult Set(ScoreReportModel scoreReport)
        {
            if (scoreReport is null) return null;

            return new LegalScoreReportResult
            {
                Description = scoreReport.Description,
                InquiryCreatedDate = scoreReport.InquiryCreatedDate,
                PersonInformation = LegalPersonInformationResult.Set(scoreReport.PersonInformation),
                CalculationDatas = scoreReport.CalculationDatas,
                ReportUniqueId = scoreReport.ReportUniqueId,
                Risk = scoreReport.Risk,
                Score = scoreReport.Score,
                ScoreCodes = scoreReport.ScoreCodes != null && scoreReport.ScoreCodes.Any() ? scoreReport.ScoreCodes.Select(ScoreCodeResult.Set).ToList() : null
            };
        }
    }

    #endregion
}
