using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Business.Mediator
{
    public interface IMediatorHandler
    {
        Task CallGlobalFunctionMediator(DispatcherMessage dispatcherMessage, IRequestManager requestManager);
        Task CallInFlowMediator(DispatcherMessage dispatcherMessage, IRequestManager requestManager);
        Task CallOutFlowMediator(DispatcherMessage dispatcherMessage, IRequestManager requestManager);
    }
}
