using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Xml.Serialization;

namespace Mediator.In.Core.LoanHasMainDepositDetailReport.Models
{

    [XmlRoot(ElementName = "com.fanap.business.loan.valueobjects.LoanHasMainDepositDetailVO")]
                            
    public class ResponseModel  :GeneralVO
    {
        [XmlElement(ElementName = "fileNumber")]
        public string FileNumber { get; set; }
        [XmlElement(ElementName = "branch")]
        public string Branch { get; set; }
        [XmlElement(ElementName = "rate")]
        public string Rate { get; set; }
        [XmlElement(ElementName = "postPonedInterestRate")]
        public string PostponedInterestRate { get; set; }
        [XmlElement(ElementName = "loanType")]
        public string LoanType { get; set; }
        [XmlElement(ElementName = "ecomicalSectionCode")]
        public string EconomicalSectionCode { get; set; }
        [XmlElement(ElementName = "fileStatus")]
        public string FileStatus { get; set; }
        [XmlElement(ElementName = "afterDeliveryRemainMainAmount")]
        public string AfterDeliveryRemainMainAmount { get; set; }
        [XmlElement(ElementName = "penalty")]
        public string Penalty { get; set; }
        [XmlElement(ElementName = "installmentCount")]
        public string InstallmentCount { get; set; }
        [XmlElement(ElementName = "mainRemain")]
        public string MainRemain { get; set; }
        [XmlElement(ElementName = "customerName")]
        public string CustomerName { get; set; }
        [XmlElement(ElementName = "ecomicalSectionName")]
        public string EconomicalSectionName { get; set; }
        [XmlElement(ElementName = "resourceId")]
        public string ResourceId { get; set; }
        [XmlElement(ElementName = "PeymentType")]
        public string PeymentType { get; set; }
        [XmlElement(ElementName = "paidPenaltyAmount")]
        public string PaidPenaltyAmount { get; set; }
        [XmlElement(ElementName = "paidInterestAmount")]
        public string PaidInterestAmount { get; set; }
        [XmlElement(ElementName = "doubtfulRemainMainAMount")]
        public string DoubtfulRemainMainAmount { get; set; }
        [XmlElement(ElementName = "postPonedRemainMainAMount")]
        public string PostponedRemainMainAmount { get; set; }
        [XmlElement(ElementName = "doubtfulRemainInterestAMount")]
        public string DoubtfulRemainInterestAmount { get; set; }
        [XmlElement(ElementName = "reqDate")]
        public string ReqDate { get; set; }
        [XmlElement(ElementName = "grantDate")]
        public string GrantDate { get; set; }
        [XmlElement(ElementName = "firstInstallmentAmount")]
        public string FirstInstallmentAmount { get; set; }
        [XmlElement(ElementName = "durationInDays")]
        public string DurationInDays { get; set; }
        [XmlElement(ElementName = "usedCost")]
        public string UsedCost { get; set; }
        [XmlElement(ElementName = "currentMainAmount")]
        public string CurrentMainAmount { get; set; }
        [XmlElement(ElementName = "loanTypeCode")]
        public string LoanTypeCode { get; set; }
        [XmlElement(ElementName = "settleDate")]
        public string SettleDate { get; set; }
        [XmlElement(ElementName = "approvedAmount")]
        public string ApprovedAmount { get; set; }
        [XmlElement(ElementName = "overUsanceRemainInterestAmount")]
        public string OverUsedRemainInterestAmount { get; set; }
        [XmlElement(ElementName = "overUsanceRemainMainAmount")]
        public string OverUsedRemainMainAmount { get; set; }
        [XmlElement(ElementName = "endDate")]
        public string EndDate { get; set; }
        [XmlElement(ElementName = "assuranceAmount")]
        public string AssuranceAmount { get; set; }
        [XmlElement(ElementName = "lastInstallmentAmount")]
        public string LastInstallmentAmount { get; set; }
        [XmlElement(ElementName = "totalInterestAmount")]
        public string TotalInterestAmount { get; set; }
        [XmlElement(ElementName = "afterDelivery")]
        public string AfterDelivery { get; set; }
        [XmlElement(ElementName = "doubtful")]
        public string Doubtful { get; set; }
        [XmlElement(ElementName = "currentInterestAmount")]
        public string CurrentInterestAmount { get; set; }
        [XmlElement(ElementName = "exchangeRate")]
        public string ExchangeRate { get; set; }
        [XmlElement(ElementName = "remissionPenalty")]
        public string RemissionPenalty { get; set; }
        [XmlElement(ElementName = "usedCostRial")]
        public string UsedCostRial { get; set; }
        [XmlElement(ElementName = "postPoned")]
        public string PostPoned { get; set; }
        [XmlElement(ElementName = "realGrantDate")]
        public string RealGrantDate { get; set; }
        [XmlElement(ElementName = "afterDeliveryRemainInterestAmount")]
        public string AfterDeliveryRemainInterestAmount { get; set; }
        [XmlElement(ElementName = "overUsanceDays")]
        public string OverUsedDays { get; set; }
        [XmlElement(ElementName = "remain")]
        public string Remain { get; set; }
        [XmlElement(ElementName = "postponedRemainInterestAmount")]
        public string PostponedRemainInterestAmount { get; set; }
        [XmlElement(ElementName = "assurance")]
        public string Assurance { get; set; }
        [XmlElement(ElementName = "assurancePrice")]
        public string AssurancePrice { get; set; }
        [XmlElement(ElementName = "assuranceType")]
        public string AssuranceType { get; set; }
    }
}
