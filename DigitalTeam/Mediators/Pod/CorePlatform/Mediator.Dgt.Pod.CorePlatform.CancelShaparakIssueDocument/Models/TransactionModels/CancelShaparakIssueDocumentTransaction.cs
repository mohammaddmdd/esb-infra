using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using System;

namespace Mediator.Dgt.Pod.CorePlatform.CancelShaparakIssueDocument.Models.TransactionModels
{
    public class CancelShaparakIssueDocumentTransaction : TransactionObject
    {
        public string TransactionNumber { get; set; }

        public string TransactionId { get; set; }

        public string SourceDepositNumber { get; set; }

        public decimal Amount { get; set; }

        public string WorkingDate { get; set; }

        public int TransactionTypeCodes { get; set; }

        public string MerchantBankId { get; set; }

        public string Terminal { get; set; }

        public int? BranchCode { get; set; }

        public string Description { get; set; }

        public string SourceDocumentItemDescription { get; set; }

        public string DestinationDocumentItemDescription { get; set; }

        public string LocalTransactionDate { get; set; }

        public string LocalTransactionTime { get; set; }

        public string CardNumber { get; set; }

        public string DestinationDepositNumber { get; set; }

        public int? IssueDocumentTransactionType { get; set; }

        #region Response
        public string IssuanceDate { get; set; }

        public string CurrencyCode { get; set; }

        #endregion

        #region ESB
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public DateTime InsertDate { get; set; }

        public string ErrorCode { get; set; }

        public string TransactionType { get; set; }

        public string Message { get; set; }

        public string RequestZone { get; set; }

        public string ReferenceNumber { get; set; }
        #endregion

        public static CancelShaparakIssueDocumentTransaction Create(InputRequest inputRequest)
        {
            return new CancelShaparakIssueDocumentTransaction
            {
                TransactionNumber = inputRequest.TransactionNumber,
                TransactionId = inputRequest.TransactionId,
                SourceDepositNumber = inputRequest.SourceDepositNumber,
                Amount = inputRequest.Amount,
                BranchCode = inputRequest.BranchCode,
                CardNumber = inputRequest.CardNumber,
                Description = inputRequest.Description,
                DestinationDepositNumber = inputRequest.DestinationDepositNumber,
                DestinationDocumentItemDescription = inputRequest.DestinationDocumentItemDescription,
                LocalTransactionDate = inputRequest.LocalTransactionDate,
                LocalTransactionTime = inputRequest.LocalTransactionTime,
                MerchantBankId = inputRequest.MerchantBankId,
                Terminal = inputRequest.Terminal,
                WorkingDate = inputRequest.WorkingDate,
                TransactionTypeCodes = inputRequest.TransactionTypeCodes,
                SourceDocumentItemDescription = inputRequest.SourceDocumentItemDescription,
                IssueDocumentTransactionType = inputRequest.TransactionType,
                InsertDate = inputRequest.InsertDate
            };
        }
    }
}
