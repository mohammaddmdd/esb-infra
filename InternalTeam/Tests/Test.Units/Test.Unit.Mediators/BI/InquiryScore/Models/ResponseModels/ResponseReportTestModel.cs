using Newtonsoft.Json;

namespace Test.Unit.Mediators.BI.InquiryScore.Models.ResponseModels
{
    public class ResponseReportTest
    {
        [JsonProperty("FROM_DATE")]
        public string FromDate { get; set; }

        [JsonProperty("TO_DATE")]
        public string ToDate { get; set; }

        [JsonProperty("DEPOSIT_NUMBER")]
        public string DepositNumber { get; set; }

        [JsonProperty("DEPOSIT_LOAN_TYPE")]
        public string DepositLoanType { get; set; }

        [JsonProperty("DEPOSIT_LOAN_NAME")]
        public string DepositLoanName { get; set; }

        [JsonProperty("RETURN_TERM")]
        public string ReturnTerm { get; set; }

        [JsonProperty("LOAN_RATE")]
        public string LoanRate { get; set; }

        [JsonProperty("WAITING_TERM")]
        public string WaitingTerm { get; set; }

        [JsonProperty("SCORE")]
        public string Score { get; set; }

        [JsonProperty("LOAN_AMOUNT")]
        public string LoanAmount { get; set; }

        [JsonProperty("MAX_LOAN_AMOUNT")]
        public string MaxLoanAmount { get; set; }

        [JsonProperty("AMOUNT_CALCULATED")]
        public string AmountCalculated { get; set; }

        [JsonProperty("IS_EDITABLE")]
        public string IsEditable { get; set; }

        [JsonProperty("ERROR_CODE")]
        public string ErrorCode { get; set; }

        [JsonProperty("ERROR_DESC")]
        public string ErrorDesc { get; set; }
    }
}