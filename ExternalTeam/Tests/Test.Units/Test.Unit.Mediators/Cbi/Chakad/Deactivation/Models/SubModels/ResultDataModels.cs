namespace Test.Unit.Mediators.Cbi.Chakad.Deactivation.Models.SubModels
{
    internal class ResultDataTest
    {
        public string RequestTraceId { get; set; }
        public static ResultDataTest Create(string requestTraceId)
        {
            if(requestTraceId==null) return null;
            return new ResultDataTest { RequestTraceId = requestTraceId };
        }
    }
}
