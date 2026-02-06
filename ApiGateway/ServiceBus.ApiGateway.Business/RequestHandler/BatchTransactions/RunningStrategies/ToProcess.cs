using System.Collections.Generic;
using ServiceBus.ApiGateway.Business.Requesthandler.BatchTransactions.ReverseSterategies;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.ExceptionHandler.Interface;
using ServiceBus.ApiGateway.Core.Infra.RequestProcess.Concrete;
using ServiceBus.ApiGateway.Business.Helper;
using System.Collections.Concurrent;

namespace ServiceBus.ApiGateway.Business.Requesthandler.BatchTransactions.RunningStrategies
{
    public class ToProcess
    {
        public IBatchTransactionReverseSterategy TransactionReverser { get; set; }
        public IRequestManager RequestManager { get; set; }
        public ILogger Logger { get; set; }
        public IExceptionHandlerFactory ExceptionServiceHandlers { get; set; }
        public RequestContext MainRequestContext { get; set; }
        public GroupPipelineHandler GroupPipelineHandler { get; set; }
    }
}

