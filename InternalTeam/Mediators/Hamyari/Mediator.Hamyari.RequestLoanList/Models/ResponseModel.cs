using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Hamyari.RequestLoanList.Models
{
    public class SuccessResponseModel
    {
        public CustomerOutputModel Customer { get; set; }
        public BaseDeskOutputModel CoreLoanType { get; set; }
        public string BreakPeriod { get; set; }
        public BaseDeskOutputModel CoreEconomicSectionType { get; set; }
        public string Amount { get; set; }
        public string DepositNumber { get; set; }
        public string ReasonId { get; set; }
        public string Duration { get; set; }
        public string SwiftCode { get; set; }
        public BaseDeskOutputModel CoreResourceType { get; set; }
        public string SectionId { get; set; }
        public string Description { get; set; }
        public string InstallmentCount { get; set; }
        public string InstallmentPeriod { get; set; }
        public string RuleDepositNumber { get; set; }
        public string GrantDepositNumber { get; set; }
        public string Rate { get; set; }
        public string BonusRate { get; set; }
        public string ManualCode { get; set; }
        public string GrantConditionType { get; set; }
        public string LoanScoreType { get; set; }
        public string ValidationCode { get; set; }
        public string LoanWagePercent { get; set; }
        public string RequirementMoneyPercent { get; set; }
        public string SignatureDate { get; set; }
        public string SignaturyIp { get; set; }
        public bool LifeInsurance { get; set; }
        public bool DepositToOther { get; set; }
        public string CoreState { get; set; }
        public string State { get; set; }
        public string CreateTime { get; set; }
        public string StateTime { get; set; }
        public string Comment { get; set; }
        public string CommentForCustomer { get; set; }
        public string AgentBranchCode { get; set; }
        public string SerialNumber { get; set; }
        public string CreatorPanelType { get; set; }
        public BaseDeskOutputModel ApproverSupervisor { get; set; }
        public BaseDeskOutputModel Project { get; set; }
        public BaseDeskOutputModel Banker { get; set; }
        public BaseDeskOutputModel CreatorKanon { get; set; }
        public BaseDeskOutputModel CreatorHamyar { get; set; }
        public BaseDeskOutputModel CreatorDesk { get; set; }
        public BaseDeskOutputModel ReferenceKanon { get; set; }
        public BaseDeskOutputModel ReferenceHamyar { get; set; }
        public BaseDeskOutputModel ReferenceDesk { get; set; }
        public string RequestVersion { get; set; }
    }
    public class CustomerOutputModel
    {
        public string Name { get; set; }
        public string Number { get; set; }
    }

    public class BaseDeskOutputModel
    {
        public int Status { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
    }
    
    public class ErrorResponse
    {
        public string Message { get; set; }
        public int ErrorCode { get; set; }
        public Dictionary<string, string[]> ModelStateErrors { get; set; }
    }

}
