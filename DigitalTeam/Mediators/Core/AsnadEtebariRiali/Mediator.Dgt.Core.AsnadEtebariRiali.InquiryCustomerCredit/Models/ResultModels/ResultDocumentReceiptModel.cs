using Mediator.Dgt.Core.AsnadEtebariRiali.InquiryCustomerCredit.Models.ResponseModels;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Dgt.Core.AsnadEtebariRiali.InquiryCustomerCredit.Models.ResultModels
{
    public class ResultDocumentReceipt
    {
        public List<ResultDocumentReceiptItem> DocumentReceiptItems { get; set; }

        public static ResultDocumentReceipt Create(ResponseDocumentReceipt data)
        {
            if (data == null)
                return null;

            return new ResultDocumentReceipt()
            {
                DocumentReceiptItems = data.IlcCreditDocumentReceiptVOS?.Select(ResultDocumentReceiptItem.Create).ToList()
            };
        }
    }
}