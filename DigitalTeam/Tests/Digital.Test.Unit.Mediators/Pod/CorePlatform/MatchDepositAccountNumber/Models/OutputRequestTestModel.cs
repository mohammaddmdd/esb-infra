using Digital.Test.Unit.Shared.Helpers;
using System.Collections.Generic;

namespace Digital.Test.Unit.Mediators.Pod.CorePlatform.MatchDepositAccountNumber.Models
{
    public class OutputRequestTest
    {
        internal static Dictionary<string, string> Create(InputRequestTest inputRequest)
        {
            if (inputRequest == null)
                return null;

            var queryString = new Dictionary<string, string>()
            {
                { "depositAccountNumber" , inputRequest.DepositAccountNumber}
            };

            CommonHelper.AddOnNotNull(queryString, "nationalCode", inputRequest.NationalCode);

            return queryString;
        }
    }
}