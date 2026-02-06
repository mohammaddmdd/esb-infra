namespace Mediator.In.CCA.ScoringFilter.Models
{
    public class ResponseModel
    {
        public string Status { get; set; }
        public string InternalStatus { get; set; }
        public SuccessResult SuccessResult { get; set; }
        public InProgressResult InProgressResult { get; set; }
        public FailedResult FailedResult { get; set; }
    }
    public class GeneralResult
    {
        public string RequestId { get; set; }
        public string ProcessBusinessId { get; set; }
        public string ProcessTitle { get; set; }
        public string RequestTime { get; set; }
    }
    public class SuccessResult : GeneralResult
    {
        public string ProcessScale { get; set; }
        public string ExpireTime { get; set; }
        public string Score { get; set; }
        public string ScoreQuality { get; set; }
        public string EndTime { get; set; }
    }
    public class InProgressResult : GeneralResult
    {
        public string ProcessScale { get; set; }
    }
    public class FailedResult : GeneralResult
    {
        public string Status { get; set; }
    }
}