namespace Mediator.Ex.Chakad.Activation.Models.SubModels
{
    public class ResultData
    {
        public string RequestTraceId { get; set; }

        public static ResultData Create(string requestTraceId)
        {
            if(string.IsNullOrEmpty(requestTraceId)) return null;
            return new ResultData { RequestTraceId = requestTraceId };
        }
    }
}
