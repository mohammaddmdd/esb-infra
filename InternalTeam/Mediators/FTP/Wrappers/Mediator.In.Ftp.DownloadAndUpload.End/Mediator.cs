using Mediator.In.Ftp.DownloadAndUpload.End.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Mediator.In.Ftp.DownloadAndUpload.End
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var extras = dispatcherMessage.GlobalExtra
                    .Where(extra => extra.Keys.FirstOrDefault() == "Response-Mediator.In.Ftp.DownloadAndUpload".ToUpper())
                    .SelectMany(extra => extra.Values)
                    .ToJson()
                    .JsonDeserialize<List<string>>();

                var responses = extras.Select(extra => extra.JsonDeserialize<ResponseModel>()).ToList();
                Message message;
                if (!responses.Any() || responses.Any(response => !response.IsSuccess))
                {
                    message = await requestManager.GetResultMessageByRsCode(0);
                }
                else
                {
                    message = await requestManager.GetResultMessageByRsCode(1);
                }
                dispatcherMessage.EndPointResponse = ResultModel.Create(message);
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception exception)
            {
                logger.MediatorInFlowCatch("InFlowException", exception);
                throw new MediatorException("InFlowException", 0);
            }
        }
    }
}
