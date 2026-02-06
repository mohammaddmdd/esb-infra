using System.Xml.Serialization;

namespace Mediator.Dgt.Core.AsnadEtebariRiali.InquiryBeneficiaryCredit.Models.ResponseModels
{
    [XmlRoot(ElementName = "com.fanap.business.lc.valueobjects.ilccredit.IlcCreditDocumentReceiptVO")]
    public class ResponseDocumentReceiptItem
    {
        [XmlElement(ElementName = "amountOfDocuments")]
        public decimal? AmountOfDocuments { get; set; }

        [XmlElement(ElementName = "receiptDate")]
        public string ReceiptDate { get; set; }

        [XmlElement(ElementName = "withdrawExpiryDate")]
        public string WithdrawExpiryDate { get; set; }
    }
}
