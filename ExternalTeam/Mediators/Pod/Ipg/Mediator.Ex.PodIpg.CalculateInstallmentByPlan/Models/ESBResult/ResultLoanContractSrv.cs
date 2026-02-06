using Mediator.Ex.PodIpg.CalculateInstallmentByPlan.Helpers;
using Newtonsoft.Json;
using System.Collections.Generic;
namespace Mediator.Ex.PodIpg.CalculateInstallmentByPlan.Models.ESBResult
{
    public class ResultLoanContractSrv
    {
        public long? Id { get; set; }
        [JsonConverter(typeof(LongToDateConverter))]
        public long? CreationDate { get; set; }
        public string Guarantor { get; set; }
        public List<ResultPlan> PlanList { get; set; }//Oh Oh on Req
        public ResultGrantor Grantor { get; set; }
        public decimal? CommissionRate { get; set; }
        public decimal? GuaranteedRate { get; set; }
        public decimal? AssuranceCreditUseRate { get; set; }
        public string VersionNumber { get; set; }
        public bool? LastVersion { get; set; }
        public bool? AllBusinessesPermitted { get; set; }
        public bool? AllProductsPermitted { get; set; }
        public bool? AllTerminalPermitted { get; set; }
        public List<ResultBusiness> PermittedBusinessList { get; set; }
        public List<ResultProductShortSrv> PermittedProductList { get; set; }
        public List<ResultContact> PermittedContactTypeList { get; set; }
        public List<ResultShaparakTerminal> PermittedTerminalList { get; set; }
        public decimal? LoanGrantorCeiling { get; set; }
        public string MaxBreathingPeriodType { get; set; }
        public long? MaxBreathingPeriodCount { get; set; }
        public ResultPlan DefaultPlan { get; set; }//Oh Oh defaultPlan on Req
        [JsonConverter(typeof(LongToDateConverter))]
        public long? EndDate { get; set; }
        public ResultDestUser OwnerUser { get; set; }
        public List<string> InquiryNeededList { get; set; }
        public List<long?> InquiryPriorities { get; set; }
        public bool? AutoPayInstallment { get; set; }
        public bool? SubscriptionVerificationNeeded { get; set; }
        public bool? RotativeCredit { get; set; }
        public ResultCardContractInfoSrv CardContractInfoSrv { get; set; }
        public decimal? PrepaidRate { get; set; }
        public bool? RegisterInBank { get; set; }
        public long? RegisterInBankDuration { get; set; }
        public ResultBankDetailInfo BankDetailInfoSrv { get; set; }
        public bool? PartialInstallmentPayment { get; set; }
        public ResultExtendsInfo ExtendInfo { get; set; }
        public decimal? GrantorSupplyAmount { get; set; }
        public string LinkForSendInSms { get; set; }
        public string SubscriptionFeeAccountNumber { get; set; }
        public string CommissionAccountNumber { get; set; }
        public string CommissionPayTime { get; set; }
        public string Name { get; set; }
        public string UniqueId { get; set; }
        public ResultCreator Creator { get; set; }
        public bool? Active { get; set; }
        public ResultContract ParentContract { get; set; }
        public List<ResultContract> SubContract { get; set; }
        public decimal? ContractSubscriptionFee { get; set; }
        public long? MinAcceptableRank { get; set; }
    }
}
