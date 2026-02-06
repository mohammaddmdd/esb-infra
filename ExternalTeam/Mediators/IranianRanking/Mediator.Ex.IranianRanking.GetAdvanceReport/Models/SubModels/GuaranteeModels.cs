using Newtonsoft.Json;

namespace Mediator.Ex.IranianRanking.GetAdvanceReport.Models.SubModels
{    
    #region Response

    public class GuaranteeResponse
    {
        [JsonProperty("value")]
        public decimal? Value { get; set; }

        [JsonProperty("type")]
        public string Type { get; set; }

        [JsonProperty("currency")]
        public string Currency { get; set; }
    }

    #endregion

    #region Result

    public class GuaranteeResult
    {
        public decimal? Value { get; set; }
        public string Type { get; set; }
        public string Currency { get; set; }

        public static GuaranteeResult Set(GuaranteeResponse guaranteeResponse)
        {
            if (guaranteeResponse is null)
                return null;

            return new GuaranteeResult()
            {
                Currency = guaranteeResponse.Currency,
                Type = guaranteeResponse.Type,
                Value = guaranteeResponse.Value
            };
        }
    }

    #endregion
}
