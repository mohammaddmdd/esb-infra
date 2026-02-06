using Mediator.Dgt.Pod.Medad.UploadFile.Models.ResponseModels;
using Mediator.Dgt.Pod.Medad.UploadFile.Helpers;
using Microsoft.Extensions.Logging;
using Mediator.Dgt.Pod.Medad.UploadFile.Shared;

namespace Mediator.Dgt.Pod.Medad.UploadFile.Models.ResultModels;

public class ResultUpload
{
    public string Hash { get; set; }

    public string Name { get; set; }

    public string Type { get; set; }

    public string ParentHash { get; set; }

    public ResultUser Owner { get; set; }

    public ResultUser Uploader { get; set; }

    public List<string> Attributes { get; set; }

    public long? Size { get; set; }

    public string Created { get; set; }

    public string Updated { get; set; }

    public string Extension { get; set; }

    public long? Version { get; set; }

    public string Thumbnail { get; set; }

    public string IndexState { get; set; }

    public string CachePolicy { get; set; }

    public string Sha256 { get; set; }

    public string Md5 { get; set; }


    public static ResultUpload Create(ResponseUpload data, ILogger logger)
    {
        if (data == null)
            return null;

        return new ResultUpload
        {
            Hash = data.Hash,
            Attributes = data.Attributes,
            CachePolicy = data.CachePolicy,
            Created = data.Created.ConvertMillisecondToDateTimeString(logger).ToPersianDate(logger),
            Extension = data.Extension,
            IndexState = data.IndexState,
            Name = data.Name,
            Owner = ResultUser.Create(data.Owner),
            Type = data.Type,
            ParentHash = data.ParentHash,
            Size = data.Size,
            Thumbnail = data.Thumbnail,
            Updated = data.Updated.ConvertMillisecondToDateTimeString(logger).ToPersianDate(logger),
            Uploader = ResultUser.Create(data.Uploader),
            Version = data.Version,
            Md5 = data.Md5,
            Sha256 = data.Sha256
        };
    }
}
