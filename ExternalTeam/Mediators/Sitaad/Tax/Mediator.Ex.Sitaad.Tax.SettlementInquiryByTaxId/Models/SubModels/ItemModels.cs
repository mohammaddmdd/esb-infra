
using Newtonsoft.Json;
using System.Text.Json.Serialization;

namespace Mediator.Ex.Sitaad.Tax.SettlementInquiryByTaxId.Models.SubModels
{
    public class ItemResponse
    {
        [JsonProperty("id")]
        public long? Id { get; init; }

        [JsonProperty("invoiceId")]
        public long? InvoiceId { get; init; }

        [JsonProperty("buyerCredit")]
        public long? BuyerCredit { get; init; }

        [JsonProperty("buyerDeductibleCredit")]
        public long? BuyerDeductibleCredit { get; init; }

        [JsonProperty("buyerNonDeductibleCredit")]
        public long? BuyerNonDeductibleCredit { get; init; }

        [JsonProperty("buyerRole")]
        public int? BuyerRole { get; init; }

        [JsonProperty("paidAmount")]
        public long? PaidAmount { get; init; }

        [JsonProperty("nonDeductibleSharingPercent")]
        public decimal? NonDeductibleSharingPercent { get; init; }

        [JsonProperty("otherDutyAmount")]
        public long? OtherDutyAmount { get; init; }

        [JsonProperty("otherLegalAmount")]
        public long? OtherLegalAmount { get; init; }

        [JsonProperty("sellerRole")]
        public int? SellerRole { get; init; }

        [JsonProperty("sharingType")]
        public int? SharingType { get; init; }

        [JsonProperty("totalAmount")]
        public long? TotalAmount { get; init; }

        [JsonProperty("updateDate")]
        public string UpdateDate { get; init; } 

        [JsonProperty("vatAmount")]
        public long? VatAmount { get; init; }

        [JsonProperty("vatDebt")]
        public long? VatDebt { get; init; }

        [JsonProperty("paidVatAmount")]
        public long? PaidVatAmount { get; init; }

        [JsonProperty("taxExcludedAmount")]
        public long? TaxExcludedAmount { get; init; }

        [JsonProperty("createPeriodBuyerNonDeductibleCredit")]
        public long? CreatePeriodBuyerNonDeductibleCredit { get; init; }

        [JsonProperty("createPeriodBuyerDeductibleCredit")]
        public long? CreatePeriodBuyerDeductibleCredit { get; init; }

        [JsonProperty("details")]
        public DetailItemResponse Details { get; init; }

        [JsonProperty("productId")]
        public string ProductId { get; init; }

        [JsonProperty("vatRate")]
        public decimal? VatRate { get; init; }

        [JsonProperty("invoiceIssuanceDate")]
        public long? InvoiceIssuanceDate { get; init; } 

        [JsonProperty("invoiceCreateDate")]
        public long? InvoiceCreateDate { get; init; } 

        [JsonProperty("period")]
        public long? Period { get; init; }

        [JsonProperty("sourceCode")]
        public long? SourceCode { get; init; }
    }

    public class ItemResult
    {
        public long? SourceCode { get; init; }

        public long? InvoiceId { get; init; }

        public long? Id { get; set; }

        public int? SellerRole { get; set; }

        public decimal? BuyerCredit { get; set; }

        public decimal? BuyerDeductibleCredit { get; set; }

        public decimal? BuyerNonDeductibleCredit { get; set; }

        public int? BuyerRole { get; set; }

        public decimal? OtherDutyAmount { get; set; }

        public decimal? OtherLegalAmount { get; set; }

        public decimal? PaidAmount { get; set; }

        public decimal? PaidVatAmount { get; set; }

        public decimal? TotalAmount { get; set; }

        public decimal? VatAmount { get; set; }

        public decimal? TaxExcludedAmount { get; set; }

        public decimal? VatDebt { get; set; }

        public decimal? VatRate { get; set; }

        public int? SharingType { get; set; }

        public long? InvoiceIssuanceDate { get; init; }

        public long? InvoiceCreateDate { get; init; }

        public long? Period { get; init; }

        public decimal? NonDeductibleSharingPercent { get; set; }

        public string UpdateDate { get; set; }

        public string ProductId { get; set; }

        public decimal? CreatePeriodBuyerNonDeductibleCredit { get; set; }

        public decimal? CreatePeriodBuyerDeductibleCredit { get; set; }

        public DetailItemResult Details { get; set; }

        public static ItemResult Create(ItemResponse item)
        {
            if (item is null)
                return null;
            return new ItemResult
            {
               
                Id = item.Id,
                Period = item.Period,
                VatRate = item.VatRate,
                VatDebt = item.VatDebt,
                VatAmount = item.VatAmount,
                BuyerRole = item.BuyerRole,
                ProductId = item.ProductId,
                InvoiceId = item.InvoiceId,
                UpdateDate = item.UpdateDate,
                SellerRole = item.SellerRole,
                PaidAmount = item.PaidAmount,
                BuyerCredit = item.BuyerCredit,
                TotalAmount = item.TotalAmount,
                SharingType = item.SharingType,
                PaidVatAmount = item.PaidVatAmount,
                SourceCode = item.SourceCode,
                OtherDutyAmount = item.OtherDutyAmount,
                OtherLegalAmount = item.OtherLegalAmount,
                TaxExcludedAmount = item.TaxExcludedAmount,
                Details = DetailItemResult.Create(item.Details),
                InvoiceIssuanceDate = item.InvoiceIssuanceDate,
                InvoiceCreateDate = item.InvoiceCreateDate,
                BuyerDeductibleCredit = item.BuyerDeductibleCredit,
                BuyerNonDeductibleCredit = item.BuyerNonDeductibleCredit,
                NonDeductibleSharingPercent = item.NonDeductibleSharingPercent,
                CreatePeriodBuyerDeductibleCredit = item.CreatePeriodBuyerDeductibleCredit,
                CreatePeriodBuyerNonDeductibleCredit = item.CreatePeriodBuyerNonDeductibleCredit,
            };
        }
    }
}
