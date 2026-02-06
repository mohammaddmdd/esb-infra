using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System.Threading.Tasks;
using System.Threading;

namespace Mediator.IntlMig.CustomerDepositsAmount
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {           
        
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var result = new
            {
                Message = "عمليات با موفقيت انجام شد",
                RsCode = 1,
                IsSuccess = true,
                ResultData = new
                {
                    CurrentAmount = "163030235",
                    CurrentWithdrawableAmount = "0"
                }
            }.ToJson();
            dispatcherMessage.EndPointResponse = result;
            dispatcherMessage.ContentType = "application/json";
        }
    }
}
