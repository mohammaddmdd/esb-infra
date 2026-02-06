using System.Collections.Generic;
using System.Linq;

namespace Test.Unit.Mediators.Cbi.Sahand.CardTokensInquiry.Models.SubModels
{
    public partial class ResultDataTest
    {
        public string Trace { get; set; }
    }

    public class SuccessResultDataTest : ResultDataTest
    {
        public List<TokenInfoResult> Tokens { get; set; }

        public static ResultDataTest CreateSuccessResult(SuccessResponseResultTest result)
        {
            if (result == null) return null;

            return new SuccessResultDataTest
            {
                Trace = result.Trace,
                Tokens = result.Tokens != null && result.Tokens.Any() ? result.Tokens.Select(TokenInfoResult.Set).ToList() : null,
            };
        }
    }

    public class UnsuccessResultDataTest : ResultDataTest
    {
        public static ResultDataTest CreateUnsuccessResult(string trace) => new ResultDataTest { Trace = trace };
    }
}
