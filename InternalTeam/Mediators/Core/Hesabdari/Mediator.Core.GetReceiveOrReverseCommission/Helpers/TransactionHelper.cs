using Mediator.Core.GetReceiveOrReverseCommission.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using System.Linq;
using System.Threading.Tasks;

namespace Mediator.Core.GetReceiveOrReverseCommission.Helpers
{
    public class TransactionHelper
    {
        public static async Task AddTransactionAsync(IDispatcherMessage dispatcherMessage, ILogger logger, InputRequestModel inputRequestModel)
        {
            var transaction = await dispatcherMessage.GetTransactionIdVer02(inputRequestModel.TransactionId);
            if (!transaction.IsSuccess)
            {
                throw new MediatorException("Check input TrxId or BTM", transaction.RsCode);
            }

            string accessToken = string.Empty;
            if (dispatcherMessage.RequestHeaders.ContainsKey("accessToken"))
            {
                accessToken = dispatcherMessage.RequestHeaders["accessToken"].FirstOrDefault();
                logger.LogInformation(@$"Request sent with accessToken : {accessToken}");
            }

            var transactionObj = new CommissionTransaction
            {
                TransactionId = transaction.TransactionId,
                DocumentitemType = inputRequestModel.DocumentItemType,
                DocumentitemValue = inputRequestModel.DocumentItemValue,
                CommissionCode = inputRequestModel.CommissionCode,
                ReceiveOrReverse = inputRequestModel.ReceiveOrReverse,
                MetaData = string.IsNullOrEmpty(accessToken)
                ? null
                : new { AccessToken = accessToken }.ToJson(),
                ReturnOnlyCommissionAmount = inputRequestModel.ReturnOnlyCommissionAmount
            };
            var commissionTransaction = new Transaction<CommissionTransaction>(transaction.TransactionId, dispatcherMessage.ClientId, transactionObj, TransactionKind.Commission);
            dispatcherMessage.Transactions.Add(commissionTransaction);
        }

        public static string UpdateSuccessTransactionAndGetTransactionId(IDispatcherMessage dispatcherMessage, Message message, ResponseModel responseModel)
        {
            var transaction = dispatcherMessage.Transactions.Last();
            transaction.RsCode = message.RsCode;
            var transactionObject = (CommissionTransaction)transaction.TransactionObject;
            transactionObject.IsSuccess = true;
            transactionObject.ErrorCode = responseModel.RsCode;
            transactionObject.Message = message.FaMessage;
            transactionObject.DocumentNumber = responseModel.DocumentNumber;
            transactionObject.TransactionCode = responseModel.TransactionCode;
            return transactionObject.TransactionId;
        }

        public static void UpdateFailedTransaction(IDispatcherMessage dispatcherMessage, int esbRsCode, string modelRsCode, string erorMessage)
        {
            var transaction = dispatcherMessage.Transactions.Last();
            transaction.RsCode = esbRsCode;
            var transactionObject = (CommissionTransaction)transaction.TransactionObject;
            transactionObject.IsSuccess = false;
            transactionObject.ErrorCode = modelRsCode;
            transactionObject.Message = erorMessage;
        }
    }
}