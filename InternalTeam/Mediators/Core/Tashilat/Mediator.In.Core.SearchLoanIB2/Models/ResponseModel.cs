using System.Collections.Generic;
using System.Xml.Serialization;

namespace Mediator.In.Core.SearchLoanIB2.Models
{



    [XmlRoot(ElementName = "com.fanap.business.loan.valueobjects.InstallmentPaymentVO")]
    public class InstallmentPaymentVO
    {
        [XmlElement(ElementName = "amount")]
        public string Amount { get; set; }
        [XmlElement(ElementName = "interest")]
        public string Interest { get; set; }
        [XmlElement(ElementName = "penalty")]
        public string Penalty { get; set; }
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
        public InstallmentPaymentVO InstallmentPaymentVO { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.business.loan.valueobjects.InstallmentVO")]
    public class InstallmentVO
    {
        [XmlElement(ElementName = "isAfterDelivery")]
        public string IsAfterDelivery { get; set; }
        [XmlElement(ElementName = "isOverUsance")]
        public string IsOverUsance { get; set; }
        [XmlElement(ElementName = "isDoubtful")]
        public string IsDoubtful { get; set; }
        [XmlElement(ElementName = "isPostPoned")]
        public string IsPostPoned { get; set; }
        [XmlElement(ElementName = "amount")]
        public string Amount { get; set; }
        [XmlElement(ElementName = "interest")]
        public string Interest { get; set; }
        [XmlElement(ElementName = "penalty")]
        public string Penalty { get; set; }
        [XmlElement(ElementName = "isPayed")]
        public string IsPayed { get; set; }
        [XmlElement(ElementName = "paymentStatus")]
        public string PaymentStatus { get; set; }
        [XmlElement(ElementName = "deliveryDate")]
        public string DeliveryDate { get; set; }
        [XmlElement(ElementName = "installmentPenalty")]
        public string InstallmentPenalty { get; set; }
        [XmlElement(ElementName = "installmentNumber")]
        public string InstallmentNumber { get; set; }
        [XmlElement(ElementName = "lifeInsurance")]
        public string LifeInsurance { get; set; }
        [XmlElement(ElementName = "remainingAmount")]
        public string RemainingAmount { get; set; }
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
        [XmlElement(ElementName = "installmentCount")]
        public string InstallmentCount { get; set; }
        [XmlElement(ElementName = "branchCode")]
        public string BranchCode { get; set; }
        [XmlElement(ElementName = "isPayed")]
        public string IsPayed { get; set; }
        [XmlElement(ElementName = "installmentVOs")]
        public InstallmentVOs InstallmentVOs { get; set; }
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

    [XmlRoot(ElementName = "list")]
    public class ResponseModel
    {
        [XmlElement(ElementName = "com.fanap.business.loan.valueobjects.SearchLoanFileVO")]
        public List<SearchLoanFileVO> SearchLoanFileVO { get; set; }
    }

}
