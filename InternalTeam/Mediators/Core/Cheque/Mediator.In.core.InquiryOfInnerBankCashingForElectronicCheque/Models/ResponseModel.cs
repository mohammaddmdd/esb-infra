using System.Xml.Serialization;

namespace Mediator.In.core.InquiryOfInnerBankCashingForElectronicCheque.Models
{
    [XmlRoot(ElementName = "com.fanap.business.deposit.valueobjects.cheque.chakad.innerBankCashing.ChakadInnerBankCashingInquiryResponseVO")]
    public class ChakadInnerBankCashingInquiryResponseVO
    {
        [XmlElement(ElementName = "status")]
        public string Status { get; set; }
        [XmlElement(ElementName = "rejectReason")]
        public string RejectReason { get; set; }
        [XmlElement(ElementName = "rsCode")]
        public string RsCode { get; set; }
        [XmlElement(ElementName = "transactionCode")]
        public string TransactionCode { get; set; }
        [XmlElement(ElementName = "otherValues")]
        public string OtherValues { get; set; }
        [XmlElement(ElementName = "errorMessage")]
        public string ErrorMessage { get; set; }
        [XmlElement(ElementName = "responseTimeMillis")]
        public string ResponseTimeMillis { get; set; }
        [XmlElement(ElementName = "requestDateTime")]
        public string RequestDateTime { get; set; }
        [XmlElement(ElementName = "responseDateTime")]
        public string ResponseDateTime { get; set; }
    }
}