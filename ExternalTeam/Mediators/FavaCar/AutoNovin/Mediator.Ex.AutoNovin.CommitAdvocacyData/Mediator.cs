using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.Ex.AutoNovin.CommitAdvocacyData.Models;
using Mediator.Ex.AutoNovin.CommitAdvocacyData.Helpers;

namespace Mediator.Ex.AutoNovin.CommitAdvocacyData
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var autoNovinToken = dispatcherMessage.GetExtraValue<string>("AutoNovinToken");
                if (string.IsNullOrWhiteSpace(autoNovinToken)) 
                    throw new MediatorException("AutoNovinTokenIsEmpty", 0);

                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();

                var outputRequest = OutputRequest.Create(inputRequest);
                var outputRequestList = new List<OutputRequest> { outputRequest };

                CalculateHeaders(dispatcherMessage, autoNovinToken);

                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.ContentType = "application/json";
                dispatcherMessage.SecondaryBodyBytes = outputRequestList.ToSafeJson().ConvertToBytes();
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

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var rsCode = dispatcherMessage.IsSuccessStatusCode ? 1 : 4129;
                var message = await requestManager.GetResultMessageByRsCode(rsCode);
                var result = Result.Create(message);

                dispatcherMessage.EndPointResponse = result.ToSafeJson();
                dispatcherMessage.ContentType = "application/json";
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }

        #region PRIVATE METHODS       

        private static void CalculateHeaders(DispatcherMessage dispatcherMessage, string favaCarToken)
        {
            var headersDictionary = new Dictionary<string, string>()
            {
                { "Authorization", favaCarToken },
            };
            HeadersHelper.AddHeaders(dispatcherMessage, headersDictionary);
        }

        #endregion
    }
}