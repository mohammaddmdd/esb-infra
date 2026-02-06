using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Ex.PodIpg.IssueLoanPrimaryAmountInvoice.Models.ResponseResultModels
{
    public class ResponseItemSrv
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
        public ResponseBusinessSoftSrv Business { get; set; }

        [JsonProperty("userSrv")]
        public ResponseUserSrv UserSrv { get; set; }

        [JsonProperty("rate")]
        public ResponseRateSrv Rate { get; set; }

        [JsonProperty("userPostInfo")]
        public ResponseUserPostInfoSrv UserPostInfo { get; set; }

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
        public List<ResponseTagTreeSoftSrv> TagTrees { get; set; }

        [JsonProperty("repliedItemSrv")]
        public ResponseItemSrv RepliedItemSrv { get; set; }

        [JsonProperty("attributeValues")]
        public List<ResponseAttributeValueSrv> AttributeValues { get; set; }

        [JsonProperty("templateCode")]
        public string TemplateCode { get; set; }
    }
}
