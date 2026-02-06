using Mediator.Dgt.Pod.PodSpace.ShareEntity.Helpers;
using Mediator.Dgt.Pod.PodSpace.ShareEntity.Models.ResultModels;
using Microsoft.Extensions.Logging;

namespace Mediator.Dgt.Pod.PodSpace.ShareEntity.Models;

public class ResultData
{
    public string Path { get; set; }

    public string RequestDate { get; set; }

    public ResultShareEntity File { get; set; }

    public string ReferenceNumber { get; set; }

    public static ResultData Create(Response response, ILogger logger)
    {
        if (response == null)
            return null;

        return new ResultData
        {
            Path = response.Path,
            RequestDate = response.Timestamp?.ToPersianDate(),
            ReferenceNumber = response.Reference,
            File = ResultShareEntity.Create(response.Result, logger)
        };
    }
}
