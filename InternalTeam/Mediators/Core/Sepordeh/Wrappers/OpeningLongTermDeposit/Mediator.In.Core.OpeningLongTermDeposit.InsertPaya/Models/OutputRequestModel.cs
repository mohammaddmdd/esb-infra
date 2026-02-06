using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.In.Core.OpeningLongTermDeposit.InsertPaya.Models
{
    internal class OutputRequestModel
    {
        public static async void CreatePayaRequestModel(DispatcherMessage dispatcherMessage, InputRequestModel inputRequest, IRequestManager requestManager, string transactionId, string newIban)
        { 
           
            dispatcherMessage.SecondaryBodyBytes = new InputRequestModel()
            {
                Amount = inputRequest.Amount,
                DestinationIban = newIban,
                RecieverFullName = inputRequest.RecieverFullName,
                TransactionDate = inputRequest.TransactionDate,
                SourceDepNum = inputRequest.SourceDepNum,
                Description = inputRequest.Description,
                TransactionId = transactionId,
                IsAutoVerify = false,
                SrcComment = inputRequest.SrcComment,
                DestComment = inputRequest.DestComment,
                TransactionBillNumber = inputRequest.TransactionBillNumber,
                SenderReturnDepositNumber = inputRequest.SenderReturnDepositNumber,
                CustomerNumber = inputRequest.CustomerNumber,
                CommissionDepositNumber = inputRequest.CommissionDepositNumber,
                SourceTMBillNumber = inputRequest.SourceTMBillNumber,
                FullName = inputRequest.FullName,
                TransactionChannelType = inputRequest.TransactionChannelType,
                IsFromBox = inputRequest.IsFromBox,
                IsGroupCT = inputRequest.IsGroupCT,
                UserId = inputRequest.UserId,
                ItemUserMetaData = inputRequest.ItemUserMetaData,
                SystemMetaData = inputRequest.SystemMetaData,
            }.ToSafeJson().ConvertToBytes();
        }
    }
}
