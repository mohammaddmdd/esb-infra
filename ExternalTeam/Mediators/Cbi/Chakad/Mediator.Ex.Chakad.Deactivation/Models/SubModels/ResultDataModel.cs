namespace Mediator.Ex.Chakad.Deactivation.Models.SubModels
{
    public class DeActivationResultData
    {
        public string RequestTraceId { get; set; }
        internal static DeActivationResultData Set(string requestTraceId)
        {
            return new DeActivationResultData { RequestTraceId = requestTraceId };
        }
    }
}
