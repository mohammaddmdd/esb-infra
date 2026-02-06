using System.Collections.Generic;

namespace Mediator.Ex.PodIpg.IssueLoanPrimaryAmountInvoice.Models.ResultModels
{
    public class ResultProductSrv
    {        
        public long? Id { get; set; }
        
        public long? Version { get; set; }
        
        public long? TimelineId { get; set; }
        
        public long? EntityId { get; set; }
        
        public long? ForwardedId { get; set; }
        
        public long? NumOfLikes { get; set; }
        
        public long? NumOfDisLikes { get; set; }
        
        public long? NumOfShare { get; set; }
        
        public long? NumOfFavorites { get; set; }
        
        public long? NumOfComments { get; set; }
        
        public long? Timestamp { get; set; }
        
        public bool? Enable { get; set; }
        
        public bool? Hide { get; set; }
        
        public bool? ReplyPostConfirmation { get; set; }
        
        public ResultBusinessSoftSrv Business { get; set; }
        
        public ResultUserSrv UserSrv { get; set; }
        
        public ResultRateSrv Rate { get; set; }
        
        public ResultUserPostInfoSrv UserPostInfo { get; set; }
        
        public string Metadata { get; set; }
        
        public string LgContent { get; set; }
        
        public decimal? Latitude { get; set; }
        
        public decimal? Longitude { get; set; }
        
        public string UniqueId { get; set; }
        
        public bool? CanComment { get; set; }
        
        public bool? CanLike { get; set; }
        
        public bool? CanRate { get; set; }
        
        public List<string> Tags { get; set; }
        
        public List<ResultTagTreeSoftSrv> TagTrees { get; set; }
        
        public ResultItemSrv RepliedItemSrv { get; set; }
        
        public List<ResultAttributeValueSrv> AttributeValues { get; set; }
        
        public string TemplateCode { get; set; }
        
        public string Name { get; set; }
        
        public string Description { get; set; }
        
        public List<string> CategoryList { get; set; }
        
        public ResultImageInfoSrv PreviewInfo { get; set; }
        
        public string Preview { get; set; }
        
        public bool? Unlimited { get; set; }
        
        public decimal? AvailableCount { get; set; }
        
        public decimal? Price { get; set; }
        
        public decimal? Discount { get; set; }
        
        public ResultSaleInfo SaleInfo { get; set; }
        
        public ResultGuildSrv Guild { get; set; }
        
        public bool? AllowUserInvoice { get; set; }
        
        public bool? AllowUserPrice { get; set; }
        
        public List<ResultSubProductSrv> SubProducts { get; set; }
        
        public ResultProductGroupSrv ProductGroup { get; set; }
        
        public string Content { get; set; }
        
        public ResultCurrencySrv Currency { get; set; }
        
        public ResultProductShortSrv ParentProduct { get; set; }
        
        public List<long> RelatedProductsId { get; set; }
        
        public decimal? PreferredTaxRate { get; set; }
    }
}
