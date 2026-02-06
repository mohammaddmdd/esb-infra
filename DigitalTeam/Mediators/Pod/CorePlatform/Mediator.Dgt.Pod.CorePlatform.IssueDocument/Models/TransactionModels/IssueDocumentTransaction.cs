using ServiceBus.ApiGateway.Core.Business.TransactionModels;

namespace Mediator.Dgt.Pod.CorePlatform.IssueDocument.Models.TransactionModels
{
    public class IssueDocumentTransaction : TransactionObject
    {
        #region InputRequest

        public string SourceDepositNumber { get; set; }

        public decimal Amount { get; set; }

        public string WorkingDate { get; set; }

        public int TransactionTypeCodes { get; set; }

        public int? DestTransactionTypeCodes { get; set; }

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

        #endregion

        #region Response
        public string IssuanceDate { get; set; }

        public string CurrencyCode { get; set; }

        public string TransactionNumber { get; set; }

        #endregion


        public string TransactionId { get; set; }

        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string InsertDate { get; set; }

        public string ErrorCode { get; set; }

        public string TransactionType { get; set; }

        public string Message { get; set; }

        public string RequestZone { get; set; }

        public string ReferenceNumber { get; set; }


        public static IssueDocumentTransaction Create(InputRequest inputRequest, string transactionId)
        {
            return new IssueDocumentTransaction
            {
                SourceDepositNumber = inputRequest.SourceDepositNumber,
                TransactionId = transactionId,
                Amount = inputRequest.Amount,
                WorkingDate = inputRequest.WorkingDate,
                TransactionTypeCodes = inputRequest.SourceTransactionTypeCodes,
                DestTransactionTypeCodes = inputRequest?.DestTransactionTypeCodes,
                MerchantBankId = inputRequest.MerchantBankId,
                Terminal = inputRequest.Terminal,
                BranchCode = inputRequest.BranchCode,
                LocalTransactionDate = inputRequest.LocalTransactionDate,
                LocalTransactionTime = inputRequest.LocalTransactionTime,
                CardNumber = inputRequest.CardNumber,
                DestinationDepositNumber = inputRequest.DestinationDepositNumber,
                Description = inputRequest.Description,
                SourceDocumentItemDescription = inputRequest.SourceDocumentItemDescription,
                DestinationDocumentItemDescription = inputRequest.DestinationDocumentItemDescription,
                IssueDocumentTransactionType = inputRequest.TransactionType
            };
        }
    }
}
