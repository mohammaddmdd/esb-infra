using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Serialization;

namespace ServiceBus.ApiGateway.BTM.ResponseModels
{

    //[XmlRoot(ElementName = "com.fanap.service.management.serviceobjects.ServiceTransactionReturnVO")]
    //public class ServiceTransactionReturnVO
    //{
    //    [XmlElement(ElementName = "transactionId")]
    //    public string TransactionId { get; set; }
    //    [XmlElement(ElementName = "transactionNumber")]
    //    public string TransactionNumber { get; set; }
    //    [XmlElement(ElementName = "date")]
    //    public string Date { get; set; }
    //    [XmlElement(ElementName = "time")]
    //    public string Time { get; set; }
    //    [XmlElement(ElementName = "ipAddress")]
    //    public string IpAddress { get; set; }
    //    [XmlElement(ElementName = "authorityUid")]
    //    public string AuthorityUid { get; set; }
    //    [XmlElement(ElementName = "serviceName")]
    //    public string ServiceName { get; set; }
    //    [XmlElement(ElementName = "usecaseList")]
    //    public string UsecaseList { get; set; }
    //    [XmlElement(ElementName = "rsCode")]
    //    public string RsCode { get; set; }
    //    [XmlElement(ElementName = "transactionCode")]
    //    public string TransactionCode { get; set; }
    //    [XmlElement(ElementName = "otherValues")]
    //    public string OtherValues { get; set; }
    //    [XmlElement(ElementName = "errorMessage")]
    //    public string ErrorMessage { get; set; }
    //    [XmlElement(ElementName = "responseTimeMillis")]
    //    public string ResponseTimeMillis { get; set; }
    //    [XmlElement(ElementName = "requestDateTime")]
    //    public string RequestDateTime { get; set; }
    //    [XmlElement(ElementName = "responseDateTime")]
    //    public string ResponseDateTime { get; set; }
    //}

    //[XmlRoot(ElementName = "com.fanap.business.loan.valueobjects.InstallmentPaymentVO")]
    //public class InstallmentPaymentVO
    //{
    //    [XmlElement(ElementName = "amount")]
    //    public string Amount { get; set; }
    //    [XmlElement(ElementName = "interest")]
    //    public string Interest { get; set; }
    //    [XmlElement(ElementName = "penalty")]
    //    public string Penalty { get; set; }
    //    [XmlElement(ElementName = "date")]
    //    public string Date { get; set; }
    //    [XmlElement(ElementName = "paymentForType")]
    //    public string PaymentForType { get; set; }
    //    [XmlElement(ElementName = "transactionCode")]
    //    public string TransactionCode { get; set; }
    //}

    //[XmlRoot(ElementName = "installmentPaymentVOs")]
    //public class InstallmentPaymentVOs
    //{
    //    [XmlElement(ElementName = "com.fanap.business.loan.valueobjects.InstallmentPaymentVO")]
    //    public List<InstallmentPaymentVO> InstallmentPaymentVO { get; set; }
    //}

    //[XmlRoot(ElementName = "com.fanap.business.loan.valueobjects.InstallmentVO")]
    //public class InstallmentVO
    //{
    //    [XmlElement(ElementName = "isAfterDelivery")]
    //    public string IsAfterDelivery { get; set; }
    //    [XmlElement(ElementName = "isOverUsance")]
    //    public string IsOverUsance { get; set; }
    //    [XmlElement(ElementName = "isDoubtful")]
    //    public string IsDoubtful { get; set; }
    //    [XmlElement(ElementName = "isPostPoned")]
    //    public string IsPostPoned { get; set; }
    //    [XmlElement(ElementName = "amount")]
    //    public string Amount { get; set; }
    //    [XmlElement(ElementName = "interest")]
    //    public string Interest { get; set; }
    //    [XmlElement(ElementName = "penalty")]
    //    public string Penalty { get; set; }
    //    [XmlElement(ElementName = "isPayed")]
    //    public string IsPayed { get; set; }
    //    [XmlElement(ElementName = "paymentStatus")]
    //    public string PaymentStatus { get; set; }
    //    [XmlElement(ElementName = "deliveryDate")]
    //    public string DeliveryDate { get; set; }
    //    [XmlElement(ElementName = "installmentPenalty")]
    //    public string InstallmentPenalty { get; set; }
    //    [XmlElement(ElementName = "installmentNumber")]
    //    public string InstallmentNumber { get; set; }
    //    [XmlElement(ElementName = "lifeInsurance")]
    //    public string LifeInsurance { get; set; }
    //    [XmlElement(ElementName = "installmentPaymentVOs")]
    //    public InstallmentPaymentVOs InstallmentPaymentVOs { get; set; }
    //}

    //[XmlRoot(ElementName = "installmentVOs")]
    //public class InstallmentVOs
    //{
    //    [XmlElement(ElementName = "com.fanap.business.loan.valueobjects.InstallmentVO")]
    //    public List<InstallmentVO> InstallmentVO { get; set; }
    //}

    //[XmlRoot(ElementName = "entry")]
    //public class Entry
    //{
    //    [XmlElement(ElementName = "string")]
    //    public List<string> String { get; set; }
    //}

    //[XmlRoot(ElementName = "otherValues")]
    //public class OtherValues
    //{
    //    [XmlElement(ElementName = "entry")]
    //    public Entry Entry { get; set; }
    //}

    //[XmlRoot(ElementName = "com.fanap.business.loan.valueobjects.SearchLoanFileVO")]
    //public class SearchLoanFileVO
    //{
    //    [XmlElement(ElementName = "number")]
    //    public string Number { get; set; }
    //    [XmlElement(ElementName = "title")]
    //    public string Title { get; set; }
    //    [XmlElement(ElementName = "requestDate")]
    //    public string RequestDate { get; set; }
    //    [XmlElement(ElementName = "grantDate")]
    //    public string GrantDate { get; set; }
    //    [XmlElement(ElementName = "endDate")]
    //    public string EndDate { get; set; }
    //    [XmlElement(ElementName = "installmentCount")]
    //    public string InstallmentCount { get; set; }
    //    [XmlElement(ElementName = "requestedDuration")]
    //    public string RequestedDuration { get; set; }
    //    [XmlElement(ElementName = "approvedDuration")]
    //    public string ApprovedDuration { get; set; }
    //    [XmlElement(ElementName = "loanTypeCode")]
    //    public string LoanTypeCode { get; set; }
    //    [XmlElement(ElementName = "loanTypeName")]
    //    public string LoanTypeName { get; set; }
    //    [XmlElement(ElementName = "requestedAmount")]
    //    public string RequestedAmount { get; set; }
    //    [XmlElement(ElementName = "approvedAmount")]
    //    public string ApprovedAmount { get; set; }
    //    [XmlElement(ElementName = "debtAmount")]
    //    public string DebtAmount { get; set; }
    //    [XmlElement(ElementName = "currencyName")]
    //    public string CurrencyName { get; set; }
    //    [XmlElement(ElementName = "currencySwiftCode")]
    //    public string CurrencySwiftCode { get; set; }
    //    [XmlElement(ElementName = "fileState")]
    //    public string FileState { get; set; }
    //    [XmlElement(ElementName = "fileStatus")]
    //    public string FileStatus { get; set; }
    //    [XmlElement(ElementName = "payedAmount")]
    //    public string PayedAmount { get; set; }
    //    [XmlElement(ElementName = "remainingMainAmount")]
    //    public string RemainingMainAmount { get; set; }
    //    [XmlElement(ElementName = "firstUnPayedInstallmentNumber")]
    //    public string FirstUnPayedInstallmentNumber { get; set; }
    //    [XmlElement(ElementName = "deliveryDateFirstUnPayedInstallment")]
    //    public string DeliveryDateFirstUnPayedInstallment { get; set; }
    //    [XmlElement(ElementName = "discountAmount")]
    //    public string DiscountAmount { get; set; }
    //    [XmlElement(ElementName = "branchCode")]
    //    public string BranchCode { get; set; }
    //    [XmlElement(ElementName = "installmentVOs")]
    //    public InstallmentVOs InstallmentVOs { get; set; }
    //    [XmlElement(ElementName = "rsCode")]
    //    public string RsCode { get; set; }
    //    [XmlElement(ElementName = "transactionCode")]
    //    public string TransactionCode { get; set; }
    //    [XmlElement(ElementName = "otherValues")]
    //    public OtherValues OtherValues { get; set; }
    //    [XmlElement(ElementName = "errorMessage")]
    //    public string ErrorMessage { get; set; }
    //    [XmlElement(ElementName = "responseTimeMillis")]
    //    public string ResponseTimeMillis { get; set; }
    //    [XmlElement(ElementName = "requestDateTime")]
    //    public string RequestDateTime { get; set; }
    //    [XmlElement(ElementName = "responseDateTime")]
    //    public string ResponseDateTime { get; set; }
    //}

    [XmlRoot(ElementName = "list")]
    public class LoanSettlementReverseResponse
    {
        [XmlElement(ElementName = "com.fanap.business.loan.valueobjects.SearchLoanFileVO")]
        public List<SearchLoanFileVO> SearchLoanFileVO { get; set; }
    }
}
