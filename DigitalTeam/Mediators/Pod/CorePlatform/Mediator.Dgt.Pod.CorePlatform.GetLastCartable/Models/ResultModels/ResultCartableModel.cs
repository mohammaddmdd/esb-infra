using Mediator.Dgt.Pod.CorePlatform.GetLastCartable.Helpers;
using Mediator.Dgt.Pod.CorePlatform.GetLastCartable.Models.ResponseModels;
using Mediator.Dgt.Pod.CorePlatform.GetLastCartable.Shared;
using Microsoft.Extensions.Logging;

namespace Mediator.Dgt.Pod.CorePlatform.GetLastCartable.Models.ResultModels;

public class ResultCartable
{
    public long? Id { get; set; }

    public ResultUser Issuer { get; set; }

    public List<ResultRequester> Confirmers { get; set; }

    public List<ResultRequester> Requesters { get; set; }

    public string RuleExpression { get; set; }

    public List<string> ConfirmToolCode { get; set; }

    public string CreateDate { get; set; }

    public long? Number { get; set; }

    public bool? LastVersion { get; set; }

    public string Description { get; set; }

    public string RequestStatus { get; set; }


    public static ResultCartable Create(ResponseCartable data, ILogger logger)
    {
        if (data == null)
            return null;

        return new ResultCartable
        {
            Id = data.Id,
            Issuer = ResultUser.Create(data.Issuer),
            RuleExpression = data.RuleExpression,
            ConfirmToolCode = data.ConfirmToolCode,
            CreateDate = data.CreationDate.ConvertMillisecondToDateTimeString(ConstVariables.DateFormat, logger).ToPersianDate(),
            Description = data.Description,
            LastVersion = data.LastVersion,
            Number = data.Number,
            RequestStatus = data.RequestStatus,
            Confirmers = data.Confirmers?.Select(ResultRequester.Create).ToList(),
            Requesters = data.Requesters?.Select(ResultRequester.Create).ToList()
        };
    }

}
