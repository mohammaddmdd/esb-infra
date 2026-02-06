using Mediator.In.Core.CashingCheque.Models;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;

namespace Mediator.In.Core.CashingCheque.Helpers
{
    public static class CommonHelpers
    {
        public static void CustomerJoins(List<Customer> customer, out string nationalityIdentifier, out string shahabCode, out string customerType)
        {

            nationalityIdentifier = string.Empty;
            shahabCode = string.Empty;
            customerType = string.Empty;

            if (customer != null && customer.Any(x => !string.IsNullOrWhiteSpace(x.NationalCode)))
                nationalityIdentifier = string.Join("#", customer.Select(x => x.NationalCode));

            if (customer != null && customer.Any(x => !string.IsNullOrWhiteSpace(x.ShahabCode)))
                shahabCode = string.Join("#", customer.Select(c => c.ShahabCode));

            if (customer != null && customer.Any(x => !string.IsNullOrWhiteSpace(x.CustomerType)))
                customerType = string.Join("#", customer.Select(x => x.CustomerType));
        }
        internal static async Task<GetTranasctionModel> AddTransaction(DispatcherMessage dispatcherMessage, InputRequestModel inputRequestModel)
        {
            string accessToken = string.Empty;
            if (dispatcherMessage.RequestHeaders.ContainsKey("accessToken"))
                accessToken = dispatcherMessage.RequestHeaders["accessToken"].First();
            var userName = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"];
            var password = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"];
            var currentBranch = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"];

            var getTransactionModel = await dispatcherMessage.GetTransactionIdVer02(inputRequestModel.TransactionId);
            if (!getTransactionModel.IsSuccess)
            {
                throw new MediatorException("Check input TransactionId or BTS", getTransactionModel.RsCode);
            }
            var cashingChequeTransaction = new CashingChequeTransaction
            {
                TransactionId = getTransactionModel.TransactionId,
                DueDate = inputRequestModel.DueDate,
                SayadId = inputRequestModel.SayadId,
                HolderIban = inputRequestModel.HolderIban,
                DepositNumber = inputRequestModel.DepositNumber,
                Amount = inputRequestModel.Amount,
                MetaData = new
                {
                    AccessToken = accessToken,
                    CoreUserName = userName,
                    CorePassword = password,
                    CurrentBranch = currentBranch,
                }.ToJson(),

            };
            dispatcherMessage.Transactions.Add(new Transaction<CashingChequeTransaction>(getTransactionModel.TransactionId, dispatcherMessage.ClientId, cashingChequeTransaction, TransactionKind.CashingCheque));
            return getTransactionModel;
        }

        internal static void UpdateTransaction(DispatcherMessage dispatcherMessage, GeneralVO responseModel, Message message)
        {
            var transaction = dispatcherMessage.Transactions.Last();
            var cashingChequeTransaction = (CashingChequeTransaction)transaction.TransactionObject;
            transaction.RsCode = message.RsCode;
            cashingChequeTransaction.ErrorCode = responseModel.rsCode;
            cashingChequeTransaction.Message = message.FaMessage;
            cashingChequeTransaction.IsSuccess = message.RsCode == 1;
        }
    }
}
