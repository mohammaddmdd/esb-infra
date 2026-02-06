namespace Mediator.Ex.Chakad.ChequeUnBlock.Models.SubModels
{
    public class ChequeUnBlockResultData
    {
        public string RequestTraceId { get; set; }
        internal static ChequeUnBlockResultData Set(string requestTraceId)
        {
            if (string.IsNullOrEmpty(requestTraceId)) return null;
            return new ChequeUnBlockResultData { RequestTraceId = requestTraceId };
        }
    }
}
