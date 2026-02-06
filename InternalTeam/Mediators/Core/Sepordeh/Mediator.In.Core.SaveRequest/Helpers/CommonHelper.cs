using Mediator.In.Core.SaveRequest.Models;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;

namespace Mediator.In.Core.SaveRequest.Helpers
{
    public class CommonHelper
    {
        public static void AddSatnaTranaction(DispatcherMessage dispatcherMessage, RegisterC2CMessageInputRequestModel inputRequestModel, string currentBranch)
        {
            var satnaTransaction = new SatnaTransaction
            {
                TransactionId = inputRequestModel.TransactionId,
                CustomerNumber = inputRequestModel.CustomerNumber,
                Amount = inputRequestModel.Amount.ToString(),
                SourceDepositNumber = inputRequestModel.SourceDepNum,
                SpecialNumber = inputRequestModel.TransactionBillNumber,
                DestinationIBAN = inputRequestModel.DestinationIban,
                FullName = $"{inputRequestModel.ReceiverName} {inputRequestModel.ReceiverLastName}",
                Description = inputRequestModel.Description,
                Branch = currentBranch,
                IsNewSatna = false
            };

            dispatcherMessage.Transactions.Add(new Transaction<SatnaTransaction>(inputRequestModel.TransactionId, dispatcherMessage.ClientId, satnaTransaction, TransactionKind.SatnaSmartBranch));
        }

        public static void AddPayaTranaction(DispatcherMessage dispatcherMessage, RegisterCTRequestInputRequestModel inputRequestModel, string currentBranch)
        {
            var payaTransaction = new PayaTransaction
            {
                TransactionId = inputRequestModel.TransactionId,
                CustomerNumber = inputRequestModel.CustomerNumber,
                Amount = inputRequestModel.Amount.ToString(),
                SourceDepositNumber = inputRequestModel.SourceDepNum,
                SpecialNumber = inputRequestModel.TransactionBillNumber,
                DestinationIBAN = inputRequestModel.DestinationIban,
                FullName = inputRequestModel.ReceiverFullName,
                Description = inputRequestModel.Description,
                Branch = currentBranch,
                IsNewPaya = false
            };
            dispatcherMessage.Transactions.Add(new Transaction<PayaTransaction>(inputRequestModel.TransactionId, dispatcherMessage.ClientId, payaTransaction, TransactionKind.PayaSmartBranch));
        }

        public static void AddIssueTransaction(DispatcherMessage dispatcherMessage, TransferMoneyNewRequestInputRequestModel inputRequestModel, string currentBranch)
        {
            var issueTransaction = new IssueTransaction
            {
                TransactionId = inputRequestModel.TransactionId,
                ClientId = dispatcherMessage.ClientId,
                Amount = inputRequestModel.Amount.ToSafeLong(),
                SrcAccNo = inputRequestModel.DebtorDeposit,
                DestAccList = inputRequestModel.CreditorDeposit,
                Branch = currentBranch
            };
            dispatcherMessage.Transactions.Add(new Transaction<IssueTransaction>(inputRequestModel.TransactionId, dispatcherMessage.ClientId, issueTransaction, TransactionKind.IssueDocumentSmartBranch));
        }

        public static void UpdateTransaction(DispatcherMessage dispatcherMessage, Message message, GeneralVO responseModel, string serviceCode)
        {
            var transaction = dispatcherMessage.Transactions.Last();
            transaction.RsCode = message.RsCode;

            switch (serviceCode)
            {
                //SATNA
                case "register-C2C-message":
                    var satnaTransaction = (SatnaTransaction)transaction.TransactionObject;
                    satnaTransaction.Message = message.FaMessage;
                    satnaTransaction.ErrorCode = responseModel.rsCode;
                    satnaTransaction.IsSuccess = message.RsCode == 1;
                    break;

                //PAYA
                case "register-ct-request":
                    var payaTransaction = (PayaTransaction)transaction.TransactionObject;
                    payaTransaction.Message = message.FaMessage;
                    payaTransaction.ErrorCode = responseModel.rsCode;
                    payaTransaction.IsSuccess = message.RsCode == 1;
                    break;

                //ISSUE
                case "transfer-money-new":
                    var issueTransaction = (IssueTransaction)transaction.TransactionObject;
                    issueTransaction.Message = message.FaMessage;
                    issueTransaction.ErrorCode = responseModel.rsCode;
                    issueTransaction.IsSuccess = message.RsCode == 1;
                    break;

                default:
                    throw new MediatorException("Invalid ServiceCode", 1038);
            }
        }
    }
}
