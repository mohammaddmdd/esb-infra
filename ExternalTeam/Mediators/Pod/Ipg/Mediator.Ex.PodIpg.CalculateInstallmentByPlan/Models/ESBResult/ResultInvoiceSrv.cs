using System.Collections.Generic;
using Mediator.Ex.PodIpg.CalculateInstallmentByPlan.Helpers;
using Newtonsoft.Json;
namespace Mediator.Ex.PodIpg.CalculateInstallmentByPlan.Models.ESBResult
{
    public class ResultInvoiceSrv
    {
        public long? Id { get; set; }
        public decimal? TotalAmountWithoutDiscount { get; set; }
        public decimal? DelegationAmount { get; set; }
        public decimal? TotalAmount { get; set; }
        public decimal? PayableAmount { get; set; }
        public decimal? Vat { get; set; }
        [JsonConverter(typeof(LongToDateConverter))]
        public long? DeliveryDate { get; set; }
        [JsonConverter(typeof(LongToDateConverter))]
        public long? IssuanceDate { get; set; }
        public string BillNumber { get; set; }
        public string IssuancePersianDate { get; set; }
        public string PaymentBillNumber { get; set; }
        public ResultBankGateway BankGateway { get; set; }
        public string TransactionReferenceId { get; set; }
        public string UniqueNumber { get; set; }
        public long? TrackerId { get; set; }
        public long? TerminalNumber { get; set; }
        public string Description { get; set; }
        [JsonConverter(typeof(LongToDateConverter))]
        public long? PaymentDate { get; set; }
        public bool? Payed { get; set; }
        public long? Serial { get; set; }
        public bool? Canceled { get; set; }
        [JsonConverter(typeof(LongToDateConverter))]
        public long? CancelDate { get; set; }
        public ResultBusiness Business { get; set; }
        public List<ResultInvoiceItemSrv> InvoiceItemSrvs { get; set; }
        public ResultGuild GuildSrv { get; set; }
        public ResultAddressSrv AddressSrv { get; set; }
        public ResultDestUser UserSrv { get; set; }
        public string PhoneNumber { get; set; }
        public string CellphoneNumber { get; set; }
        public bool? Closed { get; set; }
        public bool? VerificationNeeded { get; set; }
        [JsonConverter(typeof(LongToDateConverter))]
        public long? VerificationDate { get; set; }
        public long? EditedInvoiceId { get; set; }
        public string Wallet { get; set; }
        public string Metadata { get; set; }
        //public List<ResultInvoiceItemSrv> CustomerInvoice { get; set; }//Oh Oh on req
        public ResultInvoiceSrv CustomerInvoice { get; set; }//Oh Oh on req
        public List<ResultInvoiceSrv> SubInvoices { get; set; }//Oh Oh on req
        public bool? Safe { get; set; }
        public bool? PostVoucherEnabled { get; set; }
        public string ReferenceNumber { get; set; }
        public string LastFourDigitOfCardNumber { get; set; }
        public string MaskedCardNumber { get; set; }
        public ResultDestUser IssuerSrv { get; set; }
        [JsonConverter(typeof(LongToDateConverter))]
        public long? WillBePaidAt { get; set; }
        public bool? WillBeBlocked { get; set; }
        public long? WillBlockedFor { get; set; }
        public bool? WillBePaid { get; set; }
        public long? UnsafeCloseTimeOut { get; set; }
        public string PaymentToolCode { get; set; }
        public bool? BillSettled { get; set; }
        public bool? Withdrawable { get; set; }
        public string Rrn { get; set; }
        [JsonConverter(typeof(LongToDateConverter))]
        public long? ShaparakTransactionDate { get; set; }
        public ResultDestUser Payer { get; set; }
        public string DepositId { get; set; }
        public string DepositBillId { get; set; }
        public ResultCaller Caller { get; set; }
        public ResultShaparakTerminal ShaparakTerminal { get; set; }
        public bool? Edited { get; set; }
        public bool? SubInvoice { get; set; }
        public bool? Waiting { get; set; }
    }
}

