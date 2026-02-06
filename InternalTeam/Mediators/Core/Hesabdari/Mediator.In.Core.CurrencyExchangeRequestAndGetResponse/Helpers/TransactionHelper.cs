using Mediator.In.Core.CurrencyExchangeRequestAndGetResponse.Models;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using System.Linq;
using System.Threading.Tasks;

namespace Mediator.In.Core.CurrencyExchangeRequestAndGetResponse.Helpers
{
    public static class TransactionHelper
    {
        public static async Task AddTransactionAsync(DispatcherMessage dispatcherMessage, InputRequestModel inputRequestModel, string transactionId, string accessToken, string CurrentBranch)
        {

            var currencyExchangeRequestAndGetResponseTransaction = new CurrencyExchangeTransaction
            {
                TransactionId = transactionId,
                ExchangeType = inputRequestModel.ExchangeType,
                ReceivedExchangeRate = inputRequestModel.ReceivedExchangeRate,
                PaymentExchangeRate = inputRequestModel.PaymentExchangeRate,
                ReceivedCurrencyAmount = inputRequestModel.ReceivedCurrencyAmount,
                PaymentCurrencyAmount = inputRequestModel.PaymentCurrencyAmount,
                SourceReceivedType = inputRequestModel.SourceReceivedType,
                SourcePaymentType = inputRequestModel.SourcePaymentType,
                SourceReceivedNumber = inputRequestModel.SourceReceivedNumber,
                SourcePaymentNumber = inputRequestModel.SourcePaymentNumber,
                BranchCode = CurrentBranch,
                DataKind = (int)TransactionKind.CurrencyExchangeRequestAndGetResponse
            };

            if (!string.IsNullOrEmpty(accessToken))
            {
                currencyExchangeRequestAndGetResponseTransaction.MetaData = new
                {
                    AccessToken = accessToken
                }.ToJson();
            }

            var transaction = new Transaction<CurrencyExchangeTransaction>(transactionId, dispatcherMessage.ClientId, currencyExchangeRequestAndGetResponseTransaction, TransactionKind.CurrencyExchangeRequestAndGetResponse);
            dispatcherMessage.Transactions.Add(transaction);
        }

        public static void CompeleteTransaction(DispatcherMessage dispatcherMessage, Message message, GeneralVO response = null)
        {
            var transaction = dispatcherMessage.Transactions.Last();
            var transObject = (CurrencyExchangeTransaction)transaction.TransactionObject;
            if (message.RsCode == 1)
            {
                transObject.IsSuccess = true;
                transObject.Message = message.FaMessage;
                transObject.TransactionCode = response.transactionCode;
            }
            else
            {
                transObject.IsSuccess = false;
                transObject.Message = message.FaMessage;
                transObject.ErrorCode = response.rsCode;
            }
            transaction.RsCode = message.RsCode;
        }
    }
}