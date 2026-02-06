using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Ex.Sitaad.Tax.SettlementInquiryByTaxId.Models.SubModels
{
    public class ResultData
    {
        public long? Id { get; set; }

        public string TaxId { get; set; }
        
        public string UniqueId { get; set; }
        
        public int? Type { get; set; }
        
        public int? Pattern { get; set; }
       
        public int? Subject { get; set; }
        
        public int? Status { get; set; }
        
        public int? PreviousStatus { get; set; }
        
        public string IssuanceDate { get; set; }
        
        public string CancellationDate { get; set; }
        
        public string SellerTaxProfileId { get; set; }
        
        public string SellerEconomicNumber { get; set; }
       
        public long? SellerPeriod { get; set; }
        
        public int? SellerRole { get; set; }
        
        public string SellerIdentity { get; set; }
        
        public int? SellerNeedAction { get; set; }
        
        public string SellerBranchCode { get; set; }
                
        public string SellerName { get; set; }
        
        public int? SellerCountingStatus { get; set; }
       
        public string BuyerTaxProfileId { get; set; }
        
        public string BuyerEconomicNumber { get; set; }
       
        public int? BuyerPeriod { get; set; }
       
        public int? BuyerRole { get; set; }

        public string ExportStatus { get; set; }

        public string BuyerIdentity { get; set; }
   
        public int? BuyerNeedAction { get; set; }
        
        public string BuyerBranchCode { get; set; }
        
        public string BuyerBrandName { get; set; }
        
        public string BuyerName { get; set; }
      
        public int? ApprovalAbility { get; set; }
               
        public int? Article6Status { get; set; }
        
        public decimal? TotalAmount { get; set; }
      
        public decimal? TotalVatAmount { get; set; }
      
        public decimal? TotalOtherDutyAmount { get; set; }

        public string ContractId { get; set; }

        public string ContractBrokerageId { get; set; }

        public string ParentId { get; set; }

        public string ReferenceId { get; set; }

        public string SellerBrandName { get; set; }

        public string CreateDate { get; set; }
        
        public string UpdateDate { get; set; }
                      
        public string ReactionDate { get; set; }
       
        public string FiscalId { get; set; }
                    
        public int? EndPreviousPeriodCountingStatus { get; set; }
      
        public int? StartPreviousPeriodCountingStatus { get; set; }
               
        public int? SellerCallStatus { get; set; }

        public int? BuyerCallStatus { get; set; }

        public string NotCountingAddingDate { get; set; }

        public string ExportStatusChangeDate { get; set; }

        public string NotCountingRemovalDate { get; set; }

        public string CancellerInvoiceCreateDate { get; set; }

        public string CancellerInvoiceIssuanceDate { get; set; }

        public string PreviousExportStatus { get; set; }

        public MetadataResult Metadata { get; set; }

        public DetailResult Details { get; set; }
    
        public List<ItemResult> Items { get; set; }
      
        public List<PaymentResult> Payments { get; set; }

        public static ResultData Create(DataResponse info)
        {
            if (info == null) return null;
            return new ResultData
            {
                Id = info.Id,
                PreviousExportStatus = info.PreviousExportStatus,
                CancellerInvoiceCreateDate = info.CancellerInvoiceCreateDate,
                CancellerInvoiceIssuanceDate = info.CancellerInvoiceIssuanceDate,
                NotCountingAddingDate = info.NotCountingAddingDate,
                NotCountingRemovalDate = info.NotCountingRemovalDate,
                ExportStatusChangeDate = info.ExportStatusChangeDate,
                ContractId = info.ContractId,
                ContractBrokerageId = info.ContractBrokerageId,
                ParentId = info.ParentId,
                ReferenceId = info.ReferenceId,
                TaxId = info.TaxId,
                UniqueId = info.UniqueId,
                Type = info.Type,
                Pattern = info.Pattern,
                Subject = info.Subject,
                Status = info.Status,
                PreviousStatus = info.PreviousStatus,
                IssuanceDate = info.IssuanceDate,
                CancellationDate = info.CancellationDate,
                SellerTaxProfileId = info.SellerTaxProfileId,
                SellerEconomicNumber = info.SellerEconomicNumber,
                SellerPeriod = info.SellerPeriod,
                SellerRole = info.SellerRole,
                SellerIdentity = info.SellerIdentity,
                SellerNeedAction = info.SellerNeedAction,
                SellerBranchCode = info.SellerBranchCode,
                SellerName = info.SellerName,
                SellerCountingStatus = info.SellerCountingStatus,
                BuyerTaxProfileId = info.BuyerTaxProfileId,
                BuyerEconomicNumber = info.BuyerEconomicNumber,
                SellerBrandName = info.SellerBrandName,
                BuyerPeriod = info.BuyerPeriod,
                BuyerRole = info.BuyerRole,
                ExportStatus = info.ExportStatus,
                BuyerIdentity = info.BuyerIdentity,
                BuyerNeedAction = info.BuyerNeedAction,
                BuyerBranchCode = info.BuyerBranchCode,
                BuyerBrandName = info.BuyerBrandName,
                BuyerName = info.BuyerName,
                ApprovalAbility = info.ApprovalAbility,
                Article6Status = info.Article6Status,
                TotalAmount = info.TotalAmount,
                TotalVatAmount = info.TotalVatAmount,
                TotalOtherDutyAmount = info.TotalOtherDutyAmount,
                CreateDate = info.CreateDate,
                UpdateDate = info.UpdateDate,
                ReactionDate = info.ReactionDate,
                FiscalId = info.FiscalId,
                EndPreviousPeriodCountingStatus = info.EndPreviousPeriodCountingStatus,
                StartPreviousPeriodCountingStatus = info.StartPreviousPeriodCountingStatus,
                SellerCallStatus = info.SellerCallStatus,
                BuyerCallStatus = info.BuyerCallStatus,
                Metadata = MetadataResult.Create(info.Metadata),
                Details = DetailResult.Create(info.Detail),
                Items = info.Items.AnyNotNull() ? info.Items.Select(ItemResult.Create).ToList() : null,
                Payments = info.Payments.AnyNotNull() ? info.Payments.Select(PaymentResult.Create).ToList() : null
            };
        }
    }
}
