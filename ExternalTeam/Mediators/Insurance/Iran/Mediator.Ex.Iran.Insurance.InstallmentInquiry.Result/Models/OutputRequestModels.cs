using Mediator.Ex.Iran.Insurance.InstallmentInquiry.Result.Models.SubModels;
using System.Collections.Generic;

namespace Mediator.Ex.Iran.Insurance.InstallmentInquiry.Result.Models
{
    public class OutputRequest
    {        
        public string TransactionId { get; set; }

        public string DocumentTitle { get; set; }

        public bool ShowDocumentNumber { get; set; }

        public List<DocumentItemModel> DocumentItem { get; set; }

        public static OutputRequest Set(string trxId, string documentTitle, List<DocumentItemModel> documentItems)
        {
            return new OutputRequest()
            {                
                TransactionId = trxId,
                DocumentTitle = documentTitle,
                DocumentItem = documentItems,
                ShowDocumentNumber = true
            };
        }
    }
}
