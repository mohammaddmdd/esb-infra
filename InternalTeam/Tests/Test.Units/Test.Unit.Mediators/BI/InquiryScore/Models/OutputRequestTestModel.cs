using System.Collections.Generic;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.BI.InquiryScore.Shared;
using Test.Unit.Shared.Helpers;

namespace Test.Unit.Mediators.BI.InquiryScore.Models
{
    public class OutputRequestTest
    {
        public static Dictionary<string, string> Create(InputRequestTest inputRequest)
        {
            if (inputRequest == null)
                return null;

            var queryString = new Dictionary<string, string>()
            {
                { "P_PLAN_CODE", inputRequest.PlanCode.ToSafeString()},
                { "P_TO_DATE", inputRequest.ToDate.ReplaceRegex(ConstVariables.DateSeparator, "")},
                { "P_FROM_DATE", inputRequest.FromDate.ReplaceRegex(ConstVariables.DateSeparator, "")},
                { "P_DEPOSIT_NUMBER", inputRequest.DepositNumber},
                { "P_CUSTOMER_NUMBER", inputRequest.CustomerNumber.ToSafeString()},
                { "P_RETURN_TYPE", inputRequest.ReturnType.ToSafeString()}
            };

            CommonHelper.CheckNotNull(queryString, "P_INSTALLMENT_AMOUNT", inputRequest.InstallmentAmount);
            CommonHelper.CheckNotNull(queryString, "P_RETURN_TERM", inputRequest.ReturnTerm);
            CommonHelper.CheckNotNull(queryString, "P_CONTAIN_BLOCK_AMOUNT", inputRequest.BlockAmount);
            CommonHelper.CheckNotNull(queryString, "P_BASE_CALC_AMOUNT", inputRequest.BaseAmount);

            return queryString;
        }
    }
}