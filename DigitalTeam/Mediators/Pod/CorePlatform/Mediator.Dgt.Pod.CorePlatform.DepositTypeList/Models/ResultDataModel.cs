using Mediator.Dgt.Pod.CorePlatform.DepositTypeList.Models.ResultModels;
using Microsoft.Extensions.Logging;

namespace Mediator.Dgt.Pod.CorePlatform.DepositTypeList.Models;

public class ResultData
{
    public string ReferenceNumber { get; set; } 

    public int? Count { get; set; }

    public string Ott { get; set; }

    public List<ResultDepositType> Result { get; set; }

    public static ResultData Create(Response response, ILogger logger)
    {
        if (response == null)
            return null;

        return new ResultData
        {
            Ott = response.Ott,
            ReferenceNumber = response.ReferenceNumber,
            Count = response.Count,
            Result = response.ResponseDepositType?.Select(x => ResultDepositType.Create(x, logger)).ToList(),
        };
    }
}