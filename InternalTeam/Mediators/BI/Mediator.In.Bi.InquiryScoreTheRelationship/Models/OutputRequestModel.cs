using Mediator.In.Bi.InquiryScoreTheRelationship.Helpers;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System.Collections.Generic;

namespace Mediator.In.Bi.InquiryScoreTheRelationship.Models
{
    public class OutputRequest
    {
        public static void Create(InputRequestModel inputRequest, DispatcherMessage dispatcherMessage, ILogger logger)
        {
            dispatcherMessage.EndPointModel.QueryStrings = new Dictionary<string, string>()
            {
                { "P_REQUEST_CODE", inputRequest.RequestCode}
            };

            CommonHelper.AddIfNotNull(dispatcherMessage, "P_FROM_DATE_SRC", inputRequest.FromDateSrc);
            CommonHelper.AddIfNotNull(dispatcherMessage, "P_TO_DATE_SRC", inputRequest.ToDateSrc);
            CommonHelper.AddIfNotNull(dispatcherMessage, "P_DEPOSIT_NUMBER_SRC", inputRequest.SrcDepositNumber);
            CommonHelper.AddIfNotNull(dispatcherMessage, "P_FROM_DATE_DEST", inputRequest.FromDateDest);
            CommonHelper.AddIfNotNull(dispatcherMessage, "P_TO_DATE_DEST", inputRequest.ToDateDest);
            CommonHelper.AddIfNotNull(dispatcherMessage, "P_DEPOSIT_NUMBER_DEST", inputRequest.DestDepositNumber);
            CommonHelper.AddIfNotNull(dispatcherMessage, "P_CURRENCY_TYPE", inputRequest.CurrencyType);
            CommonHelper.AddIfNotNull(dispatcherMessage, "P_AMOUNT_RATE", inputRequest.AmountRate);
            CommonHelper.AddIfNotNull(dispatcherMessage, "P_PREFERED_AMOUNT_RATE", inputRequest.PreferedAmountRate);
            CommonHelper.AddIfNotNull(dispatcherMessage, "P_RETURN_TYPE", inputRequest.ReturnType);
            CommonHelper.AddIfNotNull(dispatcherMessage, "P_LOAN_AMOUNT", inputRequest.LoanAmount);
            CommonHelper.AddIfNotNull(dispatcherMessage, "P_RETURN_TERM", inputRequest.ReturnTerm);
            CommonHelper.AddIfNotNull(dispatcherMessage, "P_INSTALLMENT_AMOUNT", inputRequest.InstallmentAmount);
            CommonHelper.AddIfNotNull(dispatcherMessage, "P_LOAN_TYPE_CODE", inputRequest.LoanTypeCode);
            CommonHelper.AddIfNotNull(dispatcherMessage, "P_ECONOMICAL_CODE", inputRequest.EconomicalCode);
            CommonHelper.AddIfNotNull(dispatcherMessage, "P_BASE_DATE_YEAR", inputRequest.BaseDateYear);
            CommonHelper.AddIfNotNull(dispatcherMessage, "P_CUSTOMER_TYPE", inputRequest.CustomerType);
            CommonHelper.AddIfNotNull(dispatcherMessage, "P_PREV_FINE_AMOUNT", inputRequest.PrevFineAmount);
            CommonHelper.AddIfNotNull(dispatcherMessage, "P_RULE_ID", inputRequest.RuleId);
            CommonHelper.AddIfNotNull(dispatcherMessage, "P_RULE_CONDITION_ID", inputRequest.RuleConditionId);
            CommonHelper.AddIfNotNull(dispatcherMessage, "P_BASE_AVG_AMOUNT", inputRequest.BaseAVGAmount);
            CommonHelper.AddIfNotNull(dispatcherMessage, "P_CALC_FOR_BLOCKED_AMOUNT", inputRequest.CalcForBlockedAmount);
            CommonHelper.AddIfNotNull(dispatcherMessage, "P_BRANCH_GROUP", inputRequest.BranchGroup);
            CommonHelper.AddIfNotNull(dispatcherMessage, "P_PRE_DATE", inputRequest.PreDate);
            CommonHelper.AddIfNotNull(dispatcherMessage, "P_CANCEL_USAGE_ID", inputRequest.CancelUsageId);
            CommonHelper.AddIfNotNull(dispatcherMessage, "P_IBAN", inputRequest.Iban);
            CommonHelper.AddIfNotNull(dispatcherMessage, "P_CUSTOMER_NUMBER", inputRequest.CustomerNumber);
            CommonHelper.AddIfNotNull(dispatcherMessage, "P_Return_Term_Rule", inputRequest.ReturnTermRule);

        }
    }
}
