

using Mediator.Dgt.PodDgt.GetAccountBill.Models.ResultModels;
using Microsoft.Extensions.Logging;

namespace Mediator.Dgt.PodDgt.GetAccountBill.Models;

public class ResultData
{
    public string ReferenceNumber { get; set; }

    public int? Count { get; set; }

    public string Ott { get; set; }

    public List<ResultAccountBill> Result { get; set; }

    public ResultAggregation Aggregations { get; set; }


    internal static ResultData Create(Response response, ILogger logger)
    {
        if (response == null)
            return null;

        return new ResultData
        {
            Ott = response.Ott,
            ReferenceNumber = response.ReferenceNumber,
            Count = response.Count,
            Result = response.ResponseAccountBill?.Select(x => ResultAccountBill.Create(x, logger)).ToList(),
            Aggregations = ResultAggregation.Create(response.ResponseAggregation)
        };
    }
}