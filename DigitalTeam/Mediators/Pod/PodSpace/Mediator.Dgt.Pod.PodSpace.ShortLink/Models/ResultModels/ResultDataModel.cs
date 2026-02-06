using Mediator.Dgt.Pod.PodSpace.ShortLink.Helpers;
using Mediator.Dgt.Pod.PodSpace.ShortLink.Models.ResponseModels;
using Mediator.Dgt.Pod.PodSpace.ShortLink.Shared;
using Microsoft.Extensions.Logging;

namespace Mediator.Dgt.Pod.PodSpace.ShortLink.Models.ResultModels
{
    public class ResultData
    {
        public string UrlOrContent { get; set; }

        public string Hash { get; set; }

        public string HashText { get; set; }

        public string ExpireTime { get; set; }

        public string CreateTime { get; set; }

        public long? UserId { get; set; }

        public long? VisitCount { get; set; }

        public bool? IsDeleted { get; set; }

        public string Tags { get; set; }

        public string HashGeneratedMethod { get; set; }

        public string ShortenObjectKind { get; set; }

        public bool? IsUrl { get; set; }

        public static ResultData Create(ResponseResult data, ILogger logger)
        {
            if (data == null)
                return null;

            return new ResultData()
            {
                UrlOrContent = data.UrlOrContent,
                Hash = data.Hash,
                HashText = data.HashText,
                ExpireTime = data.ExpireTime.ConvertMiliSecondToDateTimeString(logger, ConstVariables.DateTimeFormatInMilliseconds),
                CreateTime = data.CreateTime.ConvertMiliSecondToDateTimeString(logger, ConstVariables.DateTimeFormatInMilliseconds),
                UserId = data.UserId,
                VisitCount = data.VisitCount,
                IsDeleted = data.IsDeleted,
                Tags = data.Tags,
                HashGeneratedMethod = data.HashGeneratedMethod,
                ShortenObjectKind = data.ShortenObjectKind,
                IsUrl = data.IsUrl,
            };
        }
    }
}
