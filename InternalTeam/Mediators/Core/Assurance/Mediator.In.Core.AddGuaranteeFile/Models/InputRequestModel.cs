using System.Collections.Generic;

namespace Mediator.In.Core.AddGuaranteeFileService.Models
{
    public interface IRequestBody { }
    public class InputRequestModel : IRequestBody
    {
        public string MainCustomerNumber { get; set; }
        public string GuaranteeTypeCode { get; set; }
        public string Amount { get; set; }
        public string Duration { get; set; }
        public string CashDepositCurrencySwiftCode { get; set; }
        public string CashPercentage { get; set; }
        public string EconomicalSectionId { get; set; }
        public string CurrencySwiftCode { get; set; }
        public string PractitionerTypeCode { get; set; }
        public string StakeholderPractitionerTypeCode { get; set; }
        public bool? StakeholderIsReal { get; set; }
        public string StakeholderName { get; set; }
        public string StakeholderLastName { get; set; }
        public string StakeholderNationalCode { get; set; }
        public string StakeholderCertificationNumber { get; set; }
        public string CustomBranchSwiftCode { get; set; }
        public string CustomBankAssistantName { get; set; }
        public string CustomId { get; set; }
        public string CustomIssueNumber { get; set; }
        public string CustomGuaranteeNumber { get; set; }
        public string CustomDepositNumber { get; set; }
        public string CustomPaymentType { get; set; }
        public string CustomPaymentCode { get; set; }
        public string CustomIBAN { get; set; }
        public string StakeholderAddress { get; set; }
        public string StakeholderPostalCode { get; set; }
        public string StakeholderPhoneNumber { get; set; }
        public bool? StakeholderIsForeign { get; set; }
        public bool? StakeholderIsStateOwned { get; set; }
        public string MainCustomerDepositNumber { get; set; }
        public string RegulationsGoverning { get; set; }
        public string RegulationsGoverningDetail { get; set; }
        public string DemandCondition { get; set; }
        public string ContractDate { get; set; }
        public string ContractNumber { get; set; }
        public string ContractDetails { get; set; }
        public string MutualPerson { get; set; }
        public string StakeholderCustomerNumber { get; set; }
        public List<string> CustomerNumbers { get; set; }
        public List<string> GuarantorCustomerNumbers { get; set; }
        public bool? ThirdPartIsReal { get; set; }
        public string ThirdPartName { get; set; }
        public string ThirdPartNationalCode { get; set; }
        public string ThirdPartLastName { get; set; }
        public string GrantConditionTitle { get; set; }
        public string BranchRequestSwiftCode { get; set; }
        public string Requester { get; set; }
    }
}

