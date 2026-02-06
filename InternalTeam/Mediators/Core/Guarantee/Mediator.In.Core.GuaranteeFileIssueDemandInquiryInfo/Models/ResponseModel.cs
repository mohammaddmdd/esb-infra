using System.Xml.Serialization;

namespace Mediator.In.Core.GuaranteeFileIssueDemandInquiryInfo.Models
{
    [XmlRoot(ElementName = "com.fanap.service.guarantee.dto.file.GuaranteeFileIssueDemandInquiryInfoExternalVO")]
    public class ResponseModel
    {
        [XmlElement(ElementName = "demandIdentifier")]
        public string DemandIdentifier { get; set; }

        [XmlElement(ElementName = "demandStatus")]
        public string DemandStatus { get; set; }

        [XmlElement(ElementName = "guaranteeFileNumber")]
        public string GuaranteeFileNumber { get; set; }

        [XmlElement(ElementName = "guaranteeFileStatus")]
        public string GuaranteeFileStatus { get; set; }

        [XmlElement(ElementName = "guaranteeFileIssueDate")]
        public string GuaranteeFileIssueDate { get; set; }

        [XmlElement(ElementName = "guaranteeFileExpireDate")]
        public string GuaranteeFileExpireDate { get; set; }

        [XmlElement(ElementName = "demandLastReturnCode")]
        public string DemandLastReturnCode { get; set; }

        [XmlElement(ElementName = "sepamCode")]
        public string SepamCode { get; set; }

        [XmlElement(ElementName = "customId")]
        public string CustomId { get; set; }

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