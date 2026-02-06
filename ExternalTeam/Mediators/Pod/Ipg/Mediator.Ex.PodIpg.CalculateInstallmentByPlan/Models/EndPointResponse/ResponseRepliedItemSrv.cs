using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Ex.PodIpg.CalculateInstallmentByPlan.Models.EndPointResponse
{
    public class ResponseRepliedItemSrv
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
        [JsonProperty("attributeValues")]
        public List<ResponseAttributeValue> AttributeValues { get; set; }
        [JsonProperty("repliedItemSrv")]
        public ResponseRepliedItemSrv RepliedItemSrv { get; set; }//Oh Oh//RepliedItemSrv on Req
        [JsonProperty("templateCode")]
        public string TemplateCode { get; set; }
    }
}
