using Newtonsoft.Json;
using System.Text.Json.Serialization;

namespace Mediator.Ex.Sitaad.Tax.SettlementInquiryByTaxId.Models.SubModels
{
    public class PaymentResponse
    {
        [JsonProperty("id")]
        public long? Id { get; init; }

        [JsonProperty("paidAmount")]
        public decimal? PaidAmount { get; init; }

        [JsonProperty("status")]
        public int? Status { get; init; }

        [JsonProperty("article6Status")]
        public int? Article6Status { get; init; }

        [JsonProperty("buyerCredit")]
        public long? BuyerCredit { get; init; }

        [JsonProperty("buyerDeductibleCredit")]
        public long? BuyerDeductibleCredit { get; init; }

        [JsonProperty("buyerNonDeductibleCredit")]
        public long? BuyerNonDeductibleCredit { get; init; }

        [JsonProperty("reactionDate")]
        public string ReactionDate { get; init; }

        [JsonProperty("cancellationDate")]
        public string CancellationDate { get; set; }

        [JsonProperty("createDate")]
        public string CreateDate { get; init; } 

        [JsonProperty("invoiceId")]
        public long? InvoiceId { get; init; }

        [JsonProperty("otherDutyAmount")]
        public decimal? OtherDutyAmount { get; init; }

        [JsonProperty("paymentDate")]
        public string PaymentDate { get; init; } 

        [JsonProperty("registrar")]
        public long? Registrar { get; init; }

        [JsonProperty("sellerDebt")]
        public long? SellerDebt { get; init; }

        [JsonProperty("updateDate")]
        public string UpdateDate { get; init; } 

        [JsonProperty("paidVatAmount")]
        public decimal? PaidVatAmount { get; init; }

        [JsonProperty("details")]
        public DetailPaymentResponse Details { get; init; }

        [JsonProperty("invoiceIssuanceDate")]
        public long? InvoiceIssuanceDate { get; init; } 

        [JsonProperty("invoiceCreateDate")]
        public long? InvoiceCreateDate { get; init; } 

        [JsonProperty("period")]
        public long? Period { get; init; }
    }

    public class PaymentResult
    {
        public long? Id { get; set; }

        public long? InvoiceIssuanceDate { get; set; }

        public long? Period { get; set; }

        public long? InvoiceId { get; set; }

        public long? InvoiceCreateDate { get; set; }

        public string PaymentDate { get; set; }

        public decimal? PaidAmount { get; set; }

        public decimal? PaidVatAmount { get; set; }

        public decimal? OtherDutyAmount { get; set; }

        public int? Status { get; set; }

        public string ReactionDate { get; set; }

        public long? SellerDebt { get; set; }

        public string CancellationDate { get; set; }

        public long? BuyerCredit { get; set; }

        public long? BuyerNonDeductibleCredit { get; set; }

        public long? BuyerDeductibleCredit { get; set; }

        public long? Registrar { get; set; }

        public int? Article6Status { get; set; }

        public string CreateDate { get; set; }

        public string UpdateDate { get; set; }

        public DetailPaymentResult Details { get; set; }

        public static PaymentResult Create(PaymentResponse payment)
        {
            if (payment is null)
                return null;
            return new PaymentResult
            {
                Id = payment.Id,
                Status = payment.Status,
                Period = payment.Period,
                Registrar = payment.Registrar,
                InvoiceId = payment.InvoiceId,
                CreateDate = payment.CreateDate,
                UpdateDate = payment.UpdateDate,
                SellerDebt = payment.SellerDebt,
                PaidAmount = payment.PaidAmount,
                PaymentDate = payment.PaymentDate,
                BuyerCredit = payment.BuyerCredit,
                ReactionDate = payment.ReactionDate,
                PaidVatAmount = payment.PaidVatAmount,
                Article6Status = payment.Article6Status,
                OtherDutyAmount = payment.OtherDutyAmount,
                CancellationDate = payment.CancellationDate,
                InvoiceCreateDate = payment.InvoiceCreateDate,
                InvoiceIssuanceDate = payment.InvoiceIssuanceDate,
                Details = DetailPaymentResult.Create(payment.Details),
                BuyerDeductibleCredit = payment.BuyerDeductibleCredit,
                BuyerNonDeductibleCredit = payment.BuyerNonDeductibleCredit,

            };
        }
    }
}
