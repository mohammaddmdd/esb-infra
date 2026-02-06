using System.Xml.Serialization;

namespace Mediator.In.Core.GuaranteeFileInfo.Models
{
    [XmlRoot(ElementName = "com.fanap.service.guarantee.dto.file.GuaranteeFileIssueDemandContractExtraInfoExternalVO")]
    public class ResponseModel
    {
        [XmlElement(ElementName = "guaranteeTypeTitle")]
        public string GuaranteeTypeTitle { get; set; }
        [XmlElement(ElementName = "interest")]
        public string Interest { get; set; }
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