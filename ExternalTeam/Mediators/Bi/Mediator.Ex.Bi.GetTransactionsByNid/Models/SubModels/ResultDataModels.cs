using System.Collections.Generic;
using System.Linq;

namespace Mediator.Ex.Bi.GetTransactionsByNid.Models.SubModels
{
    public class ResultData
    {
        public long? TotalCount { get; set; }

        public List<ReportResultData> Report { get; set; }

        public static ResultData Create(Response response)
        {
            if (response is null)
                return null;

            return new ResultData
            {
                TotalCount= response.TotalCount,
                Report = response.ResponseReport != null && response.ResponseReport.Any() ? response.ResponseReport.Select(ReportResultData.Set).ToList() : null
            };
        }
    }
}

