using Newtonsoft.Json;

namespace Mediator.Ex.IranianRanking.InquiryEvaluate.Models.SubModels
{
    #region Response 

    public class CreditStatusPersonResponse
    {
        [JsonProperty("standardScore")]
        public decimal? StandardScore { get; set; }

        [JsonProperty("standardRate")]
         public string StandardRate { get; set; }

        [JsonProperty("standardDesc")]
        public string StandardDesc { get; set; }

        [JsonProperty("standardAdvise")]
        public string StandardAdvise { get; set; }

        [JsonProperty("standardColorCode")]
        public string StandardColorCode { get; set; }

        [JsonProperty("advancedScore")]
        public decimal? AdvancedScore { get; set; }

        [JsonProperty("advancedRate")]
        public string AdvancedRate { get; set; }

        [JsonProperty("advancedDesc")]
        public string AdvancedDesc { get; set; }

        [JsonProperty("advancedAdvise")]
        public string AdvancedAdvise { get; set; }

        [JsonProperty("advancedColorCode")]
        public string AdvancedColorCode { get; set; }
    }

    #endregion

    #region Result

    public class CreditStatusPersonResult
    {
        public decimal? StandardScore { get; set; }
        public string StandardRate { get; set; }
        public string StandardDesc { get; set; }
        public string StandardAdvise { get; set; }
        public string StandardColorCode { get; set; }
        public decimal? AdvancedScore { get; set; }
        public string AdvancedRate { get; set; }
        public string AdvancedDesc { get; set; }
        public string AdvancedAdvise { get; set; }
        public string AdvancedColorCode { get; set; }

        public static CreditStatusPersonResult Set(CreditStatusPersonResponse creditStatusPerson)
        {
            if (creditStatusPerson is null) return null;

            return new CreditStatusPersonResult
            {
                StandardScore = creditStatusPerson.StandardScore,
                StandardRate = creditStatusPerson.StandardRate,
                StandardDesc = creditStatusPerson.StandardDesc,
                StandardAdvise = creditStatusPerson.StandardAdvise,
                StandardColorCode = creditStatusPerson.StandardColorCode,
                AdvancedScore = creditStatusPerson.AdvancedScore,
                AdvancedRate = creditStatusPerson.AdvancedRate,
                AdvancedDesc = creditStatusPerson.AdvancedDesc,
                AdvancedAdvise = creditStatusPerson.AdvancedAdvise,
                AdvancedColorCode = creditStatusPerson.AdvancedColorCode,
            };
        }
    }

    #endregion
}
