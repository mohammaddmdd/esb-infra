namespace Mediator.In.CCA.ScoringStatus.Models
{
    public class ResponseModel
    {
        public string Status { get; set; }
        public string InternalStatus { get; set; }
        public SuccessResult SuccessResult { get; set; }
        public InProgressResult InProgressResult { get; set; }
        public FailedResult FailedResult { get; set; }
    }

    public class ScoringResult
    {
        public string RequestId { get; set; }
        public string ProcessBusinessId { get; set; }
        public string ProcessTitle { get; set; }
        public string RequestTime { get; set; }
    }

    public class SuccessResult : ScoringResult
    {
        public long ProcessScale { get; set; }
        public string ExpireTime { get; set; }
        public string EndTime { get; set; }
        public int Score { get; set; }
        public string ScoreQuality { get; set; }
    }

    public class InProgressResult : ScoringResult
    {
        public long ProcessScale { get; set; }
    }

    public class FailedResult : ScoringResult
    {
        public string Status { get; set; }
    }
}