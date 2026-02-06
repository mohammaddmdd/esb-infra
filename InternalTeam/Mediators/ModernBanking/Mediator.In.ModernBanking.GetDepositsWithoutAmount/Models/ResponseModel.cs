
using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.In.ModernBanking.GetDepositsWithoutAmount.Models
{
    public class ResponseModel
    {
        [JsonProperty("isSatchel")]
        public bool IsSatchel { get; set; }

        [JsonProperty("isIdle")]
        public bool IsIdle { get; set; }

        [JsonProperty("isUnclaimed")]
        public bool IsUnclaimed { get; set; }

        [JsonProperty("isSatchelActive")]
        public bool IsSatchelActive { get; set; }

        [JsonProperty("shebaNumber")]
        public string ShebaNumber { get; set; }

        [JsonProperty("depositNumber")]
        public string DepositNumber { get; set; }

        [JsonProperty("branchName")]
        public string BranchName { get; set; }

        [JsonProperty("mainWithdrawTool")]
        public int MainWithdrawTool { get; set; }

        [JsonProperty("customersRelation")]
        public List<CustomerRelation> CustomersRelation { get; set; }

        [JsonProperty("haveWithdrawAccess")]
        public bool HaveWithdrawAccess { get; set; }

        [JsonProperty("userHaveWithdrawAccess")]
        public bool UserHaveWithdrawAccess { get; set; }

        [JsonProperty("kind")]
        public int Kind { get; set; }

        [JsonProperty("depositName")]
        public string DepositName { get; set; }

        [JsonProperty("withdrawPossibility")]
        public bool WithdrawPossibility { get; set; }

        [JsonProperty("isOuterDeposit")]
        public bool IsOuterDeposit { get; set; }

        [JsonProperty("depositType")]
        public DepositTypeResponse DepositType { get; set; }

        [JsonProperty("depositOpeningDate")]
        public string DepositOpeningDate { get; set; }

        [JsonProperty("depositOpeningDateObject")]
        public string DepositOpeningDateObject { get; set; }

        [JsonProperty("depositExpireDate")]
        public string DepositExpireDate { get; set; }

        [JsonProperty("depositExpireDateObject")]
        public string DepositExpireDateObject { get; set; }

        [JsonProperty("depositInterestDay")]
        public string DepositInterestDay { get; set; }

        [JsonProperty("depositInterestRate")]
        public string DepositInterestRate { get; set; }

        [JsonProperty("depositSupporterList")]
        public List<string> DepositSupporterList { get; set; }

        [JsonProperty("branchCode")]
        public string BranchCode { get; set; }

        [JsonProperty("serialNumber")]
        public string SerialNumber { get; set; }

        [JsonProperty("mainCustomerNumber")]
        public string MainCustomerNumber { get; set; }

        [JsonProperty("depositIsReal")]
        public bool DepositIsReal { get; set; }

        [JsonProperty("depositInterestNumber")]
        public string DepositInterestNumber { get; set; }
    }

    public class CustomerRelation
    {
        [JsonProperty("customerName")]
        public string CustomerName { get; set; }

        [JsonProperty("customerNumber")]
        public string CustomerNumber { get; set; }
        
        [JsonProperty("relationTitle")]
        public string RelationTitle { get; set; }

        [JsonProperty("relation")]
        public int Relation { get; set; }
    }
    public class DepositTypeResponse
    {
        [JsonProperty("number")]
        public string Number { get; set; }

        [JsonProperty("title")]
        public string Title { get; set; }

        [JsonProperty("depositTypeKind")]
        public int DepositTypeKind { get; set; }

        [JsonProperty("withdrawRight")]
        public bool WithdrawRight { get; set; }

        [JsonProperty("depositRight")]
        public bool DepositRight { get; set; }
    }

    public class ErrorModel
    {
        [JsonProperty("code")]
        public string Code { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }
    }
}