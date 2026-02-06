using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Ex.Chakad.InquiryBranchFile.Models.Results
{
    class UnsuccessResultData : ResultData
    {
        internal static ResultData Create(string traceId)
        {
            return new UnsuccessResultData
            {
                RequestTraceId = traceId
            };
        }
    }
}
