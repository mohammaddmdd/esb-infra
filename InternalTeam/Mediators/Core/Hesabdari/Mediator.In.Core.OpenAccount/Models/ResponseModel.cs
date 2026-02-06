using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Xml.Serialization;

namespace Mediator.In.Core.OpenAccount.Models
{
    [XmlRoot(ElementName = "topic")]
    public class Topic
    {
        [XmlElement(ElementName = "id")]
        public string Id { get; set; }
        [XmlElement(ElementName = "title")]
        public string Title { get; set; }
        [XmlElement(ElementName = "code")]
        public string Code { get; set; }
        [XmlElement(ElementName = "isDebtor")]
        public string IsDebtor { get; set; }
        [XmlElement(ElementName = "UnderLineOrOverlineCode")]
        public string UnderLineOrOverlineCode { get; set; }
        [XmlElement(ElementName = "TypeCode")]
        public string TypeCode { get; set; }
        [XmlElement(ElementName = "HasOppositeAccount")]
        public string HasOppositeAccount { get; set; }
        [XmlElement(ElementName = "NumOfOpennableAccountsCode")]
        public string NumOfOpennableAccountsCode { get; set; }
        [XmlElement(ElementName = "PermanentOrTemporary")]
        public string PermanentOrTemporary { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.business.gl.valueobjects.OpenAccountResponseVO")]
    public class ResponseModel : GeneralVO
    {
        [XmlElement(ElementName = "id")]
        public string Id { get; set; }
        [XmlElement(ElementName = "branchCode")]
        public string BranchCode { get; set; }
        [XmlElement(ElementName = "accountNumber")]
        public string AccountNumber { get; set; }
        [XmlElement(ElementName = "amount")]
        public string Amount { get; set; }
        [XmlElement(ElementName = "title")]
        public string Title { get; set; }
        [XmlElement(ElementName = "topic")]
        public Topic Topic { get; set; }
        [XmlElement(ElementName = "isoCode")]
        public string IsoCode { get; set; }
        [XmlElement(ElementName = "openinngDate")]
        public string OpeninngDate { get; set; }
        [XmlElement(ElementName = "statusCode")]
        public string StatusCode { get; set; }
    }
}