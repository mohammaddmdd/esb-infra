using System.Collections.Generic;
using System.Linq;

namespace Mediator.Ex.Chakad.CustomerInquiryStatus.Models.SubModels
{
    public class ResultData
    {
        public string RequestTraceId { get; set; }

        internal static ResultData Create(string requestTrcaeId)
        {
            return new ResultData
            {
                RequestTraceId = requestTrcaeId,
            };
        }
    }

    public class SuccessResultData : ResultData
    {
        public List<ActivationStatusResult> ActivationStatus { get; set; }

        internal static SuccessResultData Create(Response response, string requestTrcaeId)
        {
            if (response == null)
                return null;

            return new SuccessResultData
            {
                RequestTraceId = requestTrcaeId,
                ActivationStatus = response.ActivationStatus.Select(ActivationStatusResult.Set).ToList()
            };
        }
    }    
}
