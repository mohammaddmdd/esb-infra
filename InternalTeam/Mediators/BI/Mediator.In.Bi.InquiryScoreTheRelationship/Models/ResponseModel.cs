using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.In.Bi.InquiryScoreTheRelationship.Models
{
    public class ResponseModel
    {
        [JsonProperty("Report")]
        public List<Report> Report { get; set; }
    }

    public partial class Report
    {
        [JsonProperty("RULE_ID")]
        public string RuleId { get; set; }

        [JsonProperty("RULE_CONDITION_ID")]
        public string RuleConditionId { get; set; }

        [JsonProperty("CUSTOMER_NAME")]
        public string CustomerName { get; set; }

        [JsonProperty("DIPOSIT_TYPE_NAME")]
        public string DipositTypeName { get; set; }

        [JsonProperty("FIRST_AMOUNT")]
        public string FirstAmount { get; set; }

        [JsonProperty("LAST_AMOUNT")]
        public string LastAmount { get; set; }

        [JsonProperty("DEBTOR_AMOUNT")]
        public string DebtorAmount { get; set; }

        [JsonProperty("CREDITOR_AMOUNT")]
        public string CreditorAmount { get; set; }

        [JsonProperty("REMAINING_SCORE")]
        public string RemainingScore { get; set; }

        [JsonProperty("BALANCED_REMAINING_SCORE")]
        public string BalancedRemainingScore { get; set; }

        [JsonProperty("SCORE")]
        public string Score { get; set; }

        [JsonProperty("BALANCED_SCORE")]
        public string BalancedScore { get; set; }

        [JsonProperty("AVG_AMOUNT")]
        public string AvgAmount { get; set; }

        [JsonProperty("BALANCED_AVG_AMOUNT")]
        public string BalancedAvgAmount { get; set; }

        [JsonProperty("COUNT_DAY")]
        public string CountDay { get; set; }

        [JsonProperty("LOAN_AMOUNT")]
        public string LoanAmount { get; set; }

        [JsonProperty("COMMISSION_AMOUNT")]
        public string CommissionAmount { get; set; }

        [JsonProperty("INSTALLMENT_AMOUNT")]
        public string InstallmentAmount { get; set; }

        [JsonProperty("ERROR_CODE")]
        public string ErrorCode { get; set; }

        [JsonProperty("ERROR_DESC")]
        public string ErrorDesc { get; set; }

        [JsonProperty("FROM_DATE")]
        public string FromDate { get; set; }

        [JsonProperty("FROM_DATE_CALC")]
        public string FromDateCalc { get; set; }
    }
}