using Mediator.Dgt.Pod.CorePlatform.ChequesReceipt.IssueDocument.Shared;

namespace Mediator.Dgt.Pod.CorePlatform.ChequesReceipt.IssueDocument.Models.OutPutRequestModels
{
    public class OutPutDocumentItemRequest
    {

        public bool? IsDebtor { get; set; }

        public string AccountNumber { get; set; }

        public long Amount { get; set; }

        public string DocumentItemType { get; set; }

        public string Comment { get; set; }



        public static OutPutDocumentItemRequest CreateSourceIssue(InputRequest inputRequest)
        {
            if (inputRequest == null)
                return null;

            return new OutPutDocumentItemRequest
            {
                IsDebtor = true,
                AccountNumber = inputRequest.SourceIban,
                DocumentItemType = ConstVariables.DocumentItemTypeDeposit,
                Amount = inputRequest.Amount,
                Comment = $" برداشت از شبا مبدا {inputRequest.SourceIban} بابت وصول چک "
            };
        }

        public static OutPutDocumentItemRequest CreateDestinationIssue(InputRequest inputRequest, string documentItemType)
        {
            if (inputRequest == null)
                return null;

            return new OutPutDocumentItemRequest
            {
                IsDebtor = false,
                AccountNumber = inputRequest.DestinationIban,
                DocumentItemType = documentItemType,
                Amount = inputRequest.Amount,
                Comment = "واریز به حساب واسط وصول چک"
            };
        }


    }
}
