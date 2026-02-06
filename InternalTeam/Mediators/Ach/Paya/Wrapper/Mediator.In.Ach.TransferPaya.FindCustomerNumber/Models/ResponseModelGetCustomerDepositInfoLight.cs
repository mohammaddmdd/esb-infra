using Newtonsoft.Json;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace Mediator.In.Ach.TransferPaya.FindCustomerNumber.Models
{
    public partial class ResponseModelGetCustomerDepositInfoLight
    {
        [JsonProperty("IsSuccess")]
        public bool IsSuccess { get; set; }

        [JsonProperty("Message")]
        public string Message { get; set; }

        [JsonProperty("RsCode")]
        public long RsCode { get; set; }

        [JsonProperty("ResultData")]
        public ResultDataModel ResultData { get; set; }
    }

    public class ResultDataModel
    {
        public string DepositNumber { get; set; }
        public string MainCustomerNumber { get; set; }
        public string DepositTitle { get; set; }
        public string DepositTypeNumber { get; set; }
        public string DepositTypeTitle { get; set; }
        public string DepositState { get; set; }
        public List<CurrencyInfoVO> CurrencyInfo { get; set; }
        public string WithdrawRight { get; set; }
        public string BranchCode { get; set; }
        public string BranchName { get; set; }
        public string DepositIban { get; set; }
        public string IsSpecial { get; set; }
        public string IsLongTerm { get; set; }
        public string OpeningDate { get; set; }
        public List<string> WithdrawTool { get; set; }
        public string FollowCode { get; set; }
        public List<SignerInfoVO> SignerInfo { get; set; }
    }

    public class CurrencyInfoVO
    {
        public string CurrencyName { get; set; }
        public string CurrencySwiftCode { get; set; }
    }

    public class SignerInfoVO
    {
        public string Portion { get; set; }
        public string CustomerRelationWithDepositPersian { get; set; }
        public string CustomerRelationWithDepositEnglish { get; set; }
        public string FullName { get; set; }
        public string CustomerNumber { get; set; }
    }
}
