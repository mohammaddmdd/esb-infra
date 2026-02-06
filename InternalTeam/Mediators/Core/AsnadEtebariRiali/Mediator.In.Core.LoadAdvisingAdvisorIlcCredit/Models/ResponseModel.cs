using System.Collections.Generic;
using System.Xml.Serialization;

namespace Mediator.In.Core.LoadAdvisingAdvisorIlcCredit.Models
{
    [XmlRoot(ElementName = "com.fanap.business.lc.valueobjects.ilccredit.IlcCreditAdvisingAdvisorVO")]
    public class IlcCreditAdvisingAdvisorVO
    {
        [XmlElement(ElementName = "advisorId")]
        public string AdvisorId { get; set; }
        [XmlElement(ElementName = "advisorCode")]
        public string AdvisorCode { get; set; }
        [XmlElement(ElementName = "advisorName")]
        public string AdvisorName { get; set; }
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
    public class ResponseModel
    {
        [XmlElement(ElementName = "com.fanap.business.lc.valueobjects.ilccredit.IlcCreditAdvisingAdvisorVO")]
        public List<IlcCreditAdvisingAdvisorVO> IlcCreditAdvisingAdvisorVO { get; set; }
    }
}

