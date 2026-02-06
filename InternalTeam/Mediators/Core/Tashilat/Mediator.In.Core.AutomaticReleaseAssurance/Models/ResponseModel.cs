using System.Xml.Serialization;

namespace Mediator.In.Core.AutomaticReleaseAssurance.Models
{
    [XmlRoot(ElementName = "com.fanap.business.cmplexpenditure.valueobjects.servicevo.assurance.ReleaseAssuranceServiceVO")]
    public class ResponseModel
    {
        [XmlElement(ElementName = "message")]
        public string Message { get; set; }

        [XmlElement(ElementName = "isEscrowed")] 
        public bool? IsEscrowed { get; set; }
        
        [XmlElement(ElementName = "isReleased")]
        public bool? IsReleased { get; set; }
       
        [XmlElement(ElementName = "needEscrow")]
        public bool? NeedEscrow { get; set; }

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