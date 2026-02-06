using Apache.NMS;
using BTM.ApplicationService.Temp.Helpers;
using BTM.ApplicationService.Temp.RequestModels;
using BTM.ApplicationService.Temp.ResponseModels;
using BTM.Domain.PayaTransactions;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Polly;
using ServiceBus.ApiGateway.BTM.ActiveMqHandler;
using ServiceBus.ApiGateway.BTM.DomainModels;
using ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts;
using ServiceBus.ApiGateway.BTM.ResponseModels;
using ServiceBus.ApiGateway.Business.Log;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Infra.MessageQueue;
using ServiceBus.ApiGateway.ExternalRequestHandler.Models;
using ServiceBus.ApiGateway.ExternalRequestHandler.Queue;
using System;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using Options = ServiceBus.ApiGateway.BTM.Configs.Options;

namespace ServiceBus.ApiGateway.BTM.Business
{
    public class PayaFromBranchReverseManager : IReverseManager
    {
        private readonly ILogger _logger;
        private readonly Options _options;
        private readonly IReverseHandler _reverseHandler;
        private readonly IProcessReverseResponse _processServiceCall;
        private readonly IQueueRequestHandler _queueRequestHandler;
        public TransactionKind TransactionKind => TransactionKind.PayaFromBranch;
        private readonly QueueConfiguration _queueConfig;

        public PayaFromBranchReverseManager(Options options, ILogger logger, IReverseHandler reverseHandler, IProcessReverseResponse processServiceCall, IQueueRequestHandler queueRequestHandler, QueueConfiguration queueConfig)
        {
            _options = options;
            _logger = logger;
            _reverseHandler = reverseHandler;
            _processServiceCall = processServiceCall;
            _queueRequestHandler = queueRequestHandler;
            _queueConfig = queueConfig;
        }

        public Task<(object ReverseObj, bool IsSuccess)> DoReverseVer01(string reqId, string trxId, string reqTrxId, string token = null)
        {
            throw new NotImplementedException();
        }

        public Task<DoReverseResult> DoReverseVer02(string reqId, string trxId, string reqTrxId, bool? forceReverse = null, string token = null)
        {
            throw new NotImplementedException();
        }
    }
}
