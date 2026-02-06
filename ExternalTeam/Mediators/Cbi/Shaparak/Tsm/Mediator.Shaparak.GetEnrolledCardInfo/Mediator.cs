using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System.Text;
using System.Collections.Generic;

namespace Mediator.Shaparak.GetEnrolledCardInfo
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {                
                if (!dispatcherMessage.StaticValues.TryGetValue(dispatcherMessage.ClientId.ToSafeString(), out var authorization) || string.IsNullOrWhiteSpace(authorization))
                {
                    var mediatorOptions = dispatcherMessage.ApiOptions;
                    var shaparakUsername = mediatorOptions["ShaparakUsername"];
                    var shaparakPassword = mediatorOptions["ShaparakPassword"];

                    authorization = shaparakUsername + ":" + shaparakPassword;
                }

                var shaparakUserPass = "Basic " + Convert.ToBase64String(Encoding.UTF8.GetBytes(authorization));

                if (!dispatcherMessage.RequestHeaders.ContainsKey("Authorization"))
                    dispatcherMessage.RequestHeaders.Add("Authorization", new[] { shaparakUserPass });
                else
                    dispatcherMessage.RequestHeaders["Authorization"] = new[] { shaparakUserPass };

                dispatcherMessage.ContentType = "application/json";
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                if (dispatcherMessage.StatusCode != System.Net.HttpStatusCode.OK)
                {
                    var message = await requestManager.GetResultMessageByRsCode(1197);
                    var response = new ShaparakResponse
                    {
                        errors = new List<ShaparakError>
                        {
                           new ShaparakError
                           {
                               errorCode = 0,
                               errorDescription = message.EnMessage
                           }
                        }
                    };

                    dispatcherMessage.EndPointResponse = ShaparakResponse.SetResponseModel(response);
                    dispatcherMessage.ContentType = "application/json";
                }
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }
    }
}
