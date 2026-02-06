using Mediator.Dgt.Pod.CorePlatform.ChequesReceipt.IssueDocument.Models.OutPutRequestModels;

namespace Mediator.Dgt.Pod.CorePlatform.ChequesReceipt.IssueDocument.Models
{
    public class OutPutRequest
    {

        public List<OutPutDocumentItemRequest> DocumentItem { get; set; }

        public string TransactionId { get; set; }


        public string DocumentTitle { get; set; }

        public string TransferBillNumber { get; set; }


        public static OutPutRequest Create(InputRequest inputRequest,
                                         string documentTitle,
                                         OutPutDocumentItemRequest sourceIssue,
                                         OutPutDocumentItemRequest destinationIssue)
        {
            if (inputRequest == null || sourceIssue == null || destinationIssue == null)
                return null;

            var result = new OutPutRequest()
            {
                DocumentTitle = documentTitle,
                TransactionId = inputRequest.TransactionId,
                TransferBillNumber = inputRequest.TransferBillNumber 
                
            };

            result.DocumentItem = new List<OutPutDocumentItemRequest>
            {
                sourceIssue,
                destinationIssue
            };

            return result;
        }

    }


}

