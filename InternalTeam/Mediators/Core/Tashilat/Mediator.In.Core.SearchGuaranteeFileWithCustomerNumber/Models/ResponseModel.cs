using System.Xml.Serialization;
using System.Collections.Generic;

namespace Mediator.In.Core.SearchGuaranteeFileWithCustomerNumber.Models
{
    [XmlRoot(ElementName = "ir.dotin.guarantee.dto.GuaranteeFileDataVo")]
    public class GuaranteeFileDataVo
    {
        [XmlElement(ElementName = "guaranteeFileAmount")]
        public string GuaranteeFileAmount { get; set; }
        [XmlElement(ElementName = "currency")]
        public string Currency { get; set; }
        [XmlElement(ElementName = "status")]
        public string Status { get; set; }
        [XmlElement(ElementName = "guaranteeFileCode")]
        public string GuaranteeFileCode { get; set; }
        [XmlElement(ElementName = "guaranteePracticalType")]
        public string GuaranteePracticalType { get; set; }
        [XmlElement(ElementName = "issueDate")]
        public string IssueDate { get; set; }
        [XmlElement(ElementName = "expireDate")]
        public string ExpireDate { get; set; }
    }

    [XmlRoot(ElementName = "guaranteeFileDataVOList")]
    public class GuaranteeFileDataVOList
    {
        [XmlElement(ElementName = "ir.dotin.guarantee.dto.GuaranteeFileDataVo")]
        public List<GuaranteeFileDataVo> GuaranteeFileDataVo { get; set; }
    }

    [XmlRoot(ElementName = "ir.dotin.guarantee.dto.GuaranteeFileDataListVO")]
    public class ResponseModel
    {
        [XmlElement(ElementName = "allMatchItemsNumber")]
        public string AllMatchItemsNumber { get; set; }
        [XmlElement(ElementName = "guaranteeFileDataVOList")]
        public GuaranteeFileDataVOList GuaranteeFileDataVOList { get; set; }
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
