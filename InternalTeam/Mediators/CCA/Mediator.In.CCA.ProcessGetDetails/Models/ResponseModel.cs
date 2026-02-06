using System.Collections.Generic;

namespace Mediator.In.CCA.ProcessGetDetails.Models
{
    public class ResponseModel
    {
        public string BusinessId { get; set; }
        public string SubscriberBusinessId { get; set; }
        public string Title { get; set; }
        public string ValidityPeriodHours { get; set; }
        public string TimeOutMinutes { get; set; }
        public string Scale { get; set; }
        public string FinalScoreCardBusinessId { get; set; }
        public string IsActive { get; set; }
        public List<ProcessDetailsStepQr> Steps { get; set; }
    }
    public class ProcessDetailsStepQr
    {
        public string StepBusinessId { get; set; }
        public string RowNumber { get; set; }
        public string IsHasNextStepStartCondition { get; set; }
        public List<ProcessDetailsStepScoreCardQr> ScoreCards { get; set; }
    }
    public class ProcessDetailsStepScoreCardQr
    {
        public string BusinessId { get; set; }
        public string Title { get; set; }
        public string MinScore { get; set; }
        public string MaxScore { get; set; }
        public string TuningParameterScore { get; set; }
        public string PointIntercept { get; set; }
        public string CoefficientIntercept { get; set; }
        public string ValidityPeriodHours { get; set; }
        public string DisplayCardResultType { get; set; }
        public List<ProcessDetailsStepScoreCardLevelQr> Levels { get; set; }
        public List<ProcessDetailsStepScoreCardApiServiceQr> ApiServices { get; set; }
    }
    public class ProcessDetailsStepScoreCardLevelQr
    {
        public string Title { get; set; }
        public string FromValue { get; set; }
        public string ToValue { get; set; }
        public string Description { get; set; }
    }
    public class ProcessDetailsStepScoreCardApiServiceQr
    {
        public string BusinessId { get; set; }
        public string Title { get; set; }
        public string ValidityPeriodHours { get; set; }
    }
}
