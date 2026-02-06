using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.In.Core.TransferPodToPasargad.Order.Models
{
    public class InputRequestModel
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string TransactionId { get; set; }

        public string SrcUserId { get; set; }
        public string GuildCode { get; set; }
        public string Wallet { get; set; }
        public string WithdrawalTool { get; set; }
        public string ItemSOC { get; set; }
        public string IsoCode { get; set; }
        public string IssueType { get; set; } = "CashWithdrawalFromPod";
        public string TransferBillNumber { get; set; }
        public string DocumentExtraInfoIgnoreSayahBizCheck { get; set; }
        public string DocumentTitle { get; set; } 
        public string TransactionChannel { get; set; }
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string DetailType { get; set; }
        public string PersonnelCode { get; set; }
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string SrcAccountNumber { get; set; }

        public string SrcDocumentItemType { get; set; }

        public string DesDocumentItemType { get; set; }
        public string ItemBrokerage { get; set; }

        public string DesAccountNumber { get; set; } 
        public string BranchCode { get; set; }
        [JsonProperty(Required = Required.Always)]
        public decimal Amount { get; set; }
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string Comment { get; set; }
        public string SrcBillNumber { get; set; }
        public string DesBillNumber { get; set; }
        public List<string> SrcCustomerNumbers { get; set; }
        public List<string> DesCustomerNumbers { get; set; }
        public List<Detail> SrcSystemMetaData { get; set; }
        public List<Detail> DestSystemMetaData { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(yyyy/MM/dd)")]
        public string WorkingDate { get; set; }
        public string SourceTransactionTypeCodes { get; set; }
        public string DestTransactionTypeCodes { get; set; }
        public string TransactionType { get; set; }
        public string TrxTerminalId { get; set; }
        public string TrxTerminalIp { get; set; }
        public bool Reversible { get; set; } = true; 

    }
    public enum TransferType
    {
        WITHDRAWFROMACCOUNT = 0
    }
}
