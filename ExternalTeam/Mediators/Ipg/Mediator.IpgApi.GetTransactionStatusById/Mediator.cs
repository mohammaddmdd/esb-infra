using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mediator.IpgApi.GetTransactionStatusById
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            dispatcherMessage.HttpMethod = HttpMethodType.Post;
            dispatcherMessage.ContentType = "application/json";
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var result = dispatcherMessage.EndPointResponse.JsonDeserialize<IpgResponse>();
                if (result?.ResultData != null && result.ResultData.Any())
                    result.ResultData.Where(a=> a.UnqReferenceNumber != null).ToList().ForEach(a => a.UnqReferenceNumber = a.UnqReferenceNumber.Trim());
                dispatcherMessage.EndPointResponse = result.ToJson();
            }
            catch (Exception ex)
            {
                logger.LogError(ex, ex.Message);
                throw;
            }

            dispatcherMessage.SetExtraValue("TransactionStatusResponse", dispatcherMessage.EndPointResponse);
        }
    }

}
