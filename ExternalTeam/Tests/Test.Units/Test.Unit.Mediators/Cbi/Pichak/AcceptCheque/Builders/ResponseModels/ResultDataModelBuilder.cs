using System;
using System.Collections.Generic;
using System.Text;
using Mediator.Pichak.AcceptCheque.Models;

namespace Test.Unit.Mediators.Cbi.Pichak.AcceptCheque.Builders.ResponseModels
{
    public class ResultDataModelBuilder
    {
        public PureResultData CreateSuccessful(string traceId)
        {
            return new PureResultData
            {
                RequestTraceId = traceId,
            };
        }

        public PureResultData CreateFailed(string traceId)
        {
            return new PureResultData
            {
                RequestTraceId = traceId
            };
        }
    }
}
