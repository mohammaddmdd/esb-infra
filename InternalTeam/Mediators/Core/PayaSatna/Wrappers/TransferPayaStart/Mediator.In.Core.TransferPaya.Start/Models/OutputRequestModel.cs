using Mediator.In.Core.TransferPaya.Start.Helpers;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.In.Core.TransferPaya.Start.Models
{
    public class OutputRequestModel
    {

        public static byte[] InquiryPodAccountRequestCreate(InputRequestModel requestModel)
        {
            return new InquiryPodAccountInputRequestModel
            {
                DepositNumber = requestModel.DestinationIban,
            }.ToJson().ConvertToBytes();
        }

        public static byte[] CompleteSettlementRequestCreate(InputRequestModel inputRequestModel, string sourceDepositType, string podToken = null)
        {
            return new CompleteSettlementRequestModel
            {
                UserId = inputRequestModel.UserId,
                Currency = "IRR",
                ToolCode = "SETTLEMENT_TOOL_PAYA",
                TransactionId = inputRequestModel.TransactionId,
                SourceDepositNumber = sourceDepositType == "Deposite" ? inputRequestModel.SourceDepNum : null,
                SourceIban = sourceDepositType == "Iban" ? inputRequestModel.SourceDepNum : null,
                Amount = inputRequestModel.Amount,
                FirstName = inputRequestModel.RecieverFullName,
                LastName = inputRequestModel.RecieverFullName,
                PaymentId = inputRequestModel.TransactionBillNumber,
                Description = inputRequestModel.Description,
                DestinationToolId = inputRequestModel.DestinationIban,
                AutoVerify = inputRequestModel.IsAutoVerify,
                ReturnDepositNumber = inputRequestModel.SenderReturnDepositNumber,
                PodToken = podToken,
                GuildCode = inputRequestModel.GuildCode,
                Wallet = inputRequestModel.Wallet,
                //ToolId = "TRANSFER_TOOL_PAYA"
                DetailType = CommonHelper.GetCompleteSettlementDetailType(inputRequestModel.DetailType)
            }.ToJson().ConvertToBytes();
        }
    }
}
