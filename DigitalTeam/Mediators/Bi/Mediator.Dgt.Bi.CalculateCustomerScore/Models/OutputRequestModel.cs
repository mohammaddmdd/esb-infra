using Mediator.Dgt.Bi.CalculateCustomerScore.Helpers;
using Mediator.Dgt.Bi.CalculateCustomerScore.Shared;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;

namespace Mediator.Dgt.Bi.CalculateCustomerScore.Models
{
    public class OutputRequest
    {
        public static Dictionary<string, string> Create(InputRequest inputRequest, ILogger logger)
        {
            if (inputRequest == null)
                return null;

            var queryString = new Dictionary<string, string>()
            {
                { "P_REQUEST_CODE" , inputRequest.RequestCode.ToString()}
            };

            CommonHelper.CheckNotNull(queryString, "P_YEAR", inputRequest.Year);
            CommonHelper.CheckNotNull(queryString, "P_CYCLE", inputRequest.Cycle);
            CommonHelper.CheckNotNullOrEmpty(queryString, "P_DEPOSIT_NUMBER", inputRequest.DepositNumber);
            CommonHelper.CheckNotNull(queryString, "P_CUSTOMER_NUMBER", inputRequest.CustomerNumber);
            CommonHelper.CheckNotNullOrEmpty(queryString, "P_NATIONAL_CODE", inputRequest.NationalCode);
            CommonHelper.CheckNotNullOrEmpty(queryString, "P_FROM_DATE", inputRequest.FromDate.ReplaceRegex(ConstVariables.DateSeparator, "", logger));
            CommonHelper.CheckNotNullOrEmpty(queryString, "P_TO_DATE", inputRequest.ToDate.ReplaceRegex(ConstVariables.DateSeparator, "", logger));

            return queryString;
        }
    }
}