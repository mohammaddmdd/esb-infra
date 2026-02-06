using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using System;

namespace Mediator.Ex.Pod.TransferList.Models.TransactionalModels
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

        public string PodDescription { get; set; }
        #endregion
        public bool IsSuccess { get; set; }

        public string Message { get; set; }
    }
}
