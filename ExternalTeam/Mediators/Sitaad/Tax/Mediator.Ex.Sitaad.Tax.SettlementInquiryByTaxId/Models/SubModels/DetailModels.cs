using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Tax.SettlementInquiryByTaxId.Models.SubModels
{
    public class DetailResponse
    {
        [JsonProperty("sellerAddress")]
        public string SellerAddress { get; init; }

        [JsonProperty("sellerType")]
        public string SellerType { get; init; }

        [JsonProperty("sellerPostalCode")]
        public string SellerPostalCode { get; init; }

        [JsonProperty("sellerBranchName")]
        public string SellerBranchName { get; init; }

        [JsonProperty("sellerProfileStatus")]
        public string SellerProfileStatus { get; init; }

        [JsonProperty("sellerVatDebt")]
        public long? SellerVatDebt { get; init; }

        [JsonProperty("buyerType")]
        public string BuyerType { get; init; }

        [JsonProperty("buyerTypeRaw")]
        public string BuyerTypeRaw { get; init; }

        [JsonProperty("buyerAddress")]
        public string BuyerAddress { get; init; }

        [JsonProperty("buyerPostalCode")]
        public string BuyerPostalCode { get; init; }

        [JsonProperty("buyerBranchName")]
        public string BuyerBranchName { get; init; }

        [JsonProperty("buyerProfileStatus")]
        public string BuyerProfileStatus { get; init; }

        [JsonProperty("buyerCredit")]
        public long? BuyerCredit { get; init; }

        [JsonProperty("buyerDeductibleCredit")]
        public long? BuyerDeductibleCredit { get; init; }

        [JsonProperty("buyerNonDeductibleCredit")]
        public long? BuyerNonDeductibleCredit { get; init; }

        [JsonProperty("article17TaxAmount")]
        public long? Article17TaxAmount { get; init; }

        [JsonProperty("totalBeforeDiscountAmount")]
        public long? TotalBeforeDiscountAmount { get; init; }

        [JsonProperty("totalAfterDiscountAmount")]
        public long? TotalAfterDiscountAmount { get; init; }

        [JsonProperty("settlementMethod")]
        public string SettlementMethod { get; init; }

        [JsonProperty("paidAmount")]
        public long? PaidAmount { get; init; }

        [JsonProperty("settlementAmount")]
        public long? SettlementAmount { get; init; }

        [JsonProperty("totalDiscountAmountRaw")]
        public long? TotalDiscountAmountRaw { get; init; }

        [JsonProperty("totalDiscountAmount")]
        public long? TotalDiscountAmount { get; init; }

        [JsonProperty("totalPaidVatAmount")]
        public long? TotalPaidVatAmount { get; init; }

        [JsonProperty("totalTaxExcludedAmount")]
        public long? TotalTaxExcludedAmount { get; init; }

        [JsonProperty("totalPaidOtherDutyAmount")]
        public long? TotalPaidOtherDutyAmount { get; init; }

        [JsonProperty("unpaidOtherDutyAmount")]
        public long? UnpaidOtherDutyAmount { get; init; }

        [JsonProperty("unpaidVatAmount")]
        public long? UnpaidVatAmount { get; init; }

        [JsonProperty("serial")]
        public string Serial { get; init; }

        [JsonProperty("lotteryPossibilityStatus")]
        public string LotteryPossibilityStatus { get; init; }

        [JsonProperty("buyerEconomicNumberRaw")]
        public string BuyerEconomicNumberRaw { get; init; }

        [JsonProperty("reactorUserId")]
        public string ReactorUserId { get; init; }
    }

    public class DetailResult
    {
        public string SellerAddress { get; set; }

        public string SellerType { get; set; }

        public string SellerPostalCode { get; set; }

        public string SellerBranchName { get; set; }

        public string SellerProfileStatus { get; set; }

        public decimal? SellerVatDebt { get; set; }

        public string BuyerType { get; set; }

        public string BuyerTypeRaw { get; set; }

        public string BuyerAddress { get; set; }

        public string BuyerPostalCode { get; set; }

        public string BuyerBranchName { get; set; }

        public string BuyerProfileStatus { get; set; }

        public decimal? BuyerCredit { get; set; }

        public decimal? BuyerDeductibleCredit { get; set; }

        public decimal? BuyerNonDeductibleCredit { get; set; }

        public decimal? Article17TaxAmount { get; set; }

        public decimal? TotalBeforeDiscountAmount { get; set; }

        public decimal? TotalAfterDiscountAmount { get; set; }

        public string SettlementMethod { get; set; }

        public decimal? PaidAmount { get; set; }

        public decimal? SettlementAmount { get; set; }

        public decimal? TotalDiscountAmountRaw { get; set; }

        public decimal? TotalDiscountAmount { get; set; }

        public decimal? TotalPaidVatAmount { get; set; }

        public decimal? TotalTaxExcludedAmount { get; set; }

        public decimal? TotalPaidOtherDutyAmount { get; set; }

        public decimal? UnpaidOtherDutyAmount { get; set; }

        public decimal? UnpaidVatAmount { get; set; }

        public string Serial { get; set; }

        public string LotteryPossibilityStatus { get; set; }

        public string BuyerEconomicNumberRaw { get; set; }

        public string ReactorUserId { get; set; }


        public static DetailResult Create(DetailResponse detail)
        {
            if (detail is null)
                return null;
            return new DetailResult 
            {
                BuyerEconomicNumberRaw = detail.BuyerEconomicNumberRaw,
                ReactorUserId = detail.ReactorUserId,
                SellerAddress = detail.SellerAddress,
                SellerBranchName = detail.SellerBranchName,
                SellerPostalCode = detail.SellerPostalCode,
                SellerProfileStatus = detail.SellerProfileStatus,
                SellerType = detail.SellerType,
                SellerVatDebt = detail.SellerVatDebt,
                Serial= detail.Serial,
                SettlementAmount = detail.SettlementAmount,
                SettlementMethod = detail.SettlementMethod,
                BuyerProfileStatus = detail.BuyerProfileStatus,
                BuyerAddress = detail.BuyerAddress,
                BuyerBranchName = detail.BuyerBranchName,
                BuyerCredit = detail.BuyerCredit,
                BuyerDeductibleCredit = detail.BuyerDeductibleCredit,
                BuyerNonDeductibleCredit = detail.BuyerNonDeductibleCredit,
                BuyerPostalCode = detail.BuyerPostalCode,
                BuyerType = detail.BuyerType,
                BuyerTypeRaw = detail.BuyerTypeRaw,
                TotalAfterDiscountAmount = detail.TotalAfterDiscountAmount,
                TotalBeforeDiscountAmount = detail.TotalBeforeDiscountAmount,
                TotalDiscountAmount = detail.TotalDiscountAmount,
                TotalDiscountAmountRaw = detail.TotalDiscountAmountRaw,
                TotalPaidOtherDutyAmount = detail.TotalPaidOtherDutyAmount,
                TotalPaidVatAmount = detail.TotalPaidVatAmount,
                TotalTaxExcludedAmount = detail.TotalTaxExcludedAmount,
                LotteryPossibilityStatus = detail.LotteryPossibilityStatus,
                UnpaidOtherDutyAmount = detail.UnpaidOtherDutyAmount,
                UnpaidVatAmount = detail.UnpaidVatAmount,
                Article17TaxAmount = detail.Article17TaxAmount,
                PaidAmount = detail.PaidAmount,
                };
        }
    }
}
