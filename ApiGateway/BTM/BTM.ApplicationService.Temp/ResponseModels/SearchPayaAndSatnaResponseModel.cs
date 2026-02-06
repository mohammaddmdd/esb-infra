using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Xml.Serialization;
namespace BTM.ApplicationService.Temp.ResponseModels
{
    public class ACHSatnaRequestResultVO
    {
        [XmlElement(ElementName = "endToEndId")]
        public string EndToEndId { get; set; }
        [XmlElement(ElementName = "errorMessage")]
        public string ErrorMessage { get; set; }
        [XmlElement(ElementName = "status")]
        public string Status { get; set; }
        [XmlElement(ElementName = "requestType")]
        public string RequestType { get; set; }
        [XmlElement(ElementName = "transactionId")]
        public string TransactionId { get; set; }
    }

    [XmlRoot(ElementName = "achSatnaRequestResultVOs")]
    public class AchSatnaRequestResultVOs
    {
        [XmlElement(ElementName = "com.fanap.business.ach.valueobjects.ACHSatnaRequestResultVO")]
        public ACHSatnaRequestResultVO ACHSatnaRequestResultVO { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.business.ach.valueobjects.ACHSatnaRequestReturnResultVO")]
    public class ACHSatnaRequestReturnResultVO
    {
        [XmlElement(ElementName = "achSatnaRequestResultVOs")]
        public AchSatnaRequestResultVOs AchSatnaRequestResultVOs { get; set; }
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