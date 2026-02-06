using ServiceBus.ApiGateway.Core.Business.TransactionModels;

namespace Mediator.Dgt.Pod.CorePlatform.CancelCompleteSettlement.Models.TransactionModels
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

        public DateTime InsertDate { get; set; }

        public string ErrorCode { get; set; }

        public string TransactionType { get; set; }

        public string Message { get; set; }

        public string RequestZone { get; set; }

        public string SettlementType { get; set; }

        public static CompleteSettlementTransaction Create(InputRequest inputRequest)
        {
            return new CompleteSettlementTransaction
            {
                TransactionId = inputRequest.TransactionId,
                Amount = inputRequest.Amount,
                DestinationToolId = inputRequest.DestinationToolId,
                PaymentId = inputRequest.PaymentId,
                UserId = inputRequest.UserId,
                ToolCode = inputRequest.ToolCode,
                SourceToolId = inputRequest.SourceToolId,
                BranchCode = inputRequest.BranchCode,
                SettlementType = inputRequest.SettlementType,
                InsertDate = inputRequest.InsertDate
            };
        }
    }
}