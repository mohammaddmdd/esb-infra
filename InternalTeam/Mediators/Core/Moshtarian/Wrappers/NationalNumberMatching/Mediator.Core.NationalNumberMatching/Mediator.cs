using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using System.Net;

namespace Mediator.Core.NationalNumberMatching
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                dispatcherMessage.IsPreMediationStep = true;
                var nationalNumberMatching = dispatcherMessage.GetExtraValue<bool>("NationalNumberMatching");
                dispatcherMessage.EndPointResponse = dispatcherMessage.GetExtraValue<string>("resultMessage");
                if (nationalNumberMatching)
                {
                    var nationalCode = dispatcherMessage.GetExtraValue<string>("nationalCode");
                    var inputNationalCode = dispatcherMessage.GetExtraValue<string>("NationalId");
                    if (nationalCode != inputNationalCode)
                    {
                        var message = await requestManager.GetResultMessageByRsCode(1736);
                        dispatcherMessage.EndPointResponse = new
                        {
                            IsSuccess = false,
                            message.RsCode,
                            Message = message.FaMessage
                        }.ToJson();
                        dispatcherMessage.StatusCode = HttpStatusCode.BadRequest;
                    }
                }
            }
            catch (MediatorException)
            {
              throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch("InflowException", ex);
                throw new MediatorException("InflowException", 0);
            }
        }
    }
}