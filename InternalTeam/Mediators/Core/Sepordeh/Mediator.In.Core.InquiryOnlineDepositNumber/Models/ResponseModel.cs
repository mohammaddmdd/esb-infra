using System;
using System.Xml.Serialization;
using System.Collections.Generic;

namespace Mediator.In.Core.InquiryOnlineDepositNumber.Models
{
    [XmlRoot(ElementName = "com.fanap.business.deposit.service.valueobjects.CustomersDepositsInfoVO")]
    public class CustomersDepositsInfoVO 
    {
        [XmlElement(ElementName = "depositNumber")]
        public string DepositNumber { get; set; }
        [XmlElement(ElementName = "depositIBAN")]
        public string DepositIBAN { get; set; }
        [XmlElement(ElementName = "depositTypeNumber")]
        public string DepositTypeNumber { get; set; }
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
        [XmlElement(ElementName = "requestId")]
        public string RequestId { get; set; }
    }

    [XmlRoot(ElementName = "customersDepositsInfoVOList")]
    public class CustomersDepositsInfoVOList
    {
        [XmlElement(ElementName = "com.fanap.business.deposit.service.valueobjects.CustomersDepositsInfoVO")]
        public List<CustomersDepositsInfoVO> CustomersDepositsInfoVO { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.business.deposit.service.valueobjects.CustomersDepositsInfoResultVO")]
    public class CustomersDepositsInfoResultVO
    {
        [XmlElement(ElementName = "customersDepositsInfoVOList")]
        public CustomersDepositsInfoVOList CustomersDepositsInfoVOList { get; set; }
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