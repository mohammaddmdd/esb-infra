using Mediator.Dgt.Pod.PodSpace.ShareEntity.Helpers;
using Mediator.Dgt.Pod.PodSpace.ShareEntity.Models.ResponseModels;
using Mediator.Dgt.Pod.PodSpace.ShareEntity.Shared;
using Microsoft.Extensions.Logging;

namespace Mediator.Dgt.Pod.PodSpace.ShareEntity.Models.ResultModels;

public class ResultShareEntity
{
    public string Hash { get; set; }

    public ResultEntity Entity { get; set; }

    public string EntityType { get; set; }

    public string Type { get; set; }

    public string Level { get; set; }

    public string Expiration { get; set; }

    public ResultCreator Creator { get; set; }

    public ResultPerson Person { get; set; }

    public string CreateDateTime { get; set; }

    public string UpdateDateTime { get; set; }

    public List<string> AccessList { get; set; }



    public static ResultShareEntity Create(ResponseShareEntity data, ILogger logger)
    {
        if (data == null)
            return null;

        return new ResultShareEntity
        {
            Hash = data.Hash,
            Type = data.Type,
            Level = data.Level,
            EntityType = data.EntityType,
            Expiration = data.Expiration.ToSafeDateTime(logger, ConstVariables.ResultDateTimeFormat).ToPersianDate(),
            AccessList = data.AccessList,
            Person = ResultPerson.Create(data.Person),
            Creator = ResultCreator.Create(data.Creator),
            Entity = ResultEntity.Create(data.Entity, logger),
            CreateDateTime = data.Created.ToSafeDateTime(logger, ConstVariables.ResultDateTimeFormat).ToPersianDate(),
            UpdateDateTime = data.Updated.ToSafeDateTime(logger, ConstVariables.ResultDateTimeFormat).ToPersianDate()
        };
    }
}
