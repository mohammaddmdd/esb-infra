using System.Collections.Generic;
using System.Xml.Serialization;

namespace Mediator.In.Core.GetAllInstallmentStatusLoanFile.Models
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
        public string Amount { get; set; }
        [XmlElement(ElementName = "interest")]
        public string Interest { get; set; }
        [XmlElement(ElementName = "penalty")]
        public string Penalty { get; set; }
        [XmlElement(ElementName = "isPayed")]
        public bool IsPayed { get; set; }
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

    [XmlRoot(ElementName = "com.fanap.business.loan.valueobjects.uivo.file.file.InstallmentStatusLoanFileVO")]
    public class InstallmentStatusLoanFileVO
    {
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
}

