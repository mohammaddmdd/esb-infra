using Mediator.Ex.PodIpg.ApplyVoucher.Models.ResponseModels;
using System.Collections.Generic;
namespace Mediator.Ex.PodIpg.ApplyVoucher.Models.ResultModels
{
    public class ResultItem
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

        public ResultBusiness Business { get; set; }

        public ResultUser User { get; set; }

        public ResultRate Rate { get; set; }

        public ResultUserPostInfo UserPostInfo { get; set; }

        public string Metadata { get; set; }

        public string LgContent { get; set; }

        public decimal? Latitude { get; set; }

        public decimal? Longitude { get; set; }

        public string UniqueId { get; set; }

        public bool? CanComment { get; set; }

        public bool? CanLike { get; set; }

        public bool? CanRate { get; set; }

        public List<string> Tags { get; set; }

        public List<ResultTagTreeSoft> TagsTrees { get; set; }

        public ResultItem RepliedItem { get; set; }

        public List<ResultAttributeValue> AttributeValues { get; set; }
        public string TemplateCode { get; set; }


        internal static ResultItem Create(ResponseItemSrv data)
        {
            if (data == null)
                return null;
            return new ResultItem()
            {
                Id = data.Id,
                CanLike = data.CanLike,
                CanRate = data.CanRate,
                Tags = data.Tags,
                TagsTrees = ResultTagTreeSoft.Create(data.TagsTrees),
                Hide = data.Hide,
                CanComment = data.CanComment,
                Enable = data.Enable,
                EntityId = data.EntityId,
                LgContent = data.LgContent,
                ForwardedId = data.ForwardedId,
                Metadata = data.Metadata,
                Latitude = data.Latitude,
                Longitude = data.Longitude,
                NumOfComments = data.NumOfComments,
                NumOfDisLikes = data.NumOfDisLikes,
                NumOfFavorites = data.NumOfFavorites,
                NumOfLikes = data.NumOfLikes,
                NumOfShare = data.NumOfShare,
                Business = ResultBusiness.Create(data.Business),
                AttributeValues = ResultAttributeValue.Create(data.AttributeValues),
                Rate = ResultRate.Create(data.Rate),
                RepliedItem = null,
                ReplyPostConfirmation = data.ReplyPostConfirmation,
                TimelineId = data.TimelineId,
                Timestamp = data.Timestamp,
                UniqueId = data.UniqueId,
                UserPostInfo = ResultUserPostInfo.Create(data.UserPostInfo),
                User = ResultUser.Create(data.User),
                Version = data.Version,
                TemplateCode = data.TemplateCode
            };
        }
    }
}
