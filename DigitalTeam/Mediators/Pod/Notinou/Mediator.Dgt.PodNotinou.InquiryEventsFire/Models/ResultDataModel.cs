using Mediator.Dgt.PodNotinou.InquiryEventsFire.Models.ResultModels;
using Microsoft.Extensions.Logging;

namespace Mediator.Dgt.PodNotinou.InquiryEventsFire.Models;

public class ResultData
{
    public long? TotalCount { get; set; }

    public string ReferenceNumber { get; set; }

    public List<ResultEventsFire> Content { get; set; }


    public static ResultData Create(Response response, ILogger logger)
    {
        if (response == null)
            return null;

        return new ResultData()
        {
            Content = response.Content?.Select(s => ResultEventsFire.Create(s, logger)).ToList(),
            TotalCount = response.TotalCount,
            ReferenceNumber = response.ReferenceId
        };
    }
}
