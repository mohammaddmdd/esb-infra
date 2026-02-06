using System.Collections.Generic;

namespace Mediator.Ex.PodIpg.GetInvoiceListBrief.Models.ResponseModels
{
    public class ItemSrv
    {
        public long? Id { get; set; }

        public long? Version { get; set; }
        //public int? Version { get; set; }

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

        public BusinessSoftSrv Business { get; set; }

        public UserSrv UserSrv { get; set; }

        public RateSrv Rate { get; set; }

        public UserPostInfoSrv UserPostInfo { get; set; }

        public string Metadata { get; set; }

        public string LgContent { get; set; }

        public decimal? Latitude { get; set; }

        public decimal? Longitude { get; set; }

        //public double? Latitude { get; set; }

        //public double? Longitude { get; set; }

        public string UniqueId { get; set; }

        public bool? CanComment { get; set; }

        public bool? CanLike { get; set; }

        public bool? CanRate { get; set; }

        public List<string> Tags { get; set; }

        public List<TagTreeSoftSrv> TagTrees { get; set; }

        public ItemSrv RepliedItemSrv { get; set; }

        public List<AttributeValueSrv> AttributeValues { get; set; }

        public string TemplateCode { get; set; }
    }
}
