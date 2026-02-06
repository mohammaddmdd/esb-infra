using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System;
using System.Linq;

namespace Mediator.Core.LimitGetCustomerAccountList.End
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var getCustomerAccountLightListResponse = dispatcherMessage.GetExtraValue<string>("GetCustomerAccountLightListResponse");
                if (!string.IsNullOrEmpty(getCustomerAccountLightListResponse))
                {
                    var rootobject = getCustomerAccountLightListResponse.JsonDeserialize<Rootobject>();
                    if (rootobject.IsSuccess)
                    {
                        dispatcherMessage.EndPointResponse = new
                        {
                            rootobject.IsSuccess,
                            rootobject.RsCode,
                            rootobject.Message,
                            ResultData = rootobject.ResultData?.Select(x => new
                            {
                                x.AcountNumber,
                                x.Iban,
                                x.CreateDate
                            })
                        }.ToJson();
                    }
                    else
                    {
                        dispatcherMessage.EndPointResponse = new
                        {
                            rootobject.IsSuccess,
                            rootobject.RsCode,
                            rootobject.Message
                        }.ToJson();
                    }
                }
                else
                {
                    var message = await requestManager.GetResultMessageByRsCode(0);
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
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }
    }
}