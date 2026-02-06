using System;
using System.Xml.Serialization;
using System.Collections.Generic;

namespace Test.Unit.Mediators.Core.Sepordeh.GetCustomerDepositsInfoByNationalCode.Models
{
    [XmlRoot(ElementName = "com.fanap.business.deposit.service.valueobjects.DepositCurrencyDataInfoVO")]
    public class depositCurrencyDataInfoVO
    {
        [XmlElement(ElementName = "currencyName")]
        public string CurrencyName { get; set; }
        [XmlElement(ElementName = "swiftCode")]
        public string SwiftCode { get; set; }
        [XmlElement(ElementName = "state")]
        public string State { get; set; }
        [XmlElement(ElementName = "withdrawAmount")]
        public string WithdrawAmount { get; set; }
        [XmlElement(ElementName = "withdrawRight")]
        public string WithdrawRight { get; set; }
        [XmlElement(ElementName = "depositRight")]
        public string DepositRight { get; set; }
    }

    [XmlRoot(ElementName = "depositCurrencyDataInfoVO")]
    public class DepositCurrencyDataInfoVO
    {
        [XmlElement(ElementName = "com.fanap.business.deposit.service.valueobjects.DepositCurrencyDataInfoVO")]
        public depositCurrencyDataInfoVO depositCurrencyDataInfoVO { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.business.deposit.service.valueobjects.CustomerDepositInfoDTO")]
    public class CustomerDepositInfoDTO
    {
        [XmlElement(ElementName = "depositNumber")]
        public string DepositNumber { get; set; }
        [XmlElement(ElementName = "depositTitle")]
        public string DepositTitle { get; set; }
        [XmlElement(ElementName = "depositTypeTitle")]
        public string DepositTypeTitle { get; set; }
        [XmlElement(ElementName = "iban")]
        public string Iban { get; set; }
        [XmlElement(ElementName = "depositCurrencyDataInfoVO")]
        public DepositCurrencyDataInfoVO DepositCurrencyDataInfoVO { get; set; }
    }

    [XmlRoot(ElementName = "depositInfo")]
    public class DepositInfo
    {
        [XmlElement(ElementName = "com.fanap.business.deposit.service.valueobjects.CustomerDepositInfoDTO")]
        public List<CustomerDepositInfoDTO> CustomerDepositInfoDTO { get; set; }
    }

    [XmlRoot(ElementName = "customerDepositsInfoDTO")]
    public class CustomerDepositsInfoDTO
    {
        [XmlElement(ElementName = "customerNumber")]
        public string CustomerNumber { get; set; }
        [XmlElement(ElementName = "realCustomer")]
        public string RealCustomer { get; set; }
        [XmlElement(ElementName = "depositInfo")]
        public DepositInfo DepositInfo { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.business.deposit.valueobjects.CustomerDepositInfoListVO")]
    public class CustomerDepositInfoListVO
    {
        [XmlElement(ElementName = "customerDepositsInfoDTO")]
        public CustomerDepositsInfoDTO CustomerDepositsInfoDTO { get; set; }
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
