using Mediator.Dgt.Bi.RePaymentScore.Helpers;
using Mediator.Dgt.Bi.RePaymentScore.Shared;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;

namespace Mediator.Dgt.Bi.RePaymentScore.Models
{
    public class OutputRequest
    {
        public static Dictionary<string, string> Create(InputRequest inputRequest, ILogger logger)
        {
            if (inputRequest == null)
                return null;

            var queryString = new Dictionary<string, string>()
            {
                { "V_UserId" , inputRequest.UserId}
            };
            CommonHelper.CheckNotNull(queryString, "V_START_DATE", inputRequest.StartDate.ReplaceRegex(ConstVariables.DateSeprator, "", logger));
            CommonHelper.CheckNotNull(queryString, "V_END_DATE", inputRequest.EndDate.ReplaceRegex(ConstVariables.DateSeprator, "", logger));
            return queryString;
        }
    }
}
