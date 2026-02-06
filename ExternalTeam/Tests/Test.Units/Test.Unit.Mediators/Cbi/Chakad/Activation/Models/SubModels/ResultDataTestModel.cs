namespace Test.Unit.Mediators.Cbi.Chakad.Activation.Models.SubModels
{
    public class ResultDataTest
    {
        public string RequestTraceId { get; set; }
        internal static ResultDataTest Create(string requestTraceId)
        {
            if(string.IsNullOrEmpty(requestTraceId)) return null;
            return new ResultDataTest { RequestTraceId = requestTraceId };
        }
    }
}
