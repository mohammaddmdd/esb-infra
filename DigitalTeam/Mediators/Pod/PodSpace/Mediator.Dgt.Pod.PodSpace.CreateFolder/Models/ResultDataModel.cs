using Mediator.Dgt.Pod.PodSpace.CreateFolder.Models.ResultModels;
using Microsoft.Extensions.Logging;

namespace Mediator.Dgt.Pod.PodSpace.CreateFolder.Models;

public class ResultData
{
    public string Path { get; set; }

    public string RequestDate { get; set; }

    public ResultCreateFolder Result { get; set; }

    public string ReferenceNumber { get; set; }

    public static ResultData Create(Response response, ILogger logger)
    {
        if (response == null)
            return null;

        return new ResultData
        {
            Path = response.Path,
            RequestDate = response.Timestamp,
            ReferenceNumber = response.Reference,
            Result = ResultCreateFolder.Create(response.Result, logger)
        };
    }
}
