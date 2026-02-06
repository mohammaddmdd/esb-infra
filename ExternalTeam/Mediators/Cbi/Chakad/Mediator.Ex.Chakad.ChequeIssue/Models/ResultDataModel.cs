using System;

namespace Mediator.Ex.Chakad.ChequeIssue.Models
{
    public class ResultData
    {
        public string RequestTraceId { get; set; }

        public static ResultData Set(string requestTraceId)
        {
            return new ResultData
            {
                RequestTraceId = requestTraceId
            };
        }
    }
}
