using Microsoft.Extensions.Logging;

namespace Mediator.Dgt.Pod.SSO.GetListKeys.Models;

public class ResultData
{
    public string ReferenceNumber { get; set; }

    public ResultGetListKeys Result { get; set; }

    public static ResultData Create(Response data, ILogger logger)
    {
        if (data.ErrorDescription != null)
            return null;

        return new ResultData
        {
            ReferenceNumber = data.ReferenceNumber,
            Result = ResultGetListKeys.Create(data, logger)
        };
    }
}