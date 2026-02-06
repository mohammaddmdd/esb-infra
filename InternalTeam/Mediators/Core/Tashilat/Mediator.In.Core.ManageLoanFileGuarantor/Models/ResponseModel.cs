using System;
using System.Xml.Serialization;
using System.Collections.Generic;
namespace Mediator.In.Core.ManageLoanFileGuarantor.Models
{
    [XmlRoot(ElementName = "com.fanap.business.loan.valueobjects.uivo.LoanFileGuarantorInfoVO")]
    public class LoanFileGuarantorInfoVO
    {
        [XmlElement(ElementName = "guarantorName")]
        public string GuarantorName { get; set; }
        [XmlElement(ElementName = "guarantorNumber")]
        public string GuarantorNumber { get; set; }
        [XmlElement(ElementName = "guarantorPercent")]
        public string GuarantorPercent { get; set; }
    }

    [XmlRoot(ElementName = "guarantorsInfoVOList")]
    public class GuarantorsInfoVOList
    {
        [XmlElement(ElementName = "com.fanap.business.loan.valueobjects.uivo.LoanFileGuarantorInfoVO")]
        public List<LoanFileGuarantorInfoVO> LoanFileGuarantorInfoVO { get; set; }
    }

    [XmlRoot(ElementName = "otherValues")]
    public class Othervalues
    {
        [XmlElement(ElementName = "errorMessage")]
        public string Errormessage { get; set; }
        [XmlElement(ElementName = "responseTimeMillis")]
        public string Responsetimemillis { get; set; }
        [XmlElement(ElementName = "requestDateTime")]
        public string Requestdatetime { get; set; }
        [XmlElement(ElementName = "responseDateTime")]
        public string Responsedatetime { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.business.loan.valueobjects.ManageLoanFileGuarantorInfoVO")]
    public class ManageLoanFileGuarantorInfoVO
    {
        [XmlElement(ElementName = "fileNumber")]
        public string FileNumber { get; set; }
        [XmlElement(ElementName = "guarantorsInfoVOList")]
        public GuarantorsInfoVOList GuarantorsInfoVOList { get; set; }
        [XmlElement(ElementName = "rsCode")]
        public string RsCode { get; set; }
        [XmlElement(ElementName = "transactionCode")]
        public string TransactionCode { get; set; }
        [XmlElement(ElementName = "otherValues")]
        public Othervalues OtherValues { get; set; }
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