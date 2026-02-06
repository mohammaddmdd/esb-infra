using Mediator.Dgt.Pod.PodSpace.GetLastUploadedFile.Models.ResultModels;
using Microsoft.Extensions.Logging;

namespace Mediator.Dgt.Pod.PodSpace.GetLastUploadedFile.Models;

public class ResultData
{
    public string Path { get; set; }

    public string Timestamp { get; set; }

    public ResultGetLastFile File { get; set; }

    public string ReferenceNumber { get; set; }

    public static ResultData Create(Response response, ILogger logger)
    {
        if (response == null)
            return null;

        return new ResultData
        {
            Path = response.Path,
            Timestamp = response.Timestamp,
            ReferenceNumber = response.Reference,
            File = ResultGetLastFile.Create(response.Result, logger)
        };
    }
}
