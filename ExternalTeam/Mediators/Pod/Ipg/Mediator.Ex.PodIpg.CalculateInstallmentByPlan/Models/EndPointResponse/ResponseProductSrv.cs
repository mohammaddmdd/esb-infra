using Newtonsoft.Json;
using System.Collections.Generic;
namespace Mediator.Ex.PodIpg.CalculateInstallmentByPlan.Models.EndPointResponse
{
    public class ResponseProductSrv
    {
        [JsonProperty("id")]
        public long? Id { get; set; }
        [JsonProperty("version")]
        public long? Version { get; set; }
        [JsonProperty("timelineId")]
        public long? TimelineId { get; set; }
        [JsonProperty("entityId")]
        public long? EntityId { get; set; }
        [JsonProperty("forwardedId")]
        public long? ForwardedId { get; set; }
        [JsonProperty("numOfLikes")]
        public long? NumOfLikes { get; set; }
        [JsonProperty("numOfDisLikes")]
        public long? NumOfDisLikes { get; set; }
        [JsonProperty("numOfShare")]
        public long? NumOfShare { get; set; }
        [JsonProperty("numOfFavorites")]
        public long? NumOfFavorites { get; set; }
        [JsonProperty("numOfComments")]
        public long? NumOfComments { get; set; }
        [JsonProperty("timestamp")]
        public long? Timestamp { get; set; }
        [JsonProperty("enable")]
        public bool? Enable { get; set; }
        [JsonProperty("hide")]
        public bool? Hide { get; set; }
        [JsonProperty("replyPostConfirmation")]
        public bool? ReplyPostConfirmation { get; set; }
        [JsonProperty("business")]
        public ResponseBusiness Business { get; set; }
        [JsonProperty("userSrv")]
        public ResponseDestUser UserSrv { get; set; }
        [JsonProperty("rate")]
        public RateSrv Rate { get; set; }
        [JsonProperty("userPostInfo")]
        public ResponseUserPostInfo UserPostInfo { get; set; }
        [JsonProperty("metadata")]
        public string Metadata { get; set; }
        [JsonProperty("lgContent")]
        public string LgContent { get; set; }
        [JsonProperty("latitude")]
        public decimal? Latitude { get; set; }
        [JsonProperty("longitude")]
        public decimal? Longitude { get; set; }
        [JsonProperty("uniqueId")]
        public string UniqueId { get; set; }
        [JsonProperty("canComment")]
        public bool? CanComment { get; set; }
        [JsonProperty("canLike")]
        public bool? CanLike { get; set; }
        [JsonProperty("canRate")]
        public bool? CanRate { get; set; }
        [JsonProperty("tags")]
        public List<string> Tags { get; set; }
        [JsonProperty("tagTrees")]
        public List<ResponseTagTrees> TagTrees { get; set; }
        [JsonProperty("repliedItemSrv")]
        public ResponseRepliedItemSrv RepliedItemSrv { get; set; }
        [JsonProperty("attributeValues")]
        public List<ResponseAttributeValue> AttributeValues { get; set; }
        [JsonProperty("templateCode")]
        public string TemplateCode { get; set; }
        [JsonProperty("name")]
        public string Name { get; set; }
        [JsonProperty("description")]
        public string Description { get; set; }
        [JsonProperty("categoryList")]
        public List<string> CategoryList { get; set; }
        [JsonProperty("previewInfo")]
        public ResponsePreviewInfo PreviewInfo { get; set; }
        [JsonProperty("preview")]
        public string Preview { get; set; }
        [JsonProperty("unlimited")]
        public bool? Unlimited { get; set; }
        [JsonProperty("availableCount")]
        public decimal? AvailableCount { get; set; }
        [JsonProperty("price")]
        public decimal? Price { get; set; }
        [JsonProperty("discount")]
        public decimal? Discount { get; set; }
        [JsonProperty("saleInfo")]
        public ResponseSaleInfo SaleInfo { get; set; }
        [JsonProperty("guild")]
        public ResponseGuild Guild { get; set; }
        [JsonProperty("allowUserInvoice")]
        public bool? AllowUserInvoice { get; set; }
        [JsonProperty("allowUserPrice")]
        public bool? AllowUserPrice { get; set; }
        [JsonProperty("subProducts")]
        public List<ResponseSubProducts> SubProducts { get; set; }
        [JsonProperty("productGroup")]
        public ResponseProductGroup ProductGroup { get; set; }
        [JsonProperty("content")]
        public string Content { get; set; }
        [JsonProperty("currency")]
        public ResponseCurrency Currency { get; set; }
        [JsonProperty("parentProduct")]
        public ResponseProductShortSrv ParentProduct { get; set; }// Oh Oh onReq

        [JsonProperty("relatedProductsId")]
        public List<long?> RelatedProductsId { get; set; }
        [JsonProperty("preferredTaxRate")]
        public decimal? PreferredTaxRate { get; set; }
    }
}
