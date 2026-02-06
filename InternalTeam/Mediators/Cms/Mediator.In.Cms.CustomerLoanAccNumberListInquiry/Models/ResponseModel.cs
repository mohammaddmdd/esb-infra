using System.Collections.Generic;
using System.Xml.Serialization;

namespace Mediator.In.Cms.CustomerLoanAccNumberListInquiry.Models
{
    public class ResponseModel
    {
        [XmlElement(ElementName = "loanAccNumber")]
        public List<string> LoanAccNumber { get; set; }
        
        [XmlElement(ElementName = "serviceRsCode")]
        public string ServiceRsCode { get; set; }
        
        [XmlElement(ElementName = "serviceRsCodeString")]
        public string ServiceRsCodeString { get; set; }
        
        [XmlElement(ElementName = "message")]
        public string Message { get; set; }
    }
}