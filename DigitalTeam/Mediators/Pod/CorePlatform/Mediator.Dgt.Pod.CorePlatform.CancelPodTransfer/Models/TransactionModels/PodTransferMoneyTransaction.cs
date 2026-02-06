using ServiceBus.ApiGateway.Core.Business.TransactionModels;

namespace Mediator.Dgt.Pod.CorePlatform.CancelPodTransfer.Models.TransactionModels
{
    [Serializable]
    public class PodTransferMoneyTransaction : TransactionObject
    {
        #region InputProps

        public string SrcUserId { get; set; }

        public decimal? Amount { get; set; }

        public string ToolCode { get; set; }

        public string ToolId { get; set; }

        public string TransactionId { get; set; } 

        public string Description { get; set; }

        public int? ToolCodeType { get; set; }

        public string SrcDepositNumber { get; set; }

        public string SrcToolCode { get; set; }

        public string SrcToolId { get; set; }

        public string DetailType { get; set; }

        public string PaymentId { get; set; }

        #endregion

        #region OutputProps

        public string ReferenceNumber { get; set; }

        public long? ErrorCode { get; set; }

        public long? TransferTransactionId { get; set; }

        public DateTime? RequestDate { get; set; }

        public DateTime? TransferDate { get; set; }

        public string Status { get; set; }

        public string UniqueId { get; set; }

        public string Type { get; set; }

        public DateTime? CancelDate { get; set; }

        public long? UserId { get; set; }

        public long? ProfileUserId { get; set; }

        public string PodDescription { get; set; }

        #endregion

        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        public DateTime? InsertDate { get; set; }

        public static PodTransferMoneyTransaction Create(InputRequest inputRequest)
        {
            return new PodTransferMoneyTransaction()
            {
                SrcUserId = inputRequest.SrcUserId,
                Amount = inputRequest.Amount,
                ToolCode = inputRequest.ToolCode,
                ToolId = inputRequest.ToolId,
                TransactionId = inputRequest.TransactionId,
                Description = inputRequest.Description,
                ToolCodeType = inputRequest.ToolCodeType,
                SrcDepositNumber = inputRequest.SrcDepositNumber,
                SrcToolCode = inputRequest.SrcToolCode,
                SrcToolId = inputRequest.SrcToolId,
                DetailType = inputRequest.DetailType,
                PaymentId = inputRequest.PaymentId,
                InsertDate = inputRequest.InsertDate
            };
        }
    }
}