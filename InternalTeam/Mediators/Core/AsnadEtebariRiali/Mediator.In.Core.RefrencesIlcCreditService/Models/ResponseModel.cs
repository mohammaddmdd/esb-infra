using System;
using System.Xml.Serialization;
using System.Collections.Generic;

namespace Mediator.In.Core.RefrencesIlcCreditService.Models
{
    [XmlRoot(ElementName = "com.fanap.business.lc.valueobjects.ilccredit.IlcCreditRefrencesVO")]
    public class IlcCreditRefrencesVO
    {
        [XmlElement(ElementName = "groupNumber")]
        public string GroupNumber { get; set; }
        [XmlElement(ElementName = "name")]
        public string Name { get; set; }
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
        [XmlElement(ElementName = "com.fanap.business.lc.valueobjects.ilccredit.IlcCreditRefrencesVO")]
        public List<IlcCreditRefrencesVO> IlcCreditRefrencesVO { get; set; }
    }

}
