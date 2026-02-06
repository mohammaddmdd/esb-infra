using Mediator.Dgt.Core.AsnadEtebariRiali.InquiryBeneficiaryCredit.Models.ResponseModels;

namespace Mediator.Dgt.Core.AsnadEtebariRiali.InquiryBeneficiaryCredit.Models.ResultModels
{
    public class ResultDocumentReceiptItem
    {
        public decimal? AmountOfDocuments { get; set; }

        public string ReceiptDate { get; set; }

        public string WithdrawExpiryDate { get; set; }

        public static ResultDocumentReceiptItem Create(ResponseDocumentReceiptItem data)
        {
            if (data == null)
                return null;

            return new ResultDocumentReceiptItem()
            {
                AmountOfDocuments = data.AmountOfDocuments,
                ReceiptDate = data.ReceiptDate,
                WithdrawExpiryDate = data.WithdrawExpiryDate
            };
        }
    }
}
