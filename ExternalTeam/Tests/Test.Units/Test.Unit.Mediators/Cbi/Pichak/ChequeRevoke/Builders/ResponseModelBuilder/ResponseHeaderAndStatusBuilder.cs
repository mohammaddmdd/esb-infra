using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System;
using System.Collections.Generic;
using System.Text;
using Test.Unit.Shared.Generators;

namespace Test.Unit.Mediators.Cbi.Pichak.ChequeRevoke.Builders.ResponseModelBuilder
{
    public class ResponseHeaderAndStatusBuilder
    {
        #region PrivateFields

        private static readonly string _requestTraceId = RandomGenerator.StringMaker.GetNumeric(10);

        #endregion

        public static string RequestTraceId
        {
            get { return _requestTraceId; }
        }

        public static void BuildSuccessResponseHeaderAndStatus(DispatcherMessage dispatcherMessage)
        {
            dispatcherMessage.ResponseHeaders = new Dictionary<string, string[]>() { { "requestTraceId", new[] { _requestTraceId } } };
            dispatcherMessage.StatusCode = System.Net.HttpStatusCode.NoContent;
        }

        public static void BuildFailedResponseHeaderAndStatus(DispatcherMessage dispatcherMessage)
        {
            dispatcherMessage.ResponseHeaders = new Dictionary<string, string[]>() { { "requestTraceId", new[] { _requestTraceId } } };
            dispatcherMessage.IsSuccessStatusCode = false;
        }
    }
}
