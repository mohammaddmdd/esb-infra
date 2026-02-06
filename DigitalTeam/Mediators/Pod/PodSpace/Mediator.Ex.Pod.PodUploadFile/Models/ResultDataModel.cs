using Mediator.Ex.Pod.PodUploadFile.Helpers;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Collections.Generic;

namespace Mediator.Ex.Pod.PodUploadFile.Models
{
    public class ResultData
    {
        public string Reference { get; set; }       
    }

    public class ResultDataFailed : ResultData
    {
        public static ResultData Set(Response response)
        {
            if (response == null)
                return null;

            return new ResultDataFailed { Reference = response.Reference };
        }
    }

    public class ResultDataSuccess : ResultData
    {
        public string Hash { get; set; }

        public string Name { get; set; }

        public string Type { get; set; }

        public string ParentHash { get; set; }

        public OwnerResult Owner { get; set; }

        public UploaderResult Uploader { get; set; }

        public List<string> Attributes { get; set; }

        public string Created { get; set; }

        public string Updated { get; set; }

        public string Extension { get; set; }

        public long? Size { get; set; }

        public long? Version { get; set; }

        public string Thumbnail { get; set; }

        public List<string> Tags { get; set; }

        public string Description { get; set; }

        public Dictionary<string, object> MetaData { get; set; }

        public static ResultData Set(Response response)
        {
            if (response == null)
                return null;

            if (response?.Result == null)
                return ResultDataFailed.Set(response);

            return new ResultDataSuccess
            {
                Hash = response.Result.Hash,
                Name = response.Result.Name,
                Type = response.Result.Type,
                ParentHash = response.Result.ParentHash,
                Owner = OwnerResult.Set(response.Result.Owner),
                Uploader = UploaderResult.Set(response.Result.Uploader),
                Attributes = response.Result.Attributes,
                Created = new PersianDateTimeHelper(response.Result.Created.GetValueOrDefault().GetLocalTimeFromUtcByMilliSec()).ToString("yyyy/MM/dd HH:mm:ss.fff"),
                Updated = new PersianDateTimeHelper(response.Result.Updated.GetValueOrDefault().GetLocalTimeFromUtcByMilliSec()).ToString("yyyy/MM/dd HH:mm:ss.fff"),
                Extension = response.Result.Extension,
                Size = response.Result.Size,
                Version = response.Result.Version,
                Thumbnail = response.Result.Thumbnail,
                Description = response.Result.Description,
                Reference = response.Reference,
                MetaData = response.Result.MetaData,
                Tags = response.Result.Tags
            };
        }
    }
}
