using Mediator.Dgt.Pod.PodSpace.ShareEntity.Helpers;
using Mediator.Dgt.Pod.PodSpace.ShareEntity.Models.ResponseModels;
using Mediator.Dgt.Pod.PodSpace.ShareEntity.Shared;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.PodSpace.ShareEntity.Models.ResultModels;

public class ResultEntity
{
    public string Hash { get; set; }

    public string Name { get; set; }

    public string Type { get; set; }

    public ResultOwner Owner { get; set; }

    public string Description { get; set; }

    public ResultUploader Uploader { get; set; }

    public long? Size { get; set; }

    public string CreateDateTime { get; set; }

    public string UpdateDateTime { get; set; }

    public string Extension { get; set; }

    public long? Version { get; set; }

    public string IndexState { get; set; }

    public string CachePolicy { get; set; }

    public string SHA256 { get; set; }

    public string MD5 { get; set; }


    public static ResultEntity Create(ResponseEntity data, ILogger logger)
    {
        if(data == null)
            return null;

        return new ResultEntity
        {
            Name = data.Name,
            Hash = data.Hash,
            Size = data.Size,
            Type = data.Type,
            SHA256 = data.SHA256,
            MD5 = data.MD5,
            Version = data.Version,
            Extension = data.Extension,
            IndexState = data.IndexState,
            Description = data.Description,
            CachePolicy = data.CachePolicy,
            Owner = ResultOwner.Create(data.Owner),
            Uploader = ResultUploader.Create(data.Uploader),
            CreateDateTime = data.Created.ToSafeDateTime(logger, ConstVariables.ResultDateTimeFormat).ToPersianDate(),
            UpdateDateTime = data.Updated.ToSafeDateTime(logger, ConstVariables.ResultDateTimeFormat).ToPersianDate()
        };
    }
}