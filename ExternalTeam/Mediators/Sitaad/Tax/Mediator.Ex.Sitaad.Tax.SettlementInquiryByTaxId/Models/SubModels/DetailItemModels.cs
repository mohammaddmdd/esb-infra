
using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Tax.SettlementInquiryByTaxId.Models.SubModels
{
    public class DetailItemResponse
    {
        [JsonProperty("descriptionRaw")]
        public string DescriptionRaw { get; init; }

        [JsonProperty("description")]
        public string Description { get; init; }

        [JsonProperty("unit")]
        public string Unit { get; init; }

        [JsonProperty("quantity")]
        public string Quantity { get; init; }

        [JsonProperty("fee")]
        public decimal? Fee { get; init; }

        [JsonProperty("paidAmountRaw")]
        public string PaidAmountRaw { get; init; }

        [JsonProperty("beforeDiscountAmount")]
        public decimal? BeforeDiscountAmount { get; init; }

        [JsonProperty("discountAmount")]
        public decimal? DiscountAmount { get; init; }

        [JsonProperty("afterDiscountAmount")]
        public decimal? AfterDiscountAmount { get; init; }

        [JsonProperty("otherDutyDescription")]
        public string OtherDutyDescription { get; init; }

        [JsonProperty("otherDutyRate")]
        public double? OtherDutyRate { get; init; }

        [JsonProperty("otherLegalDescription")]
        public string OtherLegalDescription { get; init; }

        [JsonProperty("otherLegalRate")]
        public double? OtherLegalRate { get; init; }

        [JsonProperty("paidOtherDutyAmount")]
        public decimal? PaidOtherDutyAmount { get; init; }

        [JsonProperty("constructionFee")]
        public string ConstructionFee { get; init; }

        [JsonProperty("sellerProfit")]
        public string SellerProfit { get; init; }

        [JsonProperty("brokerageCost")]
        public string BrokerageCost { get; init; }

        [JsonProperty("additionalCost")]
        public string AdditionalCost { get; init; }

        [JsonProperty("currencyType")]
        public string CurrencyType { get; init; }

        [JsonProperty("currencyFee")]
        public string CurrencyFee { get; init; }

        [JsonProperty("currencyAmount")]
        public decimal? CurrencyAmount { get; init; }

        [JsonProperty("exchangeRate")]
        public string ExchangeRate { get; init; }
               
        [JsonProperty("paidVatAmountRaw")]
        public string PaidVatAmountRaw { get; init; }

        [JsonProperty("sharingEventId")]
        public string SharingEventId { get; init; }

        [JsonProperty("netWeight")]
        public string NetWeight { get; init; }

        [JsonProperty("rialAmount")]
        public string RialAmount { get; init; }

        [JsonProperty("exportVatRate")]
        public string ExportVatRate { get; init; }

        [JsonProperty("exportVatAmount")]
        public string ExportVatAmount { get; init; }

        [JsonProperty("exportOtherDutyRate")]
        public string ExportOtherDutyRate { get; init; }

        [JsonProperty("exportOtherDutyAmount")]
        public string ExportOtherDutyAmount { get; init; }

        [JsonProperty("exportOtherLegalRate")]
        public string ExportOtherLegalRate { get; init; }

        [JsonProperty("sellerBrokerageContractNumber")]
        public string SellerBrokerageContractNumber { get; init; }

        [JsonProperty("exportOtherLegalAmount")]
        public string ExportOtherLegalAmount { get; init; }

        [JsonProperty("buyBrokerClientReactionDate")]
        public string BuyBrokerClientReactionDate { get; init; }

        [JsonProperty("buyBrokerClientReactionStatus")]
        public string BuyBrokerClientReactionStatus { get; init; }

        [JsonProperty("sellBrokerClientReactionDate")]
        public string SellBrokerClientReactionDate { get; init; }

        [JsonProperty("sellBrokerClientReactionStatus")]
        public string SellBrokerClientReactionStatus { get; init; }

        [JsonProperty("sellerBrokerageContractNumberRaw")]
        public string SellerBrokerageContractNumberRaw { get; init; }

        [JsonProperty("buyerBrokerageContractNumber")]
        public string BuyerBrokerageContractNumber { get; init; }
    }

    public class DetailItemResult
    {
        public string SellerProfit { get; set; }

        public string BuyerBrokerageContractNumber { get; set; }

        public string SellerBrokerageContractNumber { get; set; }

        public string ExportOtherLegalRate { get; set; }

        public string BuyBrokerClientReactionDate { get; set; }

        public string BuyBrokerClientReactionStatus { get; set; }

        public string SellBrokerClientReactionStatus { get; set; }

        public string ExportOtherDutyAmount { get; set; }

        public string PaidVatAmountRaw { get; init; }

        public string ExportOtherDutyRate { get; init; }

        public string ExportVatRate { get; init; }

        public string ExportVatAmount { get; init; }

        public string NetWeight { get; init; }

        public string RialAmount { get; init; }

        public string SellerBrokerageContractNumberRaw { get; init; }

        public string SharingEventId { get; init; }

        public string ExportOtherLegalAmount { get; init; }

        public string ExchangeRate { get; set; }

        public decimal? CurrencyAmount { get; set; }

        public string CurrencyFee { get; set; }

        public string CurrencyType { get; set; }

        public string AdditionalCost { get; set; }

        public string BrokerageCost { get; set; }

        public string DescriptionRaw { get; init; }

        public string Description { get; init; }

        public string Unit { get; init; }

        public string ConstructionFee { get; init; }

        public string Quantity { get; init; }

        public decimal? Fee { get; init; }

        public string PaidAmountRaw { get; init; }

        public decimal? BeforeDiscountAmount { get; init; }

        public decimal? DiscountAmount { get; init; }

        public decimal? AfterDiscountAmount { get; init; }

        public string OtherDutyDescription { get; init; }

        public double? OtherDutyRate { get; init; }

        public string OtherLegalDescription { get; init; }

        public string SellBrokerClientReactionDate { get; init; }

        public double? OtherLegalRate { get; init; }

        public decimal? PaidOtherDutyAmount { get; init; }

        public static DetailItemResult Create(DetailItemResponse detailItem)
        {
            if (detailItem is null)
                return null;
            return new DetailItemResult
            {
                Fee = detailItem.Fee,
                Unit = detailItem.Unit,
                ExportOtherDutyAmount = detailItem.ExportOtherDutyAmount,
                ExportOtherLegalAmount = detailItem.ExportOtherLegalAmount,
                SellBrokerClientReactionDate = detailItem.SellBrokerClientReactionDate,
                BuyerBrokerageContractNumber = detailItem.BuyerBrokerageContractNumber,
                SellerBrokerageContractNumber = detailItem.SellerBrokerageContractNumber,
                BuyBrokerClientReactionStatus = detailItem.BuyBrokerClientReactionStatus,
                BuyBrokerClientReactionDate = detailItem.BuyBrokerClientReactionDate,
                ExportOtherLegalRate = detailItem.ExportOtherLegalRate,
                ExportOtherDutyRate = detailItem.ExportOtherDutyRate,
                SharingEventId = detailItem.SharingEventId,
                ExportVatAmount = detailItem.ExportVatAmount,
                ExportVatRate = detailItem.ExportVatRate,
                NetWeight = detailItem.NetWeight,
                RialAmount = detailItem.RialAmount,
                CurrencyFee = detailItem.CurrencyFee,
                ExchangeRate = detailItem.ExchangeRate,
                CurrencyType = detailItem.CurrencyType,
                CurrencyAmount = detailItem.CurrencyAmount,
                AdditionalCost = detailItem.AdditionalCost,
                BrokerageCost = detailItem.BrokerageCost,
                SellerProfit = detailItem.SellerProfit,
                ConstructionFee = detailItem.ConstructionFee,
                Description = detailItem.Description,
                DescriptionRaw = detailItem.DescriptionRaw,
                OtherDutyDescription = detailItem.OtherDutyDescription,
                OtherDutyRate = detailItem.OtherDutyRate,
                OtherLegalDescription = detailItem.OtherLegalDescription,
                OtherLegalRate = detailItem.OtherLegalRate,
                PaidOtherDutyAmount =detailItem.PaidOtherDutyAmount,
                PaidAmountRaw = detailItem.PaidAmountRaw,
                AfterDiscountAmount = detailItem.AfterDiscountAmount,
                BeforeDiscountAmount = detailItem.BeforeDiscountAmount,
                DiscountAmount = detailItem.DiscountAmount,
                PaidVatAmountRaw = detailItem.PaidVatAmountRaw,
                Quantity = detailItem.Quantity,
                SellBrokerClientReactionStatus = detailItem.SellBrokerClientReactionStatus,
                SellerBrokerageContractNumberRaw = detailItem.SellerBrokerageContractNumberRaw,
            };
        }
    }
}
