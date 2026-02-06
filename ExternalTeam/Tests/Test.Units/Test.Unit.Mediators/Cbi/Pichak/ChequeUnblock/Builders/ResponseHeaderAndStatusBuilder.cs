using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using Mediator.Pichak.ChequeUnblock;
using Test.Unit.Shared.Generators;

namespace Test.Unit.Mediators.Cbi.Pichak.ChequeUnblock.Builders
{
    public class ResponseHeaderAndStatusBuilder
    {
        #region PrivateFields

        private readonly string _requestTraceId = RandomGenerator.StringMaker.GetNumeric(10);

        #endregion

        public void BuildPichakSuccessResponseHeaderAndStatus(DispatcherMessage dispatcherMessage)
        {
            dispatcherMessage.ResponseHeaders = new Dictionary<string, string[]>() { { "requestTraceId", new[] { _requestTraceId } } };
            dispatcherMessage.StatusCode = System.Net.HttpStatusCode.NoContent;
        }

        public void BuildPichakFailedResponseHeaderAndStatus(DispatcherMessage dispatcherMessage)
        {
            dispatcherMessage.ResponseHeaders = new Dictionary<string, string[]>() { { "requestTraceId", new[] { _requestTraceId } } };
            dispatcherMessage.IsSuccessStatusCode = false;
        }

        public ResultData BuildESBSuccessResultData()
        {
            return new ResultData()
            {
                RequestTraceId = _requestTraceId
            };
        }

        public ResultData BuildESBFailedResultData()
        {
            return new ResultData()
            {
                RequestTraceId = _requestTraceId
            };
        }
    }
}
