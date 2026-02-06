using Mediator.In.Core.SelfCallCompleteSettlement.Helpers;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using static Azure.Core.HttpHeader;

namespace Mediator.In.Core.SelfCallCompleteSettlement.Models
{
    public class OutputRequestModel
    {
        public string TransactionId { get; set; }
        public long Amount { get; set; }
        public string DestinationToolId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string PaymentId { get; set; }
        public string Description { get; set; }
        public string SourceDepositNumber { get; set; }
        public string SourceIban { get; set; }
        public bool? AutoVerify { get; set; }
        public string ToolCode { get; set; }
        public string Currency { get; set; }
        public string UserId { get; set; }
        public string ReturnDepositNumber { get; set; }
        public string PodToken { get; set; }
        public string GuildCode { get; set; }
        public string Wallet { get; set; }
        public string DetailType { get; set; }


        public static byte[] Create(InputRequestModel inputRequestModel, string sourceDepositNumber, string sourceIban, string senderReturnDepositNumber, string currency, string podToken = null)
        {
            string destinationToolId;
            if (!string.IsNullOrWhiteSpace(inputRequestModel.DestinationDepNum))
            {
                destinationToolId = inputRequestModel.DestinationDepNum;
            }
            else
            {
                destinationToolId = inputRequestModel.DestionationDepNum;
            }

            return new OutputRequestModel
            {
                TransactionId = inputRequestModel.TransactionId,
                Amount = inputRequestModel.Amount,
                DestinationToolId = destinationToolId,
                FirstName = inputRequestModel.RecieverName,
                LastName = inputRequestModel.RecieverLastname,
                PaymentId = inputRequestModel.TransactionBillNumber,
                Description = inputRequestModel.Description,
                SourceDepositNumber = sourceDepositNumber,
                SourceIban = sourceIban,
                AutoVerify = inputRequestModel.IsAutoVerify,
                ToolCode = "SETTLEMENT_TOOL_SATNA",
                Currency = currency,
                UserId = inputRequestModel.UserId,
                ReturnDepositNumber = senderReturnDepositNumber, 
                PodToken = podToken,
                GuildCode = inputRequestModel.GuildCode,
                Wallet = inputRequestModel.Wallet,
                DetailType = CommonHelper.GetCompleteSettlementDetailType(inputRequestModel.DetailType)
            }.ToJson().ConvertToBytes();
        }
    }
}