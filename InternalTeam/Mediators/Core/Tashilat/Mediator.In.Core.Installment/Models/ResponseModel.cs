using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace Mediator.In.Core.Installment.Models
{
    public class InstallmentPaymentVO
    {
        [XmlElement(ElementName = "amount")]
        public decimal Amount { get; set; }

        [XmlElement(ElementName = "interest")]
        public decimal Interest { get; set; }

        [XmlElement(ElementName = "penalty")]
        public decimal Penalty { get; set; }

        [XmlElement(ElementName = "date")]
        public string Date { get; set; }

        [XmlElement(ElementName = "paymentForType")]
        public string PaymentForType { get; set; }
    }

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
        public double Amount { get; set; }

        [XmlElement(ElementName = "interest")]
        public double Interest { get; set; }

        [XmlElement(ElementName = "penalty")]
        public double Penalty { get; set; }

        [XmlElement(ElementName = "installmentPenalty")]
        public double InstallmentPenalty { get; set; }

        [XmlElement(ElementName = "deliveryDate")]
        public string DeliveryDate { get; set; }

        [XmlElement(ElementName = "paymentStatus")]
        public string PaymentStatus { get; set; }

        [XmlElement(ElementName = "isPayed")]
        public bool IsPayed { get; set; }

        [XmlElement(ElementName = "lifeInsurance")]
        public string LifeInsurance { get; set; }

        [XmlElement(ElementName = "installmentNumber")]
        public string InstallmentNumber { get; set; }

        [XmlElement(ElementName = "remainingAmount")]
        public string RemainingAmount { get; set; }

        [XmlElement(ElementName = "com.fanap.business.loan.valueobjects.InstallmentPaymentVO")]
        public List<InstallmentPaymentVO> InstallmentPayments { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.business.loan.valueobjects.SearchLoanFileVO")]
    public class SearchLoanFileVO : GeneralVO
    {
        [XmlElement(ElementName = "com.fanap.business.loan.valueobjects.InstallmentVO")]
        public List<InstallmentVO> Installments { get; set; }

        [XmlElement(ElementName = "number")]
        public string Number { get; set; }

        [XmlElement(ElementName = "respiteSerial")]
        public string RespiteSerial { get; set; }

        [XmlElement(ElementName = "title")]
        public string Title { get; set; }

        [XmlElement(ElementName = "requestDate")]
        public string RequestDate { get; set; }

        [XmlElement(ElementName = "grantDate")]
        public string GrantDate { get; set; }

        [XmlElement(ElementName = "endDate")]
        public string endDate { get; set; }

        [XmlElement(ElementName = "installmentCount")]
        public int InstallmentCount { get; set; }

        [XmlElement(ElementName = "requestedDuration")]
        public int RequestedDuration { get; set; }

        [XmlElement(ElementName = "approvedDuration")]
        public int ApprovedDuration { get; set; }

        [XmlElement(ElementName = "loanTypeCode")]
        public string LoanTypeCode { get; set; }

        [XmlElement(ElementName = "loanTypeName")]
        public string LoanTypeName { get; set; }

        [XmlElement(ElementName = "requestedAmount")]
        public decimal RequestedAmount { get; set; }

        [XmlElement(ElementName = "approvedAmount")]
        public decimal ApprovedAmount { get; set; }

        [XmlElement(ElementName = "debtAmount")]
        public decimal DebtAmount { get; set; }

        [XmlElement(ElementName = "currencyName")]
        public string CurrencyName { get; set; }

        [XmlElement(ElementName = "currencySwiftCode")]
        public string CurrencySwiftCode { get; set; }

        [XmlElement(ElementName = "fileState")]
        public string FileState { get; set; }

        [XmlElement(ElementName = "fileStatus")]
        public string FileStatus { get; set; }

        [XmlElement(ElementName = "payedAmount")]
        public decimal PayedAmount { get; set; }

        [XmlElement(ElementName = "remainingMainAmount")]
        public decimal RemainingMainAmount { get; set; }

        [XmlElement(ElementName = "firstUnPayedInstallment")]
        public int FirstUnPayedInstallment { get; set; }

        [XmlElement(ElementName = "deliveryDateFirstUnPayedInstallment")]
        public string DeliveryDateFirstUnPayedInstallment { get; set; }

        [XmlElement(ElementName = "discountAmount")]
        public decimal DiscountAmount { get; set; }

        [XmlElement(ElementName = "customerName")]
        public string CustomerName { get; set; }

        [XmlElement(ElementName = "customerNumber")]
        public string CustomerNumber { get; set; }
    }

    [XmlRoot(ElementName = "list")]
    public class ResponseModel
    {
        [XmlElement(ElementName = "com.fanap.business.loan.valueobjects.SearchLoanFileVO")]
        public List<SearchLoanFileVO> SearchLoanFiles { get; set; }
    }
}
