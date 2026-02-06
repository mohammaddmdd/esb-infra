using ServiceBus.ApiGateway.Business.Requesthandler.BatchTransactions.RunningStrategies;
using ServiceBus.ApiGateway.Business.RequestHandler.BatchTransactions.RunningStrategies.Sterategies;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Infra.RequestProcess.Concrete;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Business.Requesthandler.BatchTransactions.ReverseSterategies
{
    public class NullObjectReverseSterategy : IBatchTransactionReverseSterategy
    {
        public async Task ReverseAsync(ToProcess toProcess, List<string> transactionIds)
        {
            return;
        }
     
        public async Task<FailedBatchResponse> CalcResponseForReverse(RequestResponseModel requestResponse, List<RequestContext> responses, IRequestManager requestManager, BatchRunningSterategy batchRunningSterategy)
        {
            return new FailedBatchResponse();
        }
    }
}
