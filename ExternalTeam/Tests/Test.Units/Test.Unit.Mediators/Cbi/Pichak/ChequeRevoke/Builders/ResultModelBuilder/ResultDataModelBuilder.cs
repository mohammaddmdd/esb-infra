using Mediator.Pichak.ChequeRevoke;


namespace Test.Unit.Mediators.Cbi.Pichak.ChequeRevoke.Builders.ResultModelBuilder
{
    internal class ResultDataModelBuilder
    {
        public static ResultData Create(string traceId)
        {
            return new ResultData()
            {
                RequestTraceId = traceId
            };
        }
    }
}
