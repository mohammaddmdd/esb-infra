using Newtonsoft.Json;

namespace Mediator.In.Samsonite.IssueDocument.Models
{
    public class OutputRequestModel
    {
        [JsonProperty("requestId")]
        public string RequestId { get; set; }
        [JsonProperty("transferBillNumber")]
        public string TransferBillNumber { get; set; }
        [JsonProperty("documentTitle")]
        public string DocumentTitle { get; set; }
        [JsonProperty("terminalCode")]
        public string TerminalCode { get; set; }
        [JsonProperty("transactionChannel")]
        public int TransactionChannel { get; set; }
        [JsonProperty("transactionType")]
        public string TransactionType { get; set; }
        [JsonProperty("businessCode")]
        public string BusinessCode { get; set; }
        [JsonProperty("causeTypeCode")]
        public string CauseTypeCode { get; set; }
        [JsonProperty("documentItem")]
        public List<Item> DocumentItem { get; set; }
        [JsonProperty("transactionId")]
        public string TransactionId { get; set; }
        [JsonProperty("systemMetaData")]
        public Dictionary<string,string> SystemMetaData { get; set; }
        [JsonProperty("branchCode")]
        public string BranchCode { get; set; }


    }
    public class Item
    {
        [JsonProperty("isDebtor")]
        public bool IsDebtor { get; set; }
        [JsonProperty("accountNumber")]
        public string AccountNumber { get; set; }
        [JsonProperty("documentItemType")]
        public string DocumentItemType { get; set; }
        [JsonProperty("branchCode")]
        public string BranchCode { get; set; }
        [JsonProperty("withdrawalTool")]
        public string WithdrawalTool { get; set; }
        [JsonProperty("amount")]
        public long Amount { get; set; }
        [JsonProperty("comment")]
        public string Comment { get; set; }
        [JsonProperty("customerNumbers", NullValueHandling = NullValueHandling.Ignore, DefaultValueHandling = DefaultValueHandling.Ignore)]
        public List<string> CustomerNumbers { get; set; }
        [JsonProperty("systemMetaData", NullValueHandling = NullValueHandling.Ignore, DefaultValueHandling = DefaultValueHandling.Ignore)]
        public Dictionary<string, string> SystemMetaData { get; set; }

    }

    public enum TransactionChannel
    {
        POS=1 ,
        ATM=2,
        BATCH=3,
        TELLER=4,
        INTERNET=5,
        TELEPHONE=6,
        MOBILE=7,
        PINPAD=8,
        KIOSK=9,
        CARDPRESENTKIOSK=10
    }
}
