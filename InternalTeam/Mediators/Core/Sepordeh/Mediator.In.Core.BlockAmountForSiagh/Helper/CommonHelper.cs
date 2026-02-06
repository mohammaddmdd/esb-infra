using Mediator.In.Core.BlockAmountForSiagh.Models;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Mediator.In.Core.BlockAmountForSiagh.Helpers
{
    internal class CommonHelper
    {
        public static void RequestValidate(InputRequestModel inputRequestModel)
        {
            var errorItems = new List<ErrorItem>();
            if (string.IsNullOrEmpty(inputRequestModel.Iban) && string.IsNullOrEmpty(inputRequestModel.DepositNumber))
            {
                errorItems.Add(new ErrorItem { Code = 1038, ParamName = "Iban", ParamPath = "Iban" });
            }


            if (errorItems.Any())
            {
                throw new MediatorException("Invalid request.", 1038, errorItems);
            }
        }
        internal static async Task<GetTranasctionModel> AddTransaction(DispatcherMessage dispatcherMessage, InputRequestModel request)
        {
            var getTransactionModel = await dispatcherMessage.GetTransactionIdVer02(request.TransactionId);
            if (!getTransactionModel.IsSuccess)
            {
                throw new MediatorException("Check input TransactionId or BTS", getTransactionModel.RsCode);
            }
            var depositStateChangesTransaction = new DepositStateChangesTransaction
            {
                TransactionId = request.TransactionId,
                AccountNumber = request.DepositNumber,
                BlockAmount = request.BlockAmounts,
                BlockedAmount = request.BlockAmounts,
                LetterCause = request.LetterCause,
                Port = request?.BlockPort.ToString(),
                BlockLetterNumber = request.LetterNumber.ToSafeString(),
                DueDate = request.DeadlineDate,
                Organization = request.Organization ?? 0,
                PersonType = request.PersonType ?? 0,
                PersonCode = request.PersonCode,
                TrackingCode = request.TrackingCode
            };
            dispatcherMessage.Transactions.Add(new Transaction<DepositStateChangesTransaction>(getTransactionModel.TransactionId, dispatcherMessage.ClientId, depositStateChangesTransaction, TransactionKind.BlockAmountForSiagh));
            return getTransactionModel;
        }

        internal static void UpdateTransaction(DispatcherMessage dispatcherMessage, GeneralVO responseModel, Message message)
        {
            var transaction = dispatcherMessage.Transactions.Last();
            var depositStateChangesTransaction = (DepositStateChangesTransaction)transaction.TransactionObject;

            depositStateChangesTransaction.TransactionCode = responseModel.transactionCode;
            transaction.RsCode = message.RsCode;
            depositStateChangesTransaction.ErrorCode = responseModel.rsCode;
            depositStateChangesTransaction.Message = message.FaMessage;
            depositStateChangesTransaction.IsSuccess = message.RsCode == 1;
        }
    }
}