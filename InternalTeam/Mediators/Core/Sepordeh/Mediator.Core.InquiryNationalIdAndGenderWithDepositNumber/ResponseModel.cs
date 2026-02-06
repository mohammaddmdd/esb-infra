using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Serialization;

namespace Mediator.Core.InquiryNationalIdAndGenderWithDepositNumber
{

    [XmlRoot(ElementName = "com.fanap.business.deposit.valueobjects.DepositCustomerInfoVO")]
    public class DepositCustomerInfoVO
    {
        [XmlElement(ElementName = "customerNumber")]
        public string CustomerNumber { get; set; }
        [XmlElement(ElementName = "fullName")]
        public string FullName { get; set; }
        [XmlElement(ElementName = "gender")]
        public string Gender { get; set; }
        [XmlElement(ElementName = "nationalCode")]
        public string NationalCode { get; set; }
    }

    [XmlRoot(ElementName = "depositCustomerInfoList")]
    public class DepositCustomerInfoList
    {
        [XmlElement(ElementName = "com.fanap.business.deposit.valueobjects.DepositCustomerInfoVO")]
        public List<DepositCustomerInfoVO> DepositCustomerInfoVO { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.business.deposit.valueobjects.DepositCustomersInfoVO")]
    public class DepositCustomersInfoVO
    {
        [XmlElement(ElementName = "depositCustomerInfoList")]
        public DepositCustomerInfoList DepositCustomerInfoList { get; set; }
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
