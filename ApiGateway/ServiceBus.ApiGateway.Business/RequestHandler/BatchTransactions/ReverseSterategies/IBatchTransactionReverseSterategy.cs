using ServiceBus.ApiGateway.Business.Requesthandler.BatchTransactions.RunningStrategies;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Infra.RequestProcess.Concrete;
using ServiceBus.ApiGateway.Business.RequestHandler.BatchTransactions.RunningStrategies.Sterategies;

namespace ServiceBus.ApiGateway.Business.Requesthandler.BatchTransactions.ReverseSterategies
{
    public interface IBatchTransactionReverseSterategy
    {
        Task<FailedBatchResponse> CalcResponseForReverse(RequestResponseModel requestResponse, List<RequestContext> responses, IRequestManager requestManager, BatchRunningSterategy batchRunningSterategy);
        Task ReverseAsync(ToProcess toProcess, List<string> transactionIds);
    }
}
