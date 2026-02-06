using System;

namespace Mediator.In.CCA.GetLast.Models
{
    public class FailedResult : InProgressResult
    {
        public string Status { get; set; }
    }

    public class InProgressResult
    {
        public string RequestId { get; set; }
        public string ProcessBusinessId { get; set; }
        public string ProcessTitle { get; set; }
        public int ProcessScale { get; set; }
        public DateTime RequestTime { get; set; }
    }

    public class ResponseModel
    {
        public string Status { get; set; }
        public string InternalStatus { get; set; }
        public SuccessResult SuccessResult { get; set; }
        public InProgressResult InProgressResult { get; set; }
        public FailedResult FailedResult { get; set; }
    }

    public class SuccessResult : InProgressResult
    {
        public int Score { get; set; }
        public string ScoreQuality { get; set; }
        public DateTime EndTime { get; set; }
        public DateTime ExpireTime { get; set; }
    }
}
