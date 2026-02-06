using Microsoft.Extensions.Logging;
using Newtonsoft.Json.Linq;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Mediator.Core.InquiraySatnawithTransactionIdEnd
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var response = dispatcherMessage.GetExtraValue<string>("GetSatnaTransferListResponse");
                if (!string.IsNullOrEmpty(response))
                {
                    var rootobject = response.JsonDeserialize<Rootobject>();
                    if (rootobject.IsSuccess)
                    {
                        if (rootobject.ResultData.Length > 0)
                            dispatcherMessage.EndPointResponse = new
                            {
                                rootobject.IsSuccess,
                                rootobject.RsCode,
                                rootobject.Message,
                                ResultData = rootobject.ResultData[0]
                            }.ToJson();
                        else
                        {
                            dispatcherMessage.EndPointResponse = new
                            {
                                rootobject.IsSuccess,
                                rootobject.RsCode,
                                rootobject.Message,
                                ResultData = (object)null
                            }.ToJson();
                        }
                    }
                    else
                    {
                        dispatcherMessage.EndPointResponse = new
                        {
                            rootobject.IsSuccess,
                            rootobject.RsCode,
                            rootobject.Message,
                        }.ToJson();
                    }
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
    }

}

