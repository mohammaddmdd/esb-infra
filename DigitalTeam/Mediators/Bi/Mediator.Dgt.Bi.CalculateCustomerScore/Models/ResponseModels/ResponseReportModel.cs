using Newtonsoft.Json;

namespace Mediator.Dgt.Bi.CalculateCustomerScore.Models.ResponseModels
{
    public class ResponseReport
    {
        [JsonProperty("ID")]
        public string Id { get; set; }

        [JsonProperty("REQUEST_CODE")]
        public string RequestCode { get; set; }

        [JsonProperty("FROM_DATE")]
        public string FromDate { get; set; }

        [JsonProperty("TO_DATE")]
        public string ToDate { get; set; }

        [JsonProperty("YEAR")]
        public string Year { get; set; }

        [JsonProperty("CYCLE")]
        public string Cycle { get; set; }

        [JsonProperty("DEPOSIT_NUMBER")]
        public string DepositNumber { get; set; }

        [JsonProperty("CUSTOMER_NUMBER")]
        public string CustomerNumber { get; set; }

        [JsonProperty("NATIONAL_CODE")]
        public string NationalCode { get; set; }

        [JsonProperty("CUSTOMER_FIRST_NAME")]
        public string CustomerFirstName { get; set; }

        [JsonProperty("CUSTOMER_LAST_NAME")]
        public string CustomerLastName { get; set; }

        [JsonProperty("DEPOSIT_TYPE_NAME")]
        public string DepositTypeName { get; set; }

        [JsonProperty("DEPOSIT_TYPE_NUMBER")]
        public string DepositTypeNumber { get; set; }

        [JsonProperty("DEPOSIT_TYPE_GROUP")]
        public string DepositTypeGroup { get; set; }

        [JsonProperty("CATEGORY_ID")]
        public string CategoryId { get; set; }

        [JsonProperty("CATEGORY_NAME")]
        public string CategoryName { get; set; }

        [JsonProperty("CUSTOMER_BRANCH_NAME")]
        public string CustomerBranchName { get; set; }

        [JsonProperty("OVERCOME_BRANCH_NAME")]
        public string OvercomeBranchName { get; set; }

        [JsonProperty("COUNT_DAY")]
        public string CountDay { get; set; }

        [JsonProperty("AMOUNT_CALCULATED")]
        public string AmountCalculated { get; set; }

        [JsonProperty("AVG_AMOUNT")]
        public string AvgAmount { get; set; }

        [JsonProperty("AVG_AMOUNT_SCORE")]
        public string AvgAmountScore { get; set; }

        [JsonProperty("SCORE")]
        public string Score { get; set; }

        [JsonProperty("ERROR_CODE")]
        public string ErrorCode { get; set; }

        [JsonProperty("ERROR_DESC")]
        public string ErrorDesc { get; set; }

        [JsonProperty("REMAIN_SCORE")]
        public string RemainScore { get; set; }


        [JsonProperty("USAGE_SCORE")]
        public string UsageScore { get; set; }
        
    }
}