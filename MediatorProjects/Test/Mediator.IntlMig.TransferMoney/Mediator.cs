using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System.Threading.Tasks;
using System.Threading;

namespace Mediator.IntlMig.TransferMoney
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
                RsCode = 1,
                IsSuccess = true,
                Message = "عمليا با موفقيت انجام شد",
                ResultData = new
                {
                    TransactionNumber = " ",
                    DocNumber = " "
                }
            };

            dispatcherMessage.EndPointResponse = result.ToJson();
            dispatcherMessage.ContentType = "application/json";
        }
    }
}
