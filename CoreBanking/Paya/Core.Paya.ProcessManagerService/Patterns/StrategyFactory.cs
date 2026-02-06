using Core.Paya.ProcessManagerService.Handler;
using Core.Paya.ProcessManagerService.Interfaces;
using Core.Paya.ProcessManagerService.Handler.Services;
using Core.Paya.ProcessManagerService.Enums;
using ServiceBus.ApiGateway.Core.Business.Options;
using Core.Paya.ProcessManagerService.Models;
using Microsoft.Extensions.Options;
using Core.Paya.Shared.ConfigModels;

namespace Core.Paya.ProcessManagerService.Patterns
{
    public class StrategyFactory
    {
        private DispatcherMessage _dispatcherMessage;
        //private readonly QueueConfiguration _options;
        private readonly ESBConfig _esbConfig;
        private IQueueRequestHandler _queueRequestHandler;
        private Lazy<Dictionary<RequestAction, Lazy<IActionStrategy>>> _actions;


        public StrategyFactory(DispatcherMessage dispatcherMessage,ESBConfig esbConfig)
        {
            _actions = new Lazy<Dictionary<RequestAction, Lazy<IActionStrategy>>>(LoadActions);
            _dispatcherMessage = dispatcherMessage;
            _esbConfig = esbConfig;
        }
        public Dictionary<RequestAction, Lazy<IActionStrategy>> LoadActions()
        {
            var actions = new Dictionary<RequestAction, Lazy<IActionStrategy>>
            {
                { RequestAction.IssueDocument, new Lazy<IActionStrategy>(() => new IssueDocumentHandler(_esbConfig)) },
            };

            return actions;
        }
        public IActionStrategy Create(RequestAction rqAction)
        {
            _actions.Value.TryGetValue(rqAction, out var result);
            return result.Value;
        }
    }
}
