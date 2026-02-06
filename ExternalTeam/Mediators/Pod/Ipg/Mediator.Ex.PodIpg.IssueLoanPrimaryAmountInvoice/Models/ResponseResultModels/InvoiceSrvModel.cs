using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Ex.PodIpg.IssueLoanPrimaryAmountInvoice.Models.ResponseResultModels
{
    public class ResponseInvoiceSrv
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

        [JsonProperty("issuanceDate")]
        public long? IssuanceDate { get; set; }

        [JsonProperty("deliveryDate")]
        public long? DeliveryDate { get; set; }

        [JsonProperty("billNumber")]
        public string BillNumber { get; set; }

        [JsonProperty("issuancePersianDate")]
        public string IssuancePersianDate { get; set; }

        [JsonProperty("paymentBillNumber")]
        public string PaymentBillNumber { get; set; }

        [JsonProperty("bankGateway")]
        public ResponseBankGatewaySrv BankGateway { get; set; }

        [JsonProperty("transactionReferenceId")]
        public string TransactionReferenceId { get; set; }

        [JsonProperty("uniqueNumber")]
        public string UniqueNumber { get; set; }

        [JsonProperty("trackerId")]
        public long? TrackerId { get; set; }

        [JsonProperty("terminalNumber")]
        public long? TerminalNumber { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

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

        [JsonProperty("business")]
        public ResponseBusinessSoftSrv Business { get; set; }

        [JsonProperty("invoiceItemSrvs")]
        public List<ResponseInvoiceItemSrv> InvoiceItemSrvs { get; set; }

        [JsonProperty("guildSrv")]
        public ResponseGuildSrv GuildSrv { get; set; }

        [JsonProperty("addressSrv")]
        public ResponseAddressSrv AddressSrv { get; set; }

        [JsonProperty("userSrv")]
        public ResponseUserSrv UserSrv { get; set; }

        [JsonProperty("phoneNumber")]
        public string PhoneNumber { get; set; }

        [JsonProperty("cellphoneNumber")]
        public string CellphoneNumber { get; set; }

        [JsonProperty("closed")]
        public bool? Closed { get; set; }

        [JsonProperty("verificationNeeded")]
        public bool? VerificationNeeded { get; set; }

        [JsonProperty("verificationDate")]
        public long? VerificationDate { get; set; }

        [JsonProperty("editedInvoiceId")]
        public long? EditedInvoiceId { get; set; }

        [JsonProperty("wallet")]
        public string Wallet { get; set; }

        [JsonProperty("metadata")]
        public string Metadata { get; set; }

        [JsonProperty("customerInvoice")]
        public ResponseInvoiceSrv CustomerInvoice { get; set; }

        [JsonProperty("subInvoices")]
        public List<ResponseInvoiceSrv> SubInvoices { get; set; }

        [JsonProperty("safe")]
        public bool? Safe { get; set; }

        [JsonProperty("postVoucherEnabled")]
        public bool? PostVoucherEnabled { get; set; }

        [JsonProperty("referenceNumber")]
        public string ReferenceNumber { get; set; }

        [JsonProperty("lastFourDigitOfCardNumber")]
        public string LastFourDigitOfCardNumber { get; set; }

        [JsonProperty("maskedCardNumber")]
        public string MaskedCardNumber { get; set; }

        [JsonProperty("issuerSrv")]
        public ResponseUserSrv IssuerSrv { get; set; }

        [JsonProperty("willBePaidAt")]
        public long? WillBePaidAt { get; set; }

        [JsonProperty("willBeBlocked")]
        public bool? WillBeBlocked { get; set; }

        [JsonProperty("willBlockedFor")]
        public long? WillBlockedFor { get; set; }

        [JsonProperty("willBePaid")]
        public bool? WillBePaid { get; set; }

        [JsonProperty("unsafeCloseTimeOut")]
        public long? UnsafeCloseTimeOut { get; set; }

        [JsonProperty("paymentToolCode")]
        public string PaymentToolCode { get; set; }

        [JsonProperty("billSettled")]
        public bool? BillSettled { get; set; }

        [JsonProperty("withdrawable")]
        public bool? Withdrawable { get; set; }

        [JsonProperty("rrn")]
        public string Rrn { get; set; }

        [JsonProperty("shaparakTransactionDate")]
        public long? ShaparakTransactionDate { get; set; }

        [JsonProperty("payer")]
        public ResponseUserSrv Payer { get; set; }

        [JsonProperty("depositId")]
        public string DepositId { get; set; }

        [JsonProperty("depositBillId")]
        public string DepositBillId { get; set; }

        [JsonProperty("caller")]
        public ResponseUserSrv Caller { get; set; }

        [JsonProperty("shaparakTerminal")]
        public ResponseCmsTerminalSrv ShaparakTerminal { get; set; }

        [JsonProperty("waiting")]
        public bool? Waiting { get; set; }

        [JsonProperty("edited")]
        public bool? Edited { get; set; }

        [JsonProperty("subInvoice")]
        public bool? SubInvoice { get; set; }
    }
}
