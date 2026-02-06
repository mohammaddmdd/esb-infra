using Mediator.Pichak.CancelCheque.Models;

namespace Test.Unit.Mediators.Cbi.Pichak.CancelCheque.Builders.ResultModelBuilder
{
    public class ResultDataModelBuilder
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
