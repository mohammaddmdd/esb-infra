using System.Linq;
using System.Collections.Generic;

namespace Mediator.Ex.Chakad.Cartable.Models.SubModels
{
    public class ResultData
    {
        public string RequestTraceId { get; set; }

        public static ResultData Create(string requestTrcaeId)
        {
            return new ResultData
            {
                RequestTraceId = requestTrcaeId,
            };
        }
    }

    public class SuccessResultData : ResultData
    {
        public List<ChequeDetail> ChequeDetails { get; set; }

        public static SuccessResultData Create(List<Response> response, string requestTraceId)
        {
            if (response is null || !response.Any())
                return null;

            return new SuccessResultData
            {
                RequestTraceId = requestTraceId,
                ChequeDetails = response.Select(ChequeDetail.Set).ToList()
            };
        }
    }
}
