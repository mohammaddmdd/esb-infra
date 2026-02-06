using Mediator.Dgt.Pod.CorePlatform.MatchDepositAccountNumber.Helpers;
using System.Collections.Generic;

namespace Mediator.Dgt.Pod.CorePlatform.MatchDepositAccountNumber.Models
{
    internal class OutputRequest
    {
        internal static Dictionary<string, string> Create(InputRequest inputRequest)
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