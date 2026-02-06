using System;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;

namespace Mediator.NationalCodeDepositNumberMatching.End
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var accountNumberAndIbanList = dispatcherMessage.GetExtraValue<List<string>>("IbanAndAccountNumberList");
                var depositOrIbanNumber = dispatcherMessage.GetExtraValue<string>("DepositOrIbanNumber");
                if (accountNumberAndIbanList != null)
                    if (accountNumberAndIbanList.Contains(depositOrIbanNumber))
                    {
                        var message = await requestManager.GetResultMessageByRsCode(1764);
                        dispatcherMessage.EndPointResponse = new
                        {
                            IsSuccess = true,
                            message.RsCode,
                            Message = message.FaMessage
                        }.ToJson();
                    }
                    else
                    {
                        var message = await requestManager.GetResultMessageByRsCode(1736);
                        dispatcherMessage.EndPointResponse = new
                        {
                            IsSuccess = false,
                            message.RsCode,
                            Message = message.FaMessage
                        }.ToJson();
                    }
                else
                {
                    var message = dispatcherMessage.GetExtraValue<Message>("EndpointMessage");
                    dispatcherMessage.EndPointResponse = new
                    {
                        IsSuccess = false,
                        message.RsCode,
                        Message = message.FaMessage
                    }.ToJson();
                }
                dispatcherMessage.ContentType = "application/json";
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception exception)
            {
                logger.MediatorInFlowCatch(exception.Message, exception);
                throw new MediatorException("ExceptionInFlow", 0);
            }
        }
    }
}