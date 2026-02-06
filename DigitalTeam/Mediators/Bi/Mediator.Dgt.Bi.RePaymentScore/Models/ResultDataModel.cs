using Mediator.Dgt.Bi.RePaymentScore.Models.ResponseModels;
using Mediator.Dgt.Bi.RePaymentScore.Models.ResultModels;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Dgt.Bi.RePaymentScore.Models
{
    public class ResultData
    {
        public List<ResultRePaymentScore> RePaymentScoreResult { get; set; }

        public static ResultData Create(List<ResponseReport> data)
        {
            if (data is null)
                return null;

            return new ResultData()
            {
                RePaymentScoreResult = data.Select(ResultRePaymentScore.Create).ToList()
            };
        }
    }
}
