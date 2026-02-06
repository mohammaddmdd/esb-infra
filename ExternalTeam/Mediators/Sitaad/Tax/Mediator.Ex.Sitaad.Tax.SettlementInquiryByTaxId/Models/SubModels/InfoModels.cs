using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Tax.SettlementInquiryByTaxId.Models.SubModels
{
      public class DataResponse
        {
            [JsonProperty("id")]
            public long? Id { get; set; }

            [JsonProperty("taxId")]
            public string TaxId { get; set; }

            [JsonProperty("uniqueId")]
            public string UniqueId { get; set; }

            [JsonProperty("type")]
            public int? Type { get; set; }

            [JsonProperty("pattern")]
            public int? Pattern { get; set; }

            [JsonProperty("subject")]
            public int? Subject { get; set; }

            [JsonProperty("status")]
            public int? Status { get; set; }

            [JsonProperty("previousStatus")]
            public int? PreviousStatus { get; set; }

            [JsonProperty("issuanceDate")]
            public string IssuanceDate { get; set; }

            [JsonProperty("cancellationDate")]
            public string CancellationDate { get; set; }

            [JsonProperty("sellerTaxProfileId")]
            public string SellerTaxProfileId { get; set; }

            [JsonProperty("sellerEconomicNumber")]
            public string SellerEconomicNumber { get; set; }

            [JsonProperty("sellerPeriod")]
            public long? SellerPeriod { get; set; }

            [JsonProperty("sellerRole")]
            public int? SellerRole { get; set; }

            [JsonProperty("sellerIdentity")]
            public string SellerIdentity { get; set; }

            [JsonProperty("sellerNeedAction")]
            public int? SellerNeedAction { get; set; }

            [JsonProperty("sellerBranchCode")]
            public string SellerBranchCode { get; set; }

            [JsonProperty("sellerBrandName")]
            public string SellerBrandName { get; set; }

            [JsonProperty("sellerName")]
            public string SellerName { get; set; }

            [JsonProperty("sellerCountingStatus")]
            public int? SellerCountingStatus { get; set; }

            [JsonProperty("buyerTaxProfileId")]
            public string BuyerTaxProfileId { get; set; }

            [JsonProperty("buyerEconomicNumber")]
            public string BuyerEconomicNumber { get; set; }

            [JsonProperty("buyerPeriod")]
            public int? BuyerPeriod { get; set; }

            [JsonProperty("buyerRole")]
            public int? BuyerRole { get; set; }

            [JsonProperty("buyerIdentity")]
            public string BuyerIdentity { get; set; }

            [JsonProperty("buyerNeedAction")]
            public int? BuyerNeedAction { get; set; }

            [JsonProperty("buyerBranchCode")]
            public string BuyerBranchCode { get; set; }

            [JsonProperty("buyerBrandName")]
            public string BuyerBrandName { get; set; }

            [JsonProperty("buyerName")]
            public string BuyerName { get; set; }

            [JsonProperty("approvalAbility")]
            public int? ApprovalAbility { get; set; }

            [JsonProperty("exportStatus")]
            public string ExportStatus { get; set; }

            [JsonProperty("article6Status")]
            public int? Article6Status { get; set; }

            [JsonProperty("totalAmount")]
            public decimal? TotalAmount { get; set; }

            [JsonProperty("totalVatAmount")]
            public decimal? TotalVatAmount { get; set; }

            [JsonProperty("totalOtherDutyAmount")]
            public decimal? TotalOtherDutyAmount { get; set; }

            [JsonProperty("createDate")]
            public string CreateDate { get; set; }

            [JsonProperty("updateDate")]
            public string UpdateDate { get; set; }

            [JsonProperty("notCountingAddingDate")]
            public string NotCountingAddingDate { get; set; }

            [JsonProperty("exportStatusChangeDate")]
            public string ExportStatusChangeDate { get; set; }

            [JsonProperty("notCountingRemovalDate")]
            public string NotCountingRemovalDate { get; set; }

            [JsonProperty("reactionDate")]
            public string ReactionDate { get; set; }

            [JsonProperty("fiscalId")]
            public string FiscalId { get; set; }

            [JsonProperty("cancellerInvoiceCreateDate")]
            public string CancellerInvoiceCreateDate { get; set; }

            [JsonProperty("cancellerInvoiceIssuanceDate")]
            public string CancellerInvoiceIssuanceDate { get; set; }

            [JsonProperty("endPreviousPeriodCountingStatus")]
            public int? EndPreviousPeriodCountingStatus { get; set; }

            [JsonProperty("startPreviousPeriodCountingStatus")]
            public int? StartPreviousPeriodCountingStatus { get; set; }

            [JsonProperty("previousExportStatus")]
            public string PreviousExportStatus { get; set; }

            [JsonProperty("sellerCallStatus")]
            public int? SellerCallStatus { get; set; }

            [JsonProperty("buyerCallStatus")]
            public int? BuyerCallStatus { get; set; }

            [JsonProperty("contractId")]
            public string ContractId { get; set; }

            [JsonProperty("contractBrokerageId")]
            public string ContractBrokerageId { get; set; }

            [JsonProperty("parentId")]
            public string ParentId { get; set; }

            [JsonProperty("referenceId")]
            public string ReferenceId { get; set; }

            [JsonProperty("metadata")]
            public MetadataResponse Metadata { get; set; }

            [JsonProperty("details")]
            public DetailResponse Detail { get; set; }

            [JsonProperty("items")]
            public List<ItemResponse> Items { get; set; }

            [JsonProperty("payments")]
            public List<PaymentResponse> Payments { get; set; }
        }

    
}
