namespace Test.Unit.Mediators.Cbi.Chakad.ChequeUnBlock.Models.SubModels
{
    public class ChequeUnBlockResultDataTest
    {
        public string RequestTraceId { get; set; }
        internal static ChequeUnBlockResultDataTest Set(string requestTraceId)
        {
            if (string.IsNullOrEmpty(requestTraceId)) return null;
            return new ChequeUnBlockResultDataTest { RequestTraceId = requestTraceId };
        }
    }
}
