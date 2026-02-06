using ServiceBus.ApiGateway.Core.Business.CoreModels;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace Mediator.Core.ReceiveInstallmentPod.Models
{
    [XmlRoot(ElementName = "com.fanap.business.loan.valueobjects.InstallmentPaymentVO")]
    public class InstallmentPaymentVO
    {
        [XmlElement(ElementName = "amount")]
        public long Amount { get; set; }
        [XmlElement(ElementName = "interest")]
        public long Interest { get; set; }
        [XmlElement(ElementName = "penalty")]
        public long Penalty { get; set; }
        [XmlElement(ElementName = "date")]
        public string Date { get; set; }
        [XmlElement(ElementName = "paymentForType")]
        public string PaymentForType { get; set; }
        [XmlElement(ElementName = "transactionCode")]
        public string TransactionCode { get; set; }
    }

    [XmlRoot(ElementName = "installmentPaymentVOs")]
    public class InstallmentPaymentVOs
    {
        [XmlElement(ElementName = "com.fanap.business.loan.valueobjects.InstallmentPaymentVO")]
        public List<InstallmentPaymentVO> InstallmentPaymentVO { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.business.loan.valueobjects.InstallmentVO")]
    public class InstallmentVO
    {
        [XmlElement(ElementName = "isAfterDelivery")]
        public bool IsAfterDelivery { get; set; }
        [XmlElement(ElementName = "isOverUsance")]
        public bool IsOverUsance { get; set; }
        [XmlElement(ElementName = "isDoubtful")]
        public bool IsDoubtful { get; set; }
        [XmlElement(ElementName = "isPostPoned")]
        public bool IsPostPoned { get; set; }
        [XmlElement(ElementName = "amount")]
        public long Amount { get; set; }
        [XmlElement(ElementName = "interest")]
        public long Interest { get; set; }
        [XmlElement(ElementName = "penalty")]
        public long Penalty { get; set; }
        [XmlElement(ElementName = "isPayed")]
        public bool IsPayed { get; set; }
        [XmlElement(ElementName = "paymentStatus")]
        public int PaymentStatus { get; set; }
        [XmlElement(ElementName = "deliveryDate")]
        public string DeliveryDate { get; set; }
        [XmlElement(ElementName = "installmentPenalty")]
        public long InstallmentPenalty { get; set; }
        [XmlElement(ElementName = "installmentNumber")]
        public int InstallmentNumber { get; set; }
        [XmlElement(ElementName = "lifeInsurance")]
        public long LifeInsurance { get; set; }
        [XmlElement(ElementName = "installmentPaymentVOs")]
        public InstallmentPaymentVOs InstallmentPaymentVOs { get; set; }
    }

    [XmlRoot(ElementName = "installmentVOs")]
    public class InstallmentVOs
    {
        [XmlElement(ElementName = "com.fanap.business.loan.valueobjects.InstallmentVO")]
        public List<InstallmentVO> InstallmentVO { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.business.loan.valueobjects.SearchLoanFileVO")]
    public class SearchLoanFileVO
    {
        [XmlElement(ElementName = "number")]
        public string Number { get; set; }
        [XmlElement(ElementName = "title")]
        public string Title { get; set; }
        [XmlElement(ElementName = "installmentCount")]
        public int InstallmentCount { get; set; }
        [XmlElement(ElementName = "debtAmount")]
        public long DebtAmount { get; set; }
        [XmlElement(ElementName = "currencyName")]
        public string CurrencyName { get; set; }
        [XmlElement(ElementName = "currencySwiftCode")]
        public string CurrencySwiftCode { get; set; }
        [XmlElement(ElementName = "fileState")]
        public string FileState { get; set; }
        [XmlElement(ElementName = "fileStatus")]
        public string FileStatus { get; set; }
        [XmlElement(ElementName = "remainingMainAmount")]
        public long RemainingMainAmount { get; set; }
        [XmlElement(ElementName = "customerNumber")]
        public string CustomerNumber { get; set; }
        [XmlElement(ElementName = "customerName")]
        public string CustomerName { get; set; }
        [XmlElement(ElementName = "installmentVOs")]
        public InstallmentVOs InstallmentVOs { get; set; }
        [XmlElement(ElementName = "rsCode")]
        public string RsCode { get; set; }
        [XmlElement(ElementName = "transactionCode")]
        public string TransactionCode { get; set; }
        [XmlElement(ElementName = "otherValues")]
        public otherValues OtherValues { get; set; }
        [XmlElement(ElementName = "errorMessage")]
        public string ErrorMessage { get; set; }
        [XmlElement(ElementName = "responseTimeMillis")]
        public string ResponseTimeMillis { get; set; }
        [XmlElement(ElementName = "requestDateTime")]
        public string RequestDateTime { get; set; }
        [XmlElement(ElementName = "responseDateTime")]
        public string ResponseDateTime { get; set; }
    }

    [XmlRoot(ElementName = "list")]
    public class List
    {
        [XmlElement(ElementName = "com.fanap.business.loan.valueobjects.SearchLoanFileVO")]
        public SearchLoanFileVO SearchLoanFileVO { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.business.loan.valueobjects.AssuranceUsageVO")]
    public class AssuranceUsageVO
    {
        [XmlElement(ElementName = "amount")]
        public string Amount { get; set; }
        [XmlElement(ElementName = "assuranceSerial")]
        public string AssuranceSerial { get; set; }
        [XmlElement(ElementName = "currencySwiftCode")]
        public string CurrencySwiftCode { get; set; }
        [XmlElement(ElementName = "operation")]
        public string Operation { get; set; }
        [XmlElement(ElementName = "rsCode")]
        public string RsCode { get; set; }
        [XmlElement(ElementName = "transactionCode")]
        public string TransactionCode { get; set; }
        [XmlElement(ElementName = "otherValues")]
        public otherValues OtherValues { get; set; }
        [XmlElement(ElementName = "errorMessage")]
        public string ErrorMessage { get; set; }
        [XmlElement(ElementName = "responseTimeMillis")]
        public string ResponseTimeMillis { get; set; }
        [XmlElement(ElementName = "requestDateTime")]
        public string RequestDateTime { get; set; }
        [XmlElement(ElementName = "responseDateTime")]
        public string ResponseDateTime { get; set; }
    }

    [XmlRoot(ElementName = "list")]
    public class UnsuccessResponse
    {
        [XmlElement(ElementName = "com.fanap.business.loan.valueobjects.AssuranceUsageVO")]
        public AssuranceUsageVO AssuranceUsageVO { get; set; }
    }


}