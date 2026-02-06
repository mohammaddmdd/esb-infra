using Newtonsoft.Json;

namespace Mediator.Ex.IranianRanking.GetAdvanceReport.Models.SubModels
{
    #region Response
    public class RepaymentResponse
    {
        [JsonProperty("date")]
        public string Date { get; set; }

        [JsonProperty("overdueAmount")]
        public decimal? OverdueAmount { get; set; }

        [JsonProperty("totalNumberOfOverdue")]
        public long? TotalNumberOfOverdue { get; set; }
    }
    #endregion

    #region Result
    public class RepaymentResult
    {
        public string Date { get; set; }

        public decimal? OverdueAmount { get; set; }

        public long? TotalNumberOfOverdue { get; set; }

        public static RepaymentResult Set(RepaymentResponse repaymentResponse)
        {
            if (repaymentResponse is null)
                return null;

            return new RepaymentResult()
            {
                Date = repaymentResponse.Date,
                OverdueAmount = repaymentResponse.OverdueAmount,
                TotalNumberOfOverdue = repaymentResponse.TotalNumberOfOverdue
            };
        }
    }
    #endregion
}
