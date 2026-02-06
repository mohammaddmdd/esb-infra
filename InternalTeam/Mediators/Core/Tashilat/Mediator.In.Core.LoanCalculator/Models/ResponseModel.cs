using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace Mediator.In.Core.LoanCalculator.Models
{
    [XmlRoot(ElementName = "com.fanap.business.loan.valueobjects.CalculatorInsVO")]
    public class CalculatorInsVO
    {
        [XmlElement(ElementName = "amount")]
        public string Amount { get; set; }
        [XmlElement(ElementName = "interest")]
        public string Interest { get; set; }
        [XmlElement(ElementName = "deliveryDate")]
        public string DeliveryDate { get; set; }
    }

    [XmlRoot(ElementName = "installmentList")]
    public class InstallmentList
    {
        [XmlElement(ElementName = "com.fanap.business.loan.valueobjects.CalculatorInsVO")]
        public List<CalculatorInsVO> CalculatorInsVO { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.business.loan.valueobjects.LoanCalculatorServiceReturnVO")]
    public class LoanCalculatorServiceReturnVO : GeneralVO
    {
        [XmlElement(ElementName = "installmentList")]
        public InstallmentList InstallmentList { get; set; }
        [XmlElement(ElementName = "loanTypeCode")]
        public string LoanTypeCode { get; set; }
        [XmlElement(ElementName = "mainAmount")]
        public string MainAmount { get; set; }
        [XmlElement(ElementName = "duration")]
        public string Duration { get; set; }
        [XmlElement(ElementName = "installmentCount")]
        public string InstallmentCount { get; set; }
        [XmlElement(ElementName = "paymentTypeCode")]
        public string PaymentTypeCode { get; set; }
        [XmlElement(ElementName = "totalInterest")]
        public string TotalInterest { get; set; }
        [XmlElement(ElementName = "mainAndInterest")]
        public string MainAndInterest { get; set; }
        [XmlElement(ElementName = "endDate")]
        public string EndDate { get; set; }
        [XmlElement(ElementName = "incomeAmount")]
        public string IncomeAmount { get; set; }
        [XmlElement(ElementName = "interestRate")]
        public string InterestRate { get; set; }
    }
}
