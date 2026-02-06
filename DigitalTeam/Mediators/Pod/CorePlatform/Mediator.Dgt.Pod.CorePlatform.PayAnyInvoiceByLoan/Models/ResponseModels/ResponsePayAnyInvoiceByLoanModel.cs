using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.CorePlatform.PayAnyInvoiceByLoan.Models.ResponseModels
{
    public class ResponsePayAnyInvoiceByLoan
    {
        [JsonProperty("id")]
        public long? Id { get; set; }

        [JsonProperty("totalAmountWithoutDiscount")]
        public decimal? TotalAmountWithoutDiscount { get; set; }

        [JsonProperty("delegationAmount")]
        public decimal? DelegationAmount { get; set; }

        [JsonProperty("totalAmount")]
        public decimal? TotalAmount { get; set; }

        [JsonProperty("payableAmount")]
        public decimal? PayableAmount { get; set; }

        [JsonProperty("vat")]
        public decimal? Vat { get; set; }

        [JsonProperty("clearAmount")]
        public decimal? ClearAmount { get; set; }

        [JsonProperty("issuanceDate")]
        public long? IssuanceDate { get; set; }

        [JsonProperty("deliveryDate")]
        public long? DeliveryDate { get; set; }

        [JsonProperty("paymentBillNumber")]
        public string PaymentBillNumber { get; set; }

        [JsonProperty("uniqueNumber")]
        public string UniqueNumber { get; set; }

        [JsonProperty("paymentDate")]
        public long? PaymentDate { get; set; }

        [JsonProperty("payed")]
        public bool? Payed { get; set; }

        [JsonProperty("serial")]
        public long? Serial { get; set; }

        [JsonProperty("canceled")]
        public bool? Canceled { get; set; }

        [JsonProperty("cancelDate")]
        public long? CancelDate { get; set; }

        [JsonProperty("willCancelAfterTimeout")]
        public long? WillCancelAfterTimeout { get; set; }

        [JsonProperty("cancelTimeoutInSeconds")]
        public long? CancelTimeoutInSeconds { get; set; }

        [JsonProperty("business")]
        public ResponseBusiness Business { get; set; }

        [JsonProperty("guildSrv")]
        public ResponseGuildSrv GuildSrv { get; set; }

        [JsonProperty("userSrv")]
        public ResponseUserSrv UserSrv { get; set; }

        [JsonProperty("cellphoneNumber")]
        public string CellphoneNumber { get; set; }

        [JsonProperty("closed")]
        public bool? Closed { get; set; }

        [JsonProperty("verificationNeeded")]
        public bool? VerificationNeeded { get; set; }

        [JsonProperty("wallet")]
        public string Wallet { get; set; }

        [JsonProperty("safe")]
        public bool? Safe { get; set; }

        [JsonProperty("postVoucherEnabled")]
        public bool? PostVoucherEnabled { get; set; }

        [JsonProperty("referenceNumber")]
        public string ReferenceNumber { get; set; }

        [JsonProperty("willBeBlocked")]
        public bool? WillBeBlocked { get; set; }

        [JsonProperty("willBePaid")]
        public bool? WillBePaid { get; set; }

        [JsonProperty("unsafeCloseTimeOut")]
        public long? UnsafeCloseTimeOut { get; set; }

        [JsonProperty("paymentToolCode")]
        public string PaymentToolCode { get; set; }

        [JsonProperty("withdrawable")]
        public bool? Withdrawable { get; set; }

        [JsonProperty("shaparakTransactionDate")]
        public long? ShaparakTransactionDate { get; set; }

        [JsonProperty("payer")]
        public ResponsePayer Payer { get; set; }

        [JsonProperty("depositId")]
        public string DepositId { get; set; }

        [JsonProperty("depositBillId")]
        public string DepositBillId { get; set; }

        [JsonProperty("caller")]
        public ResponseCaller Caller { get; set; }

        [JsonProperty("issuanceDocumentDate")]
        public long? IssuanceDocumentDate { get; set; }

        [JsonProperty("closeDate")]
        public long? CloseDate { get; set; }

        [JsonProperty("canPayByClearing")]
        public bool? CanPayByClearing { get; set; }

        [JsonProperty("edited")]
        public bool? Edited { get; set; }

        [JsonProperty("waiting")]
        public bool? Waiting { get; set; }

        [JsonProperty("subInvoice")]
        public bool? SubInvoice { get; set; }
    }
}
