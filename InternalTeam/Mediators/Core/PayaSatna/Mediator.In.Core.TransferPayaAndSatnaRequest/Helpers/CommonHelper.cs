
using Mediator.In.Core.TransferPayaAndSatnaRequest.Models;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;


namespace Mediator.In.Core.TransferPayaAndSatnaRequest.Helpers
{
   
    public static class CommonHelper
    { 

        public static async Task CheckTransactionId(DispatcherMessage dispatcherMessage, IRequestManager requestManager, InputRequestModel inputRequest)
        {
             var (success, rsCode) =
                    await requestManager.CheckTransactionIdFormat(inputRequest.TransactionId,
                        dispatcherMessage.Client);
                if (!success)
                    throw new MediatorException("InvaidTransactionId", rsCode);
        }
        public static void CheckDestinationIban(InputRequestModel inputRequest)
        {
            if (inputRequest.DestinationIban.ToLower().Replace("ir", "").Length != 24)
                throw new MediatorException("RequestModelValidation", 1038, new List<ErrorItem> { new ErrorItem { Code = 1038, ParamName = "DestinationIban" } });
        }

        internal static  void AddTranaction(DispatcherMessage dispatcherMessage, InputRequestModel requestItem)
        {
            var payaSatnaAsyncDetail = new PayaSatnaAsyncTransaction
            {
                TransactionId = requestItem.TransactionId,
                SourceDepositNumber = requestItem.SourceDepNum,
                CustomerNumber = requestItem.CustomerNumber,
                Amount = requestItem.Amount.ToSafeLong(),
                NationalCode = requestItem.NationalCode,
                ReceiverFullName = $"{requestItem.ReceiverName} {requestItem.ReceiverFamily}",
                DestinationIBAN = requestItem.DestinationIban,
                TransactionBillNumber = requestItem.TransactionBillNumber,
                Description = requestItem.Description,
                TransactionDate = requestItem.TransactionDate,
                IsAutoVerify = requestItem.IsAutoVerify,
            };

            dispatcherMessage.Transactions.Add(new Transaction<PayaSatnaAsyncTransaction>(requestItem.TransactionId,
                dispatcherMessage.ClientId, payaSatnaAsyncDetail, TransactionKind.PayaSatnaAsync));
        }

        public static void SetTransactionObject(bool isSuccess, string responseMessage, string rsCode, Message message,Transaction transaction,PayaSatnaAsyncTransaction transactionObject)
        {
            transactionObject.IsSuccess = isSuccess;
            transaction.RsCode = message.RsCode;
            transactionObject.Message = responseMessage;
            transactionObject.ErrorCode = rsCode;
        }
    }
}
