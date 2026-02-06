using Mediator.Dgt.Pod.PodSpace.GetLastUploadedFile.Helpers;
using Mediator.Dgt.Pod.PodSpace.GetLastUploadedFile.Models.ResponseModels;
using Microsoft.Extensions.Logging;
using Mediator.Dgt.Pod.PodSpace.GetLastUploadedFile.Shared;

namespace Mediator.Dgt.Pod.PodSpace.GetLastUploadedFile.Models.ResultModels;

public class ResultFolderInformation
{
    public string Hash { get; set; }

    public string Name { get; set; }

    public string Type { get; set; }

    public string ParentHash { get; set; }

    public ResultUser Owner { get; set; }

    public ResultUser Uploader { get; set; }

    public List<string> Attributes { get; set; }

    public bool? IsPublic { get; set; }

    public bool? IsShared { get; set; }

    public bool? IsBookmarked { get; set; }

    public bool? UserCanTrash { get; set; }

    public string CreateDateTime { get; set; }

    public string UpdateDateTime { get; set; }

    public long? Size { get; set; }

    public string Extension { get; set; }

    public long? Version { get; set; }

    public string Thumbnail { get; set; }

    public string IndexState { get; set; }

    public string CachePolicy { get; set; }

    public string Sha256 { get; set; }

    public string Md5 { get; set; }


    public static ResultFolderInformation Create(ResponseFolderInformation data, ILogger logger)
    {
        if (data is null)
            return null;

        return new ResultFolderInformation
        {
            Hash = data.Hash,
            Name = data.Name,
            Type = data.Type,
            ParentHash = data.ParentHash,
            IsPublic = data.IsPublic,
            IsShared = data.IsShared,
            IsBookmarked = data.IsBookmarked,
            UserCanTrash = data.UserCanTrash,
            Attributes = data.Attributes,
            Owner = ResultUser.Create(data.Owner),
            Uploader = ResultUser.Create(data.Uploader),
            CreateDateTime = data.Created.ToSafeStringDateTimeWithoutDefault(logger, ConstVariables.ResultDateTimeFormat),
            UpdateDateTime = data.Updated.ToSafeStringDateTimeWithoutDefault(logger, ConstVariables.ResultDateTimeFormat),
            Size = data.Size,
            Extension = data.Extension,
            Version = data.Version,
            Thumbnail = data.Thumbnail,
            IndexState = data.IndexState,
            CachePolicy = data.CachePolicy,
            Sha256 = data.Sha256,
            Md5 = data.Md5
        };
    }
}
