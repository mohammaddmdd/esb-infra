using Mediator.In.Ach.TransferPayaFromBranch.Models;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;

namespace Mediator.In.Ach.TransferPayaFromBranch.Helpers
{
    internal class CommonHelper
    {
        internal static void AddTranaction(DispatcherMessage dispatcherMessage, InputRequestModel inputRequestModel)
        {
            var payaDetail = new PayaTransaction
            {
                TransferMoneyBillNumber = inputRequestModel.TransactionBillNumber,
                CustomerNumber = inputRequestModel.CustomerNumber,
                DestinationIBAN = inputRequestModel.DestinationIban,
                NationalCode = inputRequestModel.NationalCode,
                Amount = inputRequestModel.Amount.ToSafeString(),
                SourceDepositNumber = inputRequestModel.SourceDepNum,
                TransactionId = inputRequestModel.TransactionId,
                FullName = inputRequestModel.RecieverFullName,
                DestAccount = inputRequestModel.DestinationIban,
                IsAutoVerify = true,
                Description = inputRequestModel.Description,
                Branch = inputRequestModel.BranchCode,
                IsNewPaya = true,
                PersonnelCode = inputRequestModel.PersonnelCode,
                UserName = inputRequestModel.UserName,
                DepositIBAN = inputRequestModel.SourceIban
            };

            dispatcherMessage.Transactions.Add(new Transaction<PayaTransaction>(inputRequestModel.TransactionId, dispatcherMessage.ClientId, payaDetail, TransactionKind.PayaFromBranch));
        }

        internal static void UpdateTransaction(DispatcherMessage dispatcherMessage, Message message, ResponseModel responseModel)
        {
            var transaction = dispatcherMessage.Transactions.Last();
            var payaTransaction = (PayaTransaction)transaction.TransactionObject;
            transaction.RsCode = message.RsCode;
            payaTransaction.EndToEndId = responseModel.CTRecordModel?.EndToEndIdentification;
            payaTransaction.Message = message.FaMessage;
            payaTransaction.ErrorCode = responseModel.RsCode.ToString();
            payaTransaction.IsSuccess = message.RsCode == 1;
        }
    }
}
