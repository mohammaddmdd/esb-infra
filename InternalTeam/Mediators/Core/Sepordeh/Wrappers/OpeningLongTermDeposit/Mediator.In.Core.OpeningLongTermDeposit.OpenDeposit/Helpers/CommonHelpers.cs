using Mediator.In.Core.OpeningLongTermDeposit.OpenDeposit.Models;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using System.Threading.Tasks;

namespace Mediator.In.Core.OpeningLongTermDeposit.OpenDeposit.Helpers
{
    public class CommonHelpers
    {
        internal static async Task AddTransaction(DispatcherMessage dispatcherMessage, InputRequestModel inputRequestModel)
        {
            string accessToken = string.Empty;
            if (dispatcherMessage.RequestHeaders.ContainsKey("accessToken"))
                accessToken = dispatcherMessage.RequestHeaders["accessToken"].First();
            var userName = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"];
            var password = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"];
            var currentBranch = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"];

            var openingLongTermDepositTransaction = new OpeningLongTermDepositTransaction
            {
                TransactionId = inputRequestModel.TransactionId,
                CustomerNumber = inputRequestModel.CustomerNumber,
                SignValidationStartDate = inputRequestModel.SignValidationStartDate,
                RelationValidationStartDate = inputRequestModel.RelationValidationStartDate,
                SignValidationEndDate = inputRequestModel.SignValidationEndDate,
                RelationValidationEndDate = inputRequestModel.SignValidationEndDate,
                DeposType = inputRequestModel.DeposType,
                Currency = inputRequestModel.Currency,
                SourceDeposit = inputRequestModel.SourceDepNum,
                DestDeposit = inputRequestModel.DestDeposit,
                Amount = inputRequestModel.Amount,
                MetaData = new
                {
                    AccessToken = accessToken,
                    CoreUserName = userName,
                    CorePassword = password,
                    CurrentBranch = currentBranch,
                }.ToJson(),
            };
            dispatcherMessage.Transactions.Add(new Transaction<OpeningLongTermDepositTransaction>(inputRequestModel.TransactionId, dispatcherMessage.ClientId, openingLongTermDepositTransaction, TransactionKind.OpeningLongTermDeposit));
        }

        internal static void UpdateTransaction(DispatcherMessage dispatcherMessage, OpenIncapableDepositResultModel responseModel, int rsCode, string faMessage, string payaTransactionId = null)
        {
            var transaction = dispatcherMessage.Transactions.Last();
            var openingLongTermDepositTransaction = (OpeningLongTermDepositTransaction)transaction.TransactionObject;
            transaction.RsCode = rsCode;
            openingLongTermDepositTransaction.DepositNumber = responseModel.ResultData?.DepositNumber;
            openingLongTermDepositTransaction.Iban = responseModel.ResultData?.Iban;
            openingLongTermDepositTransaction.ErrorCode = responseModel.RsCode.ToSafeString();
            openingLongTermDepositTransaction.Message = faMessage;
            openingLongTermDepositTransaction.IsSuccess = rsCode == 1;
            if (openingLongTermDepositTransaction.IsSuccess)
            {
                openingLongTermDepositTransaction.PayaTransactionId = payaTransactionId;
            }
        }

        internal static void AddNotificationTransaction(DispatcherMessage dispatcherMessage, OpenIncapableDepositResultModel resultModel)
        {
            var payaInputRequestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<NewPayaInputRequestModel>();
            payaInputRequestModel.DestinationIban = resultModel.ResultData.Iban;
            payaInputRequestModel.IsAutoVerify = true;

            var transactionObject = new NotifTransaction
            {
                Id = payaInputRequestModel.TransactionId,
                Body = payaInputRequestModel.ToJson(),
                NotifKind = NotificationKind.OpenIncapableDeposit,
                RetryCount = 0
            };
            var notifObject = new Transaction<NotifTransaction>(payaInputRequestModel.TransactionId, dispatcherMessage.ClientId, transactionObject, TransactionKind.Notification);
            dispatcherMessage.Transactions.Last().RsCode = resultModel.RsCode;
            notifObject.RsCode = 1;
            dispatcherMessage.Transactions.Add(notifObject);
        }
    }
}
