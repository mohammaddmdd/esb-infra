using Mediator.Dgt.Bi.RePaymentScore.Models.ResponseModels;

namespace Mediator.Dgt.Bi.RePaymentScore.Models.ResultModels
{
    public class ResultRePaymentScore
    {
        public string Score { get; set; }

        public static ResultRePaymentScore Create(ResponseReport data)
        {
            if (data is null)
                return null;

            return new ResultRePaymentScore()
            {
                Score = data.Score
            };
        }
    }
}
