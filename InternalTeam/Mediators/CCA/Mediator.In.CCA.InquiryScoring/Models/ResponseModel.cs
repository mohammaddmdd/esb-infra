using System.Collections.Generic;
using System.Runtime;

namespace Mediator.In.CCA.InquiryScoring.Models
{
    public class ResponseModel
    {
        public string Status { get; set; }
        public string InternalStatus { get; set; }
        public SuccessResult SuccessResult { get; set; }
        public InProgressResult InProgressResult { get; set; }
        public FailedResult FailedResult { get; set; }
    }

    public class ScoringDetailsResult
    {
        public string RequestId { get; set; }
        public string ProcessBusinessId { get; set; }
        public string ProcessTitle { get; set; }
        public string RequestTime { get; set; }
    }

    public class SuccessResult : ScoringDetailsResult
    {
        public long? ProcessScale { get; set; }
        public string ExpireTime { get; set; }
        public string EndTime { get; set; }
        public int? Score { get; set; }
        public double? Coefficient { get; set; }
        public string ScoreQuality { get; set; }
        public List<StepsResult> StepsResults { get; set; }
        public List<ApiServiceResult> ApiServiceResults { get; set; }
        public List<FailedInformationApiServiceResult> FailedInformationApiServiceResults  { get; set; }
    }

    public class StepsResult
    {
        public string StepBusinessId { get; set; }
        public int? RowNumber { get; set; }
        public string Status { get; set; }
        public bool? IsHasNextStepCondition { get; set; }
        public bool? IsValidNextStepCondition { get; set; }
        public List<ScoreCardResult> ScoreCardResults { get; set; }
        public string Error { get; set; }
    }

    public class ScoreCardResult
    {
        public string ScoreCardBusinessId { get; set; }
        public string ScoreCardTitle { get; set; }
        public string Status { get; set; }
        public int? Score { get; set; }
        public string ScoreQuality { get; set; }
        public double? Coefficient { get; set; }
        public string DisplayCardResultType { get; set; }
        public string StartTime { get; set; }
        public string EndTime { get; set; }
        public string ExpireTime { get; set; }
        public List<CardResultAttr> Paramters { get; set; }
        public string Error { get; set; }

    }
    public class CardResultAttr
    {
        public string Title { get; set; }
        public string ColumnName { get; set; }
        public string Point { get; set; }
        public string IsCategorical { get; set; }
        public double? NumericalValue { get; set; }
        public string CategoricalValue { get; set; }
        public double? Coefficient { get; set; }
        public string ApiServiceBusinessId { get; set; }

    }

    public class ApiServiceResult
    {
        public string ApiServiceBusinessId { get; set; }
        public string ApiServiceTitle { get; set; }
        public string ApiServiceResultJson { get; set; }
        public string Status { get; set; }
        public string StartTime { get; set; }
        public string EndTime { get; set; }
        public string ExpireTime { get; set; }
        public string Error { get; set; }
    }

    public class InProgressResult : ScoringDetailsResult
    {
        public long ProcessScale { get; set; }
        public List<StepsResult> StepsResults { get; set; }
        public List<ApiServiceResult> ApiServiceResults { get; set; }
        public List<FailedInformationApiServiceResult> FailedInformationApiServiceResults { get; set; }
    }

    public class FailedResult : ScoringDetailsResult
    {
        public string Status { get; set; }
        public string Error { get; set; }
        public List<FailedStepsResult> StepsResults { get; set; }
        public List<FailedApiServiceResult> ApiServiceResults { get; set; }
    }

    public class FailedStepsResult : StepsResult
    {
        public string Error { get; set; }
        public new List<FailedScoreCardResult> ScoreCardResults { get; set; }
    }

    public class FailedScoreCardResult : ScoreCardResult
    {
        public string Error { get; set; }
    }

    public class FailedApiServiceResult : ApiServiceResult
    {
        public string Error { get; set; }
    }

    public class FailedInformationApiServiceResult
    {
        public string ApiServiceBusinessId { get; set; }
        public string ApiServiceTitle { get; set; }
        public string ApiServiceResultJson { get; set; }
        public string Error { get; set; }
        public string StartTime { get; set; }
        public string EndTime { get; set; }
        public string ExpireTime { get; set; }

    }
}