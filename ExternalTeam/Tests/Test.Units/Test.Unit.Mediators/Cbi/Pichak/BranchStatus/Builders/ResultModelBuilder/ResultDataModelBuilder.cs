using Mediator.Pichak.BranchStatus;

namespace Test.Unit.Mediators.Cbi.Pichak.BranchStatus.Builders.ResultModelBuilder
{
    public class ResultDataModelBuilder
    {
        public ResultData CreateSuccess(string traceId)
        {
            return new ResultData()
            {
                RequestTraceId = traceId
            };
        }

        public ResultData CreateFailed(string traceId)
        {
            return new ResultData
            {
                RequestTraceId = traceId
            };
        }
    }
}
