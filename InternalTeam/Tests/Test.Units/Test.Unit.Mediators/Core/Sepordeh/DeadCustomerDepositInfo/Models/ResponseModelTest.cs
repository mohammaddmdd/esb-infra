using System.Collections.Generic;
using System.Xml.Serialization;

namespace Test.Unit.Mediators.Core.Sepordeh.DeadCustomerDepositInfo.Models
{
    [XmlRoot(ElementName = "entry")]
    public class Entry
    {
        [XmlElement(ElementName = "string")]
        public List<string> String { get; set; }
    }

    [XmlRoot(ElementName = "otherValues")]
    public class OtherValues
    {
        [XmlElement(ElementName = "entry")]
        public List<Entry> Entry { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.business.deposit.service.valueobjects.DeadCustomerDepositTransactionsInfoVO")]
    public class DeadCustomerDepositTransactionsInfoVO
    {
        [XmlElement(ElementName = "remainingTransaction")]
        public string RemainingTransaction { get; set; }
        [XmlElement(ElementName = "transactionAmount")]
        public string TransactionAmount { get; set; }
        [XmlElement(ElementName = "transactionDate")]
        public string TransactionDate { get; set; }
        [XmlElement(ElementName = "transactionTime")]
        public string TransactionTime { get; set; }
        [XmlElement(ElementName = "transactionAmontType")]
        public string TransactionAmontType { get; set; }
        [XmlElement(ElementName = "sideNationalCode")]
        public string SideNationalCode { get; set; }
        [XmlElement(ElementName = "rsCode")]
        public string RsCode { get; set; }
        [XmlElement(ElementName = "transactionCode")]
        public string TransactionCode { get; set; }
        [XmlElement(ElementName = "otherValues")]
        public OtherValues OtherValues { get; set; }
        [XmlElement(ElementName = "errorMessage")]
        public string ErrorMessage { get; set; }
        [XmlElement(ElementName = "responseTimeMillis")]
        public string ResponseTimeMillis { get; set; }
        [XmlElement(ElementName = "requestId")]
        public string RequestId { get; set; }
    }

    [XmlRoot(ElementName = "deadCustomerDepositTransactionsInfoVOS")]
    public class DeadCustomerDepositTransactionsInfoVOS
    {
        [XmlElement(ElementName = "com.fanap.business.deposit.service.valueobjects.DeadCustomerDepositTransactionsInfoVO")]
        public List<DeadCustomerDepositTransactionsInfoVO> DeadCustomerDepositTransactionsInfoVO { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.business.deposit.service.valueobjects.DeadCustomerDepositsVO")]
    public class DeadCustomerDepositsVO
    {
        [XmlElement(ElementName = "depositNumber")]
        public string DepositNumber { get; set; }
        [XmlElement(ElementName = "iban")]
        public string Iban { get; set; }
        [XmlElement(ElementName = "depositType")]
        public string DepositType { get; set; }
        [XmlElement(ElementName = "currentAmount")]
        public string CurrentAmount { get; set; }
        [XmlElement(ElementName = "currentWithdrawableAmount")]
        public string CurrentWithdrawableAmount { get; set; }
        [XmlElement(ElementName = "deadCustomerDepositTransactionsInfoVOS")]
        public DeadCustomerDepositTransactionsInfoVOS DeadCustomerDepositTransactionsInfoVOS { get; set; }
    }

    [XmlRoot(ElementName = "deadCustomerDepositInfoList")]
    public class DeadCustomerDepositInfoList
    {
        [XmlElement(ElementName = "com.fanap.business.deposit.service.valueobjects.DeadCustomerDepositsVO")]
        public List<DeadCustomerDepositsVO> DeadCustomerDepositsVO { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.business.deposit.service.valueobjects.DeadCustomerInformationVO")]
    public class ResponseModelTest
    {
        [XmlElement(ElementName = "firstName")]
        public string FirstName { get; set; }
        [XmlElement(ElementName = "lastName")]
        public string LastName { get; set; }
        [XmlElement(ElementName = "fatherName")]
        public string FatherName { get; set; }
        [XmlElement(ElementName = "deathDate")]
        public string DeathDate { get; set; }
        [XmlElement(ElementName = "nationalCode")]
        public string NationalCode { get; set; }
        [XmlElement(ElementName = "deadCustomerDepositInfoList")]
        public DeadCustomerDepositInfoList DeadCustomerDepositInfoList { get; set; }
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
