using ServiceBus.ApiGateway.Core.Business.Options;
using Core.Paya.ProcessManagerService.Patterns;
using Core.Paya.ProcessManagerService.Handler;
using Core.Paya.ProcessManagerService.Enums;
using Core.Paya.ProcessManagerService.Models;
using Microsoft.Extensions.Options;
using Core.Paya.Shared.ConfigModels;

namespace Core.Paya.ProcessManagerService.RequestProcess
{
    public class Dispatcher
    {
        private readonly ESBConfig _esbConfig;
        private IQueueRequestHandler _queueRequestHandler;
        public Dispatcher(ESBConfig esbConfig, IQueueRequestHandler queueRequestHandler)
        {
            _esbConfig = esbConfig;
            _queueRequestHandler = queueRequestHandler;
        }
        public async Task<bool> SendRequestAsync(DispatcherMessage dispatcherMessage)
        {
            try
            {
                var action = new StrategyFactory(dispatcherMessage, _esbConfig).Create(RequestAction.IssueDocument);
                var queueMessage = await action.CreateQueueRequest(dispatcherMessage);
                var queueResult = await _queueRequestHandler.SendToQueueAsync(queueMessage);
                return queueResult;
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
