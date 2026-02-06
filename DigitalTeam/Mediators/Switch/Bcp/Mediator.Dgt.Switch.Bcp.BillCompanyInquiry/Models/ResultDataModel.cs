using Mediator.Dgt.Switch.Bcp.BillCompanyInquiry.Models.ResponseModels;
using Mediator.Dgt.Switch.Bcp.BillCompanyInquiry.Models.ResultModels;
using Microsoft.Extensions.Logging;

namespace Mediator.Dgt.Switch.Bcp.BillCompanyInquiry.Models;

public class ResultData
{
    public string LastPage { get; set; }

    public string Page { get; set; }

    public List<ResultBill> Bills { get; set; }

    public string LineNumber { get; set; }

    public string TotalCount { get; set; }

    public static ResultData Create(Response data, List<ResponseBill> responseInnerResult, ILogger logger)
    {
        if (data == null || !(responseInnerResult?.Any()).GetValueOrDefault(false))
            return null;

        return new ResultData
        {
            Page = data.Page,
            LastPage = data.LastPage,
            LineNumber = data.LineNumber,
            TotalCount = data.TotalCount,
            Bills = responseInnerResult?.Select(x => ResultBill.Create(x, logger)).ToList()
        };
    }
}