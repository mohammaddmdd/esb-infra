using Mediator.Dgt.Pod.PodSpace.GetLastUploadedFile.Helpers;
using Mediator.Dgt.Pod.PodSpace.GetLastUploadedFile.Models.ResponseModels;
using Microsoft.Extensions.Logging;
using Mediator.Dgt.Pod.PodSpace.GetLastUploadedFile.Shared;

namespace Mediator.Dgt.Pod.PodSpace.GetLastUploadedFile.Models.ResultModels;

public class ResultFolder
{
    public string Hash { get; set; }

    public string Name { get; set; }

    public string Type { get; set; }

    public ResultUser Owner { get; set; }

    public ResultUser Uploader { get; set; }

    public List<string> Attributes { get; set; }

    public string CreateDateTime { get; set; }

    public string UpdateDateTime { get; set; }

    public string AccessLevel { get; set; }

    public static ResultFolder Create(ResponseFolder responseEntity, ILogger logger)
    {
        if (responseEntity is null)
            return null;

        return new ResultFolder
        {
            AccessLevel = responseEntity.AccessLevel,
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
