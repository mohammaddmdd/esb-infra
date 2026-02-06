using Mediator.Ex.Pod.PodTransfer.Models.Shared;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using System;
using Mediator.Ex.Pod.PodTransfer.Helper;
using Microsoft.Extensions.Logging;
using Mediator.Ex.Pod.PodTransfer.Models.InputRequestModels;

namespace Mediator.Ex.Pod.PodTransfer.Models.TransactionalModels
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

        public PodTransferMoneyExtraInfoTransaction ExtraInfo { get; set; }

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

        internal static PodTransferMoneyTransaction Create(InputRequestBase inputRequest,string detailType, ILogger logger)
        {
            return new PodTransferMoneyTransaction()
            {
                SrcUserId = inputRequest.SrcUserId,
                Amount = inputRequest.Amount.ToSafeDecimal(),
                ToolCode = inputRequest.ToolCode,
                ToolId = inputRequest.ToolId,
                TransactionId = inputRequest.TransactionId,
                Description = inputRequest.Description,
                ToolCodeType = (int)inputRequest.ToolCode.CalculateToolCodeType(logger),
                SrcDepositNumber = inputRequest.SrcDepositNumber,
                SrcToolCode = inputRequest.SrcToolCode,
                SrcToolId = inputRequest.SrcToolId,
                DetailType = detailType,
                PaymentId = inputRequest.PaymentId,
                ExtraInfo = (inputRequest.ExtraInfo != null && inputRequest.ToolCode == "TRANSFER_TOOL_PAYA") ? PodTransferMoneyExtraInfoTransaction.Create(inputRequest) : null
            };
        }

        //internal static PodTransferMoneyTransaction Create(InputRequestVersion inputRequest, ILogger logger)
        //{
        //    return new PodTransferMoneyTransaction()
        //    {
        //        SrcUserId = inputRequest.SrcUserId,
        //        Amount = inputRequest.Amount.ToSafeDecimal(),
        //        ToolCode = inputRequest.ToolCode,
        //        ToolId = inputRequest.ToolId,
        //        TransactionId = inputRequest.TransactionId,
        //        Description = inputRequest.Description,
        //        ToolCodeType = (int)inputRequest.ToolCode.CalculateToolCodeType(logger),
        //        SrcDepositNumber = inputRequest.SrcDepositNumber,
        //        SrcToolCode = inputRequest.SrcToolCode,
        //        SrcToolId = inputRequest.SrcToolId,
        //        DetailType = inputRequest.DetailType,
        //        PaymentId = inputRequest.PaymentId,
        //        ExtraInfo = null
        //    };
        //}
    }
}
