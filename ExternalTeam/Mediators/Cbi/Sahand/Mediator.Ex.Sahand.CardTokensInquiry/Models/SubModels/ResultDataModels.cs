using System.Collections.Generic;
using System.Linq;

namespace Mediator.Ex.Sahand.CardTokensInquiry.Models.SubModels
{
    public partial class ResultData
    {
        public string Trace { get; set; }
    }

    public class SuccessResultData : ResultData
    {
        public List<TokenInfoResult> Tokens { get; set; }

        public static ResultData CreateSuccessResult(SuccessResponseResult result)
        {
            if (result == null) return null;

            return new SuccessResultData
            {
                Trace = result.Trace,
                Tokens = result.Tokens != null && result.Tokens.Any() ? result.Tokens.Select(TokenInfoResult.Set).ToList() : null
            };
        }
    }

    public class UnsuccessResultData : ResultData
    {
        public static ResultData CreateUnsuccessResult(string trace) => new ResultData { Trace = trace };
    }
}
