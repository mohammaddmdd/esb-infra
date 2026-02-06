using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Xml.Serialization;

namespace Mediator.In.Core.InquiryLightDocument.Models
{


    [XmlRoot(ElementName = "com.fanap.business.gl.valueobjects.LightDocumentRequestResponseVO")]
    public class LightDocumentRequestResponseVO
    {
        [XmlElement(ElementName = "documentNumber")]
        public string DocumentNumber { get; set; }
        [XmlElement(ElementName = "transactionCode")]
        public string TransactionCode { get; set; }
        [XmlElement(ElementName = "transactionId")]
        public string TransactionId { get; set; }
    }

    [XmlRoot(ElementName = "lightDocumentRequestResponseVOs")]
    public class LightDocumentRequestResponseVOs
    {
        [XmlElement(ElementName = "com.fanap.business.gl.valueobjects.LightDocumentRequestResponseVO")]
        public List<LightDocumentRequestResponseVO> LightDocumentRequestResponseVO { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.business.gl.valueobjects.LightDocumentVO")]
    public class LightDocumentVO
    {
        [XmlElement(ElementName = "lightDocumentRequestResponseVOs")]
        public LightDocumentRequestResponseVOs LightDocumentRequestResponseVOs { get; set; }
        [XmlElement(ElementName = "rsCode")]
        public string RsCode { get; set; }
        [XmlElement(ElementName = "transactionCode")]
        public string TransactionCode { get; set; }
        [XmlElement(ElementName = "otherValues")]
        public otherValues OtherValues { get; set; }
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
