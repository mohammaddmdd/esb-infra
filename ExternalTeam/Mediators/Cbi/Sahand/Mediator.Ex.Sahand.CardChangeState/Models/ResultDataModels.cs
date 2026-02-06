using Mediator.Ex.Sahand.CardChangeState.Models.SubModels;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Ex.Sahand.CardChangeState.Models
{
    public class ResultData
    {
        public string Trace { get; set; }
    }

    public class SuccessResultData : ResultData
    {
        public List<TokenInfoResult> Tokens { get; set; }

        internal static SuccessResultData Set(SahandSuccessResponseResult sahandSuccesResult)
        {
            if (sahandSuccesResult == null)
                return null;

            return new SuccessResultData
            {
                Trace = sahandSuccesResult.Trace,
                Tokens = sahandSuccesResult.Tokens != null && sahandSuccesResult.Tokens.Any() ? sahandSuccesResult.Tokens.Select(TokenInfoResult.Set).ToList() : null
            };
        }
    }   

    public class FailedResultData : ResultData
    {
        public static ResultData Set(string trace)
        {
            return new FailedResultData
            {
                Trace = trace
            };
        }
    }
}
