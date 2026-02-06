using System.Xml.Serialization;
using System.Collections.Generic;
namespace Mediator.In.Core.GuaranteeFileCurrencyListByCustomerNumber.Models
{
    [XmlRoot(ElementName = "com.fanap.service.guarantee.dto.basicinfo.GuaranteeTypeCurrencyExternalVO")]
    public class GuaranteeTypeCurrencyExternalVO
    {
        [XmlElement(ElementName = "code")]
        public string Code { get; set; }
        [XmlElement(ElementName = "title")]
        public string Title { get; set; }
    }

    [XmlRoot(ElementName = "guaranteeTypeCurrencyExternalVOList")]
    public class GuaranteeTypeCurrencyExternalVOList
    {
        [XmlElement(ElementName = "com.fanap.service.guarantee.dto.basicinfo.GuaranteeTypeCurrencyExternalVO")]
        public List<GuaranteeTypeCurrencyExternalVO> GuaranteeTypeCurrencyExternalVO { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.service.guarantee.dto.file.GuaranteeFileAvailableCurrencyExternalVO")]
    public class GuaranteeFileAvailableCurrencyExternalVO
    {
        [XmlElement(ElementName = "guaranteeTypeCurrencyExternalVOList")]
        public GuaranteeTypeCurrencyExternalVOList GuaranteeTypeCurrencyExternalVOList { get; set; }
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