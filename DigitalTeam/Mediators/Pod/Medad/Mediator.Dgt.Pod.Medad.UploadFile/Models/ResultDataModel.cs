using Mediator.Dgt.Pod.Medad.UploadFile.Models.ResultModels;
using Microsoft.Extensions.Logging;

namespace Mediator.Dgt.Pod.Medad.UploadFile.Models;

public class ResultData
{
    public ResultInResult Result { get; set; }

    public string ReferenceNumber { get; set; }

    public static ResultData Create(Response data, ILogger logger)
    {
        if (data == null)
            return null;

        return new ResultData
        {
            ReferenceNumber = data.ReferenceNumber,
            Result = ResultInResult.Create(data.ResponseResult?.Data, logger)
        };
    }
}