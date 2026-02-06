using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Serialization;

namespace Mediator.In.Core.AssuranceTypeIlcCreditService.Models
{
    [XmlRoot(ElementName = "com.fanap.business.lc.valueobjects.ilccredit.IlcCreditAssuranceTypeVO")]
    public class IlcCreditAssuranceTypeVO
    {
        [XmlElement(ElementName = "assuranceId")]
        public long AssuranceId { get; set; }
        [XmlElement(ElementName = "name")]
        public string Name { get; set; }
        [XmlElement(ElementName = "code")]
        public string Code { get; set; }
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
    public class List
    {
        [XmlElement(ElementName = "com.fanap.business.lc.valueobjects.ilccredit.IlcCreditAssuranceTypeVO")]
        public List<IlcCreditAssuranceTypeVO> IlcCreditAssuranceTypeVO { get; set; }
    }
}
