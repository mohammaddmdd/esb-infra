using Mediator.Dgt.ModernBanking.TelephoneBank.GetStreamReports.Helpers;
using Mediator.Dgt.ModernBanking.TelephoneBank.GetStreamReports.Shared;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;

namespace Mediator.Dgt.ModernBanking.TelephoneBank.GetStreamReports.Models
{
    public class OutputRequest
    {
        public static Dictionary<string, string> Create(InputRequest inputRequest, ILogger logger)
        {
            if (inputRequest == null)
                return null;

            var queryString = new Dictionary<string, string>();

            CommonHelper.AddOnNotNull(queryString, "destPhoneNumber", inputRequest.DestinationPhoneNumber);
            CommonHelper.AddOnNotNull(queryString, "issueNumber", inputRequest.ReferenceNumber);
            CommonHelper.AddOnNotNull(queryString, "status", inputRequest.Status);
            CommonHelper.AddOnNotNull(queryString, "streamType", inputRequest.StreamType);
            CommonHelper.AddOnNotNull(queryString, "fromDate", inputRequest.FromDate.ReplaceRegex(ConstVariables.InputDateSeparator, ConstVariables.OutputDateSeparator, logger));
            CommonHelper.AddOnNotNull(queryString, "toDate", inputRequest.ToDate.ReplaceRegex(ConstVariables.InputDateSeparator, ConstVariables.OutputDateSeparator, logger));
            CommonHelper.AddOnNotNull(queryString, "limit", inputRequest.Limit);
            CommonHelper.AddOnNotNull(queryString, "offset", inputRequest.Offset);

            return queryString;
        }
    }
}