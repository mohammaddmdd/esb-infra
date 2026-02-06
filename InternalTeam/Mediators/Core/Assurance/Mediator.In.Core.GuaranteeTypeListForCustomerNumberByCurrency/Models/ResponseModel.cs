using System;
using System.Xml.Serialization;
using System.Collections.Generic;

namespace Mediator.In.Core.GuaranteeTypeListForCustomerNumberByCurrency.Models
{
    [XmlRoot(ElementName = "com.fanap.service.guarantee.dto.basicinfo.GuaranteeTypeExternalVO")]
    public class GuaranteeTypeExternalVO
    {
        [XmlElement(ElementName = "code")]
        public string Code { get; set; }
        [XmlElement(ElementName = "title")]
        public string Title { get; set; }
        [XmlElement(ElementName = "isExportGuaranteeType")]
        public string IsExportGuaranteeType { get; set; }
        [XmlElement(ElementName = "isImportGuaranteeType")]
        public string IsImportGuaranteeType { get; set; }
        [XmlElement(ElementName = "isRialGuaranteeType")]
        public string IsRialGuaranteeType { get; set; }
        [XmlElement(ElementName = "isGovernmentalPracticalType")]
        public string IsGovernmentalPracticalType { get; set; }
        [XmlElement(ElementName = "isNongovernmentalPracticalType")]
        public string IsNongovernmentalPracticalType { get; set; }
        [XmlElement(ElementName = "isCustomsPracticalType")]
        public string IsCustomsPracticalType { get; set; }
        [XmlElement(ElementName = "isMutual")]
        public string IsMutual { get; set; }
        [XmlElement(ElementName = "isThirdPartEnabled")]
        public string IsThirdPartEnabled { get; set; }
    }

    [XmlRoot(ElementName = "guaranteeTypeCurrencyExternalVOList")]
    public class GuaranteeTypeCurrencyExternalVOList
    {
        [XmlElement(ElementName = "com.fanap.service.guarantee.dto.basicinfo.GuaranteeTypeExternalVO")]
        public List<GuaranteeTypeExternalVO> GuaranteeTypeExternalVO { get; set; }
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