using Mediator.In.Charging.ReserveTransaction.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.In.Charging.ReserveTransaction.Helpers
{
    public class Helper
    {

        public static void AddTokenToHeader(DispatcherMessage dispatcherMessage)
        {
            var billToken = dispatcherMessage.GetExtraValue<string>("BillChargeToken");
            if (!dispatcherMessage.RequestHeaders.ContainsKey("Authorization"))
                dispatcherMessage.RequestHeaders.Add("Authorization", new string[] { billToken });
            else
                dispatcherMessage.RequestHeaders["Authorization"] = new string[] { billToken };
        }

        public static async Task<GetTranasctionModel> AddTransaction(DispatcherMessage dispatcherMessage, OutputRequestModel outputRequestModel)
        {
            var getTransactionModel = await dispatcherMessage.GetTransactionIdVer02(outputRequestModel.TransactionId);
            if (!getTransactionModel.IsSuccess)
            {
                throw new MediatorException("Check input TransactionId or BTS", getTransactionModel.RsCode);
            }
            var transactionObj = new ChargingTransaction
            {
                TransactionId = getTransactionModel.TransactionId,
                ProductId = outputRequestModel.ProductId,
                Guid = outputRequestModel.Guid,
                CompanyCode = outputRequestModel.CompanyCode,
                ChargeCount = outputRequestModel.ChargeCount,
                ChargeAmt = outputRequestModel.ChargeAmt
            };
            dispatcherMessage.Transactions.Add(new Transaction<ChargingTransaction>(getTransactionModel.TransactionId, dispatcherMessage.ClientId, transactionObj, TransactionKind.ReserveCharge));
            return getTransactionModel;
        }

        public static void UpdateTransaction(DispatcherMessage dispatcherMessage, ResponseModel responseModel, Message message)
        {
            var lastTran = dispatcherMessage.Transactions.Last();
            if (lastTran.TransactionObject is ChargingTransaction tranObj)
            {
                tranObj.IsSuccess = message.RsCode == 1;
                tranObj.ErrorCode = responseModel?.RsCode;
                tranObj.Message = responseModel?.Error;
                tranObj.ProductItems = responseModel?.ProductItems;
            }
        }
    }
}
