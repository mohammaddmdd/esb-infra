using Newtonsoft.Json;

namespace Mediator.Ex.IranianRanking.GetCreditScoreCalcReport.Models.SubModels
{
    #region Response 

    public class ScoreCodeResponse
    {
        [JsonProperty("code")]
        public string Code { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }
    }

    #endregion

    #region Result

    public class ScoreCodeResult
    {
        public string Code { get; set; }

        public string Description { get; set; }

        public static ScoreCodeResult Set(ScoreCodeResponse scoreCode)
        {
            if (scoreCode is null) return null;

            return new ScoreCodeResult
            {
                Code = scoreCode.Code,
                Description = scoreCode.Description,
            };
        }
    }

    #endregion
}
