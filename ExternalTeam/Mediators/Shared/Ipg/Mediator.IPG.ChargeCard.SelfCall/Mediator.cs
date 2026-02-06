using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Mediator.IPG.ChargeCard.SelfCall.Models;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json;
using System.Linq;
using System.Collections.Generic;
using System.Text;
using ServiceBus.ApiGateway.Core.Business.Enums;

namespace Mediator.IPG.ChargeCard.SelfCall
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var body = dispatcherMessage.BodyBytes.ConvertToString();
                var inputRequest = body.JsonDeserialize<InputRequest>();

                int numberOfItems = inputRequest.Count.ToSafeInt();

                var sb = new StringBuilder();
                sb.Append('[');
                for (int i = 0; i < numberOfItems; i++)
                    sb.Append(body + ',');

                sb.Remove(sb.Length - 1, 1);
                sb.Append("]");

                var resultJson = sb.ToString();

                dispatcherMessage.BodyBytes = resultJson.ConvertToBytes();
                dispatcherMessage.SecondaryBodyBytes = dispatcherMessage.BodyBytes;
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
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

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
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


        #endregion
    }
}