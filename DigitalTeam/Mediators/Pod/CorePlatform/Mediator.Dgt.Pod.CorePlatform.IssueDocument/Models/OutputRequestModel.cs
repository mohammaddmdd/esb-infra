using Mediator.Dgt.Pod.CorePlatform.IssueDocument.Helpers;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Dgt.Pod.CorePlatform.IssueDocument.Models
{
    public class OutputRequest
    {
        public static Dictionary<string, string> Create(InputRequest inputRequest, string transactionId, ILogger logger)
        {
            if (inputRequest == null)
                return null;

            var queryString = new Dictionary<string, string>()
            {
                {"depositNumber" ,$"{inputRequest.SourceDepositNumber}&debtor=true&amount={inputRequest.Amount}" +
                $"&documentItemDescription={inputRequest.SourceDocumentItemDescription}&" +
                $"transactionTypeCodes={inputRequest.SourceTransactionTypeCodes}&depositNumber={inputRequest.DestinationDepositNumber}" +
                $"&debtor=false&amount={inputRequest.Amount}&documentItemDescription={inputRequest.DestinationDocumentItemDescription}&" +
                $"transactionTypeCodes={inputRequest.DestTransactionTypeCodes}"},
                {"transactionType" ,  inputRequest.TransactionType.ToSafeString()},
                {"transactionReferenceId" , transactionId},
                {"description", inputRequest.Description },
                {"workingDate" , inputRequest.WorkingDate.ReplaceRegex("/", "",logger) },
            };

            CommonHelper.AddOnNotNull(queryString, "terminal", inputRequest.Terminal);
            CommonHelper.AddOnNotNull(queryString, "merchantBankId", inputRequest.MerchantBankId);
            CommonHelper.AddOnNotNull(queryString, "cardNumber", inputRequest.CardNumber);
            CommonHelper.AddOnNotNull(queryString, "branchCode", inputRequest.BranchCode);
            CommonHelper.AddOnNotNull(queryString, "currencyCode", inputRequest.CurrencyCode);
            CommonHelper.AddOnNotNull(queryString, "terminalTypeCode", inputRequest.TerminalTypeCode);
            CommonHelper.AddOnNotNull(queryString, "bankCode", inputRequest.BankCode);
            CommonHelper.AddOnNotNull(queryString, "traceCode", inputRequest.TraceCode);
            CommonHelper.AddOnNotNull(queryString, "localTransactionDate", inputRequest.LocalTransactionDate);
            CommonHelper.AddOnNotNull(queryString, "localTransactionTime", inputRequest.LocalTransactionTime);
            CommonHelper.AddOnNotNull(queryString, "secondCardInfo", inputRequest.SecondCardInfo);
            CommonHelper.AddOnNotNull(queryString, "destBankId", inputRequest.DestinationBankId);
            CommonHelper.AddOnNotNull(queryString, "documentExtraInfo", inputRequest.DocumentExtraInfo);
            CommonHelper.AddOnNotNull(queryString, "documentItemExtraInfo", inputRequest.DocumentItemExtraInfo);

            return queryString;
        }
    }
}
