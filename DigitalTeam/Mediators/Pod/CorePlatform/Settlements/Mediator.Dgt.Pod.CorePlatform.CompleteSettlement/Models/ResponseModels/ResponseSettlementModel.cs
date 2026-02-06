using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Dgt.Pod.CorePlatform.CompleteSettlement.Models.ResponseModels
{
    public class ResponseSettlement
    {
        [JsonProperty("id")]
        public long? Id { get; set; }

        [JsonProperty("amount")]
        public decimal? Amount { get; set; }

        [JsonProperty("settleDate")]
        public long? SettleDate { get; set; }

        [JsonProperty("status")]
        public string Status { get; set; }

        [JsonProperty("toolId")]
        public string ToolId { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("doneDate")]
        public long? DoneDate { get; set; }

        [JsonProperty("referenceId")]
        public string ReferenceId { get; set; }

        [JsonProperty("esbRequestTransactionId")]
        public string EsbRequestTransactionId { get; set; }

        [JsonProperty("documentItemId")]
        public long? DocumentItemId { get; set; }

        [JsonProperty("returnDepositNumber")]
        public string ReturnDepositNumber { get; set; }

        [JsonProperty("firstName")]
        public string FirstName { get; set; }

        [JsonProperty("lastName")]
        public string LastName { get; set; }

        #region Properties With JsonIgnore

        [JsonIgnore]
        [JsonProperty("customerProfileSrv")]
        public ResponseCustomerProfile CustomerProfileSrv { get; set; }

        [JsonIgnore]
        [JsonProperty("requestDate")]
        public long? RequestDate { get; set; }

        [JsonIgnore]
        [JsonProperty("customerAmountSrvs")]
        public List<ResponseCustomerAmount> CustomerAmountSrvs { get; set; }

        [JsonIgnore]
        [JsonProperty("currency")]
        public ResponseCurrency Currency { get; set; }

        [JsonIgnore]
        [JsonProperty("toolCode")]
        public string ToolCode { get; set; }

        [JsonIgnore]
        [JsonProperty("settlementLogSrvs")]
        public List<ResponseSettlementLog> SettlementLogSrvs { get; set; }

        [JsonIgnore]
        [JsonProperty("wallet")]
        public string Wallet { get; set; }

        [JsonIgnore]
        [JsonProperty("walletSrv")]
        public ResponseWalletCurrency WalletSrv { get; set; }

        //[JsonIgnore]
        [JsonProperty("uniqueId")]
        public string UniqueId { get; set; }

        [JsonIgnore]
        [JsonProperty("instant")]
        public bool? Instant { get; set; }

        [JsonIgnore]
        [JsonProperty("sendToBankDate")]
        public long? SendToBankDate { get; set; }

        [JsonIgnore]
        [JsonProperty("cancelDate")]
        public long? CancelDate { get; set; }

        [JsonIgnore]
        [JsonProperty("caller")]
        public ResponseCaller Caller { get; set; }

        [JsonIgnore]
        [JsonProperty("invoiceIds")]
        public List<long?> InvoiceIds { get; set; }

        [JsonIgnore]
        [JsonProperty("paymentId")]
        public string PaymentId { get; set; }

        [JsonIgnore]
        [JsonProperty("withdrawPaymentId")]
        public string WithdrawPaymentId { get; set; }

        [JsonIgnore]
        [JsonProperty("guildSrv")]
        public ResponseGuild GuildSrv { get; set; }

        [JsonIgnore]
        [JsonProperty("businessSoftSrv")]
        public ResponseBusinessSoft BusinessSoftSrv { get; set; }

        #endregion
        
        [JsonProperty("detailType")]
        public ResponseDetailType DetailType { get; set; }

        [JsonProperty("sourceDescription")]
        public string SourceDescription { get; set; }



    }
}