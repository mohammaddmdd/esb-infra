using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using Type = Mediator.Dgt.Pod.CorePlatform.CompleteSettlement.Shared.SettlementType;

namespace Mediator.Dgt.Pod.CorePlatform.CompleteSettlement.Models.TransactionModels
{
    public class CompleteSettlementTransaction : TransactionObject
    {
        #region InputRequest

        public string UserId { get; set; }

        public string SourceToolId { get; set; }

        public decimal? Amount { get; set; }

        public string ToolCode { get; set; }

        public string DestinationToolId { get; set; }

        public string PaymentId { get; set; }

        public string BranchCode { get; set; }

        public string DetailType { get; set; }

        #endregion

        #region Response

        public long? SettlementId { get; set; }

        public string ReferenceNumber { get; set; }

        public string SettlementStatus { get; set; }

        public DateTime? DoneDate { get; set; }

        #endregion

        public string TransactionId { get; set; }

        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string InsertDate { get; set; }

        public string ErrorCode { get; set; }

        public string TransactionType { get; set; }

        public string Message { get; set; }

        public string RequestZone { get; set; }

        public string SettlementType { get; set; }


        public static CompleteSettlementTransaction Create(InputRequest inputRequest, string transactionId, bool isBranch, string toolCode)
        {
            return new CompleteSettlementTransaction
            {
                TransactionId = transactionId,
                Amount = inputRequest.Amount,
                DestinationToolId = inputRequest.DestinationToolId,
                PaymentId = inputRequest.PaymentId,
                UserId = inputRequest.UserId,
                ToolCode = toolCode,
                SourceToolId = !string.IsNullOrWhiteSpace(inputRequest.SourceDepositNumber) ? inputRequest.SourceDepositNumber :
                               !string.IsNullOrWhiteSpace(inputRequest.SourceIban) ? inputRequest.SourceIban :
                               !string.IsNullOrWhiteSpace(inputRequest.SourceCardNumber) ? inputRequest.SourceCardNumber : null,
                BranchCode = inputRequest.BranchCode,
                SettlementType = isBranch ? Type.Branch.ToString() : Type.Complete.ToString(),
                DetailType = inputRequest.DetailType
            };
        }
    }
}