using Microsoft.Extensions.Logging;
using Mediator.Dgt.Pod.PodSpace.CreateFolder.Helpers;
using Mediator.Dgt.Pod.PodSpace.CreateFolder.Shared;
using Mediator.Dgt.Pod.PodSpace.CreateFolder.Models.ResponseModels;

namespace Mediator.Dgt.Pod.PodSpace.CreateFolder.Models.ResultModels;

public class ResultCreateFolder
{
    public string Hash { get; set; }

    public string Name { get; set; }

    public string Type { get; set; }

    public string ParentHash { get; set; }

    public ResultUser Owner { get; set; }

    public ResultUser Uploader { get; set; }

    public List<string> Attributes { get; set; }

    public string CreateDateTime { get; set; }

    public string UpdateDateTime { get; set; }


    public static ResultCreateFolder Create(ResponseCreateFolder responseEntity, ILogger logger)
    {
        if (responseEntity is null)
            return null;

        return new ResultCreateFolder
        {
            ParentHash = responseEntity.ParentHash,
            Attributes = responseEntity.Attributes,
            Hash = responseEntity.Hash,
            Name = responseEntity.Name,
            Type = responseEntity.Type,
            Owner = ResultUser.Create(responseEntity.Owner),
            Uploader = ResultUser.Create(responseEntity.Uploader),
            CreateDateTime = responseEntity.Created.ToSafeStringDateTimeWithoutDefault(logger, ConstVariables.ResultDateTimeFormat),
            UpdateDateTime = responseEntity.Updated.ToSafeStringDateTimeWithoutDefault(logger, ConstVariables.ResultDateTimeFormat)
        };
    }
}
