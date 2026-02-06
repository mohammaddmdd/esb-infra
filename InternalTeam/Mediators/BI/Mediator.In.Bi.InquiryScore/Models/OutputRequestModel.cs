using Mediator.In.Bi.InquiryScore.Helpers;
using Mediator.In.Bi.InquiryScore.Shared;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;

namespace Mediator.In.Bi.InquiryScore.Models
{
    internal class OutputRequest
    {
        public static Dictionary<string, string> Create(InputRequest inputRequest, ILogger logger)
        {
            if (inputRequest == null)
                return null;

            var queryString = new Dictionary<string, string>()
            {
                { "P_PLAN_CODE", inputRequest.PlanCode.ToSafeString()},
                { "P_DEPOSIT_NUMBER", inputRequest.DepositNumber},
                { "P_CUSTOMER_NUMBER", inputRequest.CustomerNumber.ToSafeString()},
                { "P_RETURN_TYPE", inputRequest.ReturnType.ToSafeString()}
            };

            CommonHelper.AddOnNotNullOrEmpty(queryString, "P_TO_DATE", inputRequest.ToDate.ReplaceRegex(ConstVariables.DateSeparator, "", logger));
            CommonHelper.AddOnNotNullOrEmpty(queryString, "P_FROM_DATE", inputRequest.FromDate.ReplaceRegex(ConstVariables.DateSeparator, "", logger));
            CommonHelper.AddOnNotNull(queryString, "P_INSTALLMENT_AMOUNT", inputRequest.InstallmentAmount);
            CommonHelper.AddOnNotNull(queryString, "P_RETURN_TERM", inputRequest.ReturnTerm);
            CommonHelper.AddOnNotNull(queryString, "P_CONTAIN_BLOCK_AMOUNT", inputRequest.BlockAmount);
            CommonHelper.AddOnNotNull(queryString, "P_BASE_CALC_AMOUNT", inputRequest.BaseAmount);

            return queryString;
        }
    }
}