
using Newtonsoft.Json;

namespace Mediator.Dgt.PodDgt.GetAccountBill.Models.ResponseModels;

public class ResponseAccountBillResult
{
    [JsonProperty("accountName")]
    public string AccountName { get; set; }

    [JsonProperty("issuanceDate")]
    public long? IssuanceDate { get; set; }

    [JsonProperty("amount")]
    public decimal? Amount { get; set; }

    [JsonProperty("debtor")]
    public bool? Debtor { get; set; }

    [JsonProperty("afterTxAmount")]
    public decimal? AfterTxAmount { get; set; }

    [JsonProperty("description")]
    public string Description { get; set; }

    [JsonProperty("documentId")]
    public long? DocumentId { get; set; }

    [JsonProperty("txNumber")]
    public string TxNumber { get; set; }

    [JsonProperty("canceled")]
    public bool? Canceled { get; set; }

    [JsonProperty("currency")]
    public ResponseCurrency Currency { get; set; }

    [JsonProperty("entityType")]
    public string EntityType { get; set; }

    [JsonProperty("entityId")]
    public long? EntityId { get; set; }

    [JsonProperty("docItemId")]
    public long? DocItemId { get; set; }

    [JsonProperty("clientIp")]
    public string ClientIp { get; set; }

    [JsonProperty("depositNumber")]
    public string DepositNumber { get; set; }

    [JsonProperty("accountNumber")]
    public string AccountNumber { get; set; }

    [JsonProperty("special")]
    public bool? Special { get; set; }

    [JsonProperty("depositRight")]
    public bool? DepositRight { get; set; }

    [JsonProperty("currentWithdrawableAmount")]
    public decimal? CurrentWithdrawableAmount { get; set; }

    [JsonProperty("branchCode")]
    public string BranchCode { get; set; }

    [JsonProperty("completeBlock")]
    public bool? CompleteBlock { get; set; }

    [JsonProperty("partialBlock")]
    public bool? PartialBlock { get; set; }

    [JsonProperty("withdrawRight")]
    public bool? WithdrawRight { get; set; }

    [JsonProperty("depositTypeKind")]
    public string DepositTypeKind { get; set; }

    [JsonProperty("issuerClient")]
    public ResponseIssuerClient IssuerClient { get; set; }


}
