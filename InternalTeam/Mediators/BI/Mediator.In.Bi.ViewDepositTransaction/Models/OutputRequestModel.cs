using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.In.Bi.ViewDepositTransaction.Models
{
    public static class OutputRequestModel
    {
        public static void Create(InputRequestModel inputRequest, DispatcherMessage dispatcherMessage)
        {
            dispatcherMessage.EndPointModel.QueryStrings.Add("VFromDate", inputRequest.FromDate.RemoveSlashfromDate());
            dispatcherMessage.EndPointModel.QueryStrings.Add("VToDate", inputRequest.ToDate.RemoveSlashfromDate());
            dispatcherMessage.EndPointModel.QueryStrings.Add("VDepositNumber", inputRequest.DepositNumber);
           
            if(!string.IsNullOrEmpty( inputRequest.ResultCount))
                dispatcherMessage.EndPointModel.QueryStrings.Add("VResultCount", inputRequest.ResultCount);
           
            if (!string.IsNullOrEmpty(inputRequest.Currencies))
                dispatcherMessage.EndPointModel.QueryStrings.Add("VCurrencies", inputRequest.Currencies);

            if (!string.IsNullOrEmpty(inputRequest.FirstIndex))
                dispatcherMessage.EndPointModel.QueryStrings.Add("VFirstIndex", inputRequest.FirstIndex);

            if (!string.IsNullOrEmpty(inputRequest.FromTime))
                dispatcherMessage.EndPointModel.QueryStrings.Add("VFromTime", inputRequest.FromTime);

            if (!string.IsNullOrEmpty(inputRequest.ToTime))
                dispatcherMessage.EndPointModel.QueryStrings.Add("VToTime", inputRequest.ToTime);

            if (!string.IsNullOrEmpty(inputRequest.FromTransactionAmount))
                dispatcherMessage.EndPointModel.QueryStrings.Add("VFromTransactionAmount", inputRequest.FromTransactionAmount);

            if (!string.IsNullOrEmpty(inputRequest.ToTransactionAmount))
                dispatcherMessage.EndPointModel.QueryStrings.Add("VToTransactionAmount", inputRequest.ToTransactionAmount);

            if (!string.IsNullOrEmpty(inputRequest.DebtorAmountFrom))
                dispatcherMessage.EndPointModel.QueryStrings.Add("VDebtorAmountFrom", inputRequest.DebtorAmountFrom);

            if (!string.IsNullOrEmpty(inputRequest.DebtorAmountTo))
                dispatcherMessage.EndPointModel.QueryStrings.Add("VDebtorAmountTo", inputRequest.DebtorAmountTo);

            if (!string.IsNullOrEmpty(inputRequest.CreditorAmountFrom))
                dispatcherMessage.EndPointModel.QueryStrings.Add("VCreditorAmountFrom", inputRequest.CreditorAmountFrom);

            if (!string.IsNullOrEmpty(inputRequest.CreditorAmountTo))
                dispatcherMessage.EndPointModel.QueryStrings.Add("VCreditorAmountTo", inputRequest.CreditorAmountTo);

            if (!string.IsNullOrEmpty(inputRequest.TransactionCount))
                dispatcherMessage.EndPointModel.QueryStrings.Add("VTransactionCount", inputRequest.TransactionCount);
        }

        public static string RemoveSlashfromDate(this string dateString)
        {
            return dateString.Replace("/","");
        }
    }
}
