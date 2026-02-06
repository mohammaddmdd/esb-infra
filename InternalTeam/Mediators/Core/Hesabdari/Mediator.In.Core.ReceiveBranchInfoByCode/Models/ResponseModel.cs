using System.Xml.Serialization;

namespace Mediator.In.Core.ReceiveBranchInfoByCode.Models
{
    [XmlRoot(ElementName = "com.fanap.business.management.valueobjects.ReceiveBranchInfoServiceResultVO")]
    public class ResponseModel
    {
        [XmlElement(ElementName = "receiveBranchInfoServiceVO")]
        public Receivebranchinfoservicevo ReceiveBranchinfoService { get; set; }
        [XmlElement(ElementName = "rsCode")]
        public string RsCode { get; set; }
        [XmlElement(ElementName = "transactionCode")]
        public string TransactionCode { get; set; }
        [XmlElement(ElementName = "otherValues")]
        public Othervalues Othervalues { get; set; }
        [XmlElement(ElementName = "errorMessage")]
        public string ErrorMessage { get; set; }
        [XmlElement(ElementName = "responseTimeMillis")]
        public string ResponseTimeMillis { get; set; }
        [XmlElement(ElementName = "requestDateTime")]
        public string RequestDatetime { get; set; }
        [XmlElement(ElementName = "responseDateTime")]
        public string ResponseDatetime { get; set; }
    }

    
    public class Receivebranchinfoservicevo
    {
        [XmlElement(ElementName = "branchCode")]
        public string Branchcode { get; set; }
        [XmlElement(ElementName = "branchName")]
        public string BranchName { get; set; }
        [XmlElement(ElementName = "address")]
        public string Address { get; set; }
        [XmlElement(ElementName = "phoneNumber")]
        public string PhoneNumber { get; set; }
        [XmlElement(ElementName = "fax")]
        public string Fax { get; set; }

    }

    public class Othervalues
    {
        [XmlElement(ElementName = "errorMessage")]
        public string ErrorMessage { get; set; }
        [XmlElement(ElementName = "responseTimeMillis")]
        public string ResponseTimeMillis { get; set; }
        [XmlElement(ElementName = "requestDateTime")]
        public string RequestDatetime { get; set; }
        [XmlElement(ElementName = "responseDateTime")]
        public string ResponseDatetime { get; set; }
    }
}
 