using System.Collections.Generic;
using System.Xml.Serialization;

namespace Mediator.In.Core.GuaranteeTypeEconomicalSectionByCode.Models
{
    [XmlRoot(ElementName = "com.fanap.service.guarantee.dto.basicinfo.GuaranteeTypeEconomicalSectionExternalVO")]
    public class GuaranteeTypeEconomicalSectionExternalVO
    {
        [XmlElement(ElementName = "id")]
        public string Id { get; set; }

        [XmlElement(ElementName = "name")]
        public string Name { get; set; }

        [XmlElement(ElementName = "code")]
        public string Code { get; set; }
    }

    [XmlRoot(ElementName = "guaranteeTypeEconomicalSectionExternalVOList")]
    public class GuaranteeTypeEconomicalSectionExternalVOList
    {
        [XmlElement(ElementName = "com.fanap.service.guarantee.dto.basicinfo.GuaranteeTypeEconomicalSectionExternalVO")]
        public List<GuaranteeTypeEconomicalSectionExternalVO> GuaranteeTypeEconomicalSectionExternalVO { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.service.guarantee.dto.basicinfo.GuaranteeTypeEconomicalSectionByCodeExternalVO")]
    public class ResponseModel
    {
        [XmlElement(ElementName = "guaranteeTypeEconomicalSectionExternalVOList")]
        public GuaranteeTypeEconomicalSectionExternalVOList GuaranteeTypeEconomicalSectionExternalVOList { get; set; }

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