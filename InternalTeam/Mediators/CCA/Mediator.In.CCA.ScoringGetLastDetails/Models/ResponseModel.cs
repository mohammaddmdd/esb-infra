using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.In.CCA.ScoringGetLastDetails.Models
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
        public string ProcessScale { get; set; }
        public string ExpireTime { get; set; }
        public double? Coefficient { get; set; }
        public string EndTime { get; set; }
        public int? Score { get; set; }
        public string ScoreQuality { get; set; }
        public List<StepsResult> StepsResults { get; set; }
        public List<ApiServiceResult> ApiServiceResults { get; set; }
        public List<FailedInformationApiServiceResult> FailedInformationApiServiceResults { get; set; }
    }

    public class StepsResult
    {
        public string StepBusinessId { get; set; }
        public int? RowNumber { get; set; }
        public string Status { get; set; }
        public bool? IsHasNextStepCondition { get; set; }
        public bool? IsValidNextStepCondition { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string Error { get; set; }

        public List<ScoreCardResult> ScoreCardResults { get; set; }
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

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string Error { get; set; }

    }

    public class CardResultAttr
    {
        public string Title { get; set; }
        public string ColumnName { get; set; }
        public int? Point { get; set; }
        public bool? IsCategorical { get; set; }
        public string NumericalValue { get; set; }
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
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string ExpireTime { get; set; }
   


        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string Error { get; set; }
    }

    public class InProgressResult : ScoringResult
    {
        public int? ProcessScale { get; set; }
        public List<StepsResult> StepsResults { get; set; }
        public List<ApiServiceResult> ApiServiceResults { get; set; }
        public List<FailedInformationApiServiceResult> FailedInformationApiServiceResults  { get; set; }
    }

    public class FailedResult : ScoringResult
    {
        public string Status { get; set; }
        public string Error { get; set; }
        public List<StepsResult> StepsResults { get; set; }
        public List<ApiServiceResult> ApiServiceResults { get; set; }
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