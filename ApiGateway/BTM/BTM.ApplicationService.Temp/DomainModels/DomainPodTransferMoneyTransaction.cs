using BTM.Domain.PodTransferMoneyTransactions;
using System;
using System.Collections.Generic;
using System.Text;

namespace ServiceBus.ApiGateway.BTM.DomainModels
{
    public class DomainPodTransferMoneyTransaction
    {
        #region InputProps

        public string SrcUserId { get; set; }

        public decimal? Amount { get; set; }

        public string ToolCode { get; set; }

        public string ToolId { get; set; }

        public string Description { get; set; }

        public int? ToolCodeType { get; set; }

        public string SrcDepositNumber { get; set; }

        public string SrcToolCode { get; set; }

        public string SrcToolId { get; set; }

        public string DetailType { get; set; }

        public string PaymentId { get; set; }

        public PodTransferMoneyTransactionExtraInfo ExtraInfo { get; set; }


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
        public string EndPointAddress { get; set; }

        public DateTime? InsertDate { get; set; }
    }
}
