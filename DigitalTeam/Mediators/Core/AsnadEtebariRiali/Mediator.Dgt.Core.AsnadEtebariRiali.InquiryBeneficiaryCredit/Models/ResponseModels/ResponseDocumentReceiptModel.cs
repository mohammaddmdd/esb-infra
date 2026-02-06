using System.Collections.Generic;
using System.Xml.Serialization;

namespace Mediator.Dgt.Core.AsnadEtebariRiali.InquiryBeneficiaryCredit.Models.ResponseModels
{
    [XmlRoot(ElementName = "ilcCreditDocumentReceiptVOS")]
    public class ResponseDocumentReceipt
    {
        [XmlElement(ElementName = "com.fanap.business.lc.valueobjects.ilccredit.IlcCreditDocumentReceiptVO")]
        public List<ResponseDocumentReceiptItem> IlcCreditDocumentReceiptVO { get; set; }
    }
}
