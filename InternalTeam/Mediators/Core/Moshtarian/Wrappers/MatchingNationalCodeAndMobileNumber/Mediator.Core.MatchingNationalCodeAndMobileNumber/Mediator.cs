using System;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.Core.MatchingNationalCodeAndMobileNumber
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var enteredMobileNumber = dispatcherMessage.GetExtraValue<string>("EnteredMobileNumber");
                var realMobileNumber = dispatcherMessage.GetExtraValue<string>("RealMobileNumber");

                if (enteredMobileNumber == realMobileNumber)
                {
                    var message = await requestManager.GetResultMessageByRsCode(1);
                    dispatcherMessage.EndPointResponse = SetEndpointResult(message, true);
                }
                else
                {
                    var message = await requestManager.GetResultMessageByRsCode(1292);
                    dispatcherMessage.EndPointResponse = SetEndpointResult(message, false);
                }
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception exception)
            {
                logger.MediatorInFlowCatch(exception.Message, exception);
                throw new MediatorException(exception.Message, 0);
            }
        }

        private static string SetEndpointResult(Message message, bool isSuccess)
        {
            return new
            {
                IsSuccess = isSuccess,
                message.RsCode,
                message.FaMessage
            }.ToJson();
        }
    }

}
