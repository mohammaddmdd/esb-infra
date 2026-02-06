using System.Xml.Serialization;

namespace Test.Unit.Mediators.Core.Sepordeh.GroupPaymentValidateFileChecksum.Models
{
    [XmlRoot(ElementName = "com.fanap.business.deposit.service.valueobjects.GroupPaymentValidateFileChecksumVO")]
    public class ResponseModelTest
    {
        [XmlElement(ElementName = "fileName")]
        public string FileName { get; set; }
        [XmlElement(ElementName = "isValidChecksum")]
        public string IsValidChecksum { get; set; }
        [XmlElement(ElementName = "rsCode")]
        public string RsCode { get; set; }
        [XmlElement(ElementName = "transactionCode")]
        public string TransactionCode { get; set; }
        [XmlElement(ElementName = "otherValues")]
        public object OtherValues { get; set; }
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
