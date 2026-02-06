using System.Collections.Generic;
using Test.Unit.Shared.Generators;
using Mediator.Ex.Chakad.ChequeIssue.Models;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Test.Unit.Mediators.Cbi.Chakad.ChequeIssue.Builders.ResponseModelBuilder
{
    public class ResponseHeaderBuilder
    {
        #region PrivateFields

        private readonly string _requestTraceId = RandomGenerator.StringMaker.GetNumeric(10);

        #endregion

        public void BuildChakadSuccessResponseHeader(DispatcherMessage dispatcherMessage)
        {
            dispatcherMessage.ResponseHeaders = new Dictionary<string, string[]>() { { "requestTraceId", new[] { _requestTraceId } } };
            dispatcherMessage.StatusCode = System.Net.HttpStatusCode.NoContent;
        }

        public void BuildChakadFailedResponseHeader(DispatcherMessage dispatcherMessage)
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
