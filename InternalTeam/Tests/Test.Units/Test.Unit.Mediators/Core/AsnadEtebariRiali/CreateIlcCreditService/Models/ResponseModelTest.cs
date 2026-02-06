using System.Xml.Serialization;

namespace Test.Unit.Mediators.Core.AsnadEtebariRiali.CreateIlcCreditService.Models
{
    [XmlRoot(ElementName = "com.fanap.business.lc.valueobjects.ilccredit.CreateIlcCreditVO")]
    public class CreateIlcCreditVO
    {
        [XmlElement(ElementName = "creditNumber")]
        public string CreditNumber { get; set; }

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

    [XmlRoot(ElementName = "list")]
    public class ResponseModelTest
    {
        [XmlElement(ElementName = "com.fanap.business.lc.valueobjects.ilccredit.CreateIlcCreditVO")]
        public CreateIlcCreditVO CreateIlcCreditVO { get; set; }
    }
}
