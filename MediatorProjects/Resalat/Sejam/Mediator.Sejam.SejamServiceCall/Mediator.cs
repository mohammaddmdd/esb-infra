using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using System.Threading.Tasks;
using System.Linq;
using ServiceBus.ApiGateway.Core.Business.Enums;
using System;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using System.Net;

namespace Mediator.Sejam.SejamServiceCall
{
    public class Mediator : ISingleFlowMediator
    {
        private const string methodTypeKey = "methodeType";
        private const string routeKey = "route";

        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var token = dispatcherMessage.GetExtraValue<string>("SejamToken");
                if (string.IsNullOrEmpty(token))
                {
                    dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.IndexOf("Mediator.Sejam.GetToken");
                    return;
                }

                if ((!dispatcherMessage.RequestHeaders.ContainsKey(methodTypeKey)) ||
                     (!dispatcherMessage.RequestHeaders.ContainsKey(routeKey)))
                {
                    SetResponseAsBadRequest(dispatcherMessage);
                    return;
                }

                var route = dispatcherMessage.RequestHeaders.GetValue(routeKey).FirstOrDefault();
                if (string.IsNullOrEmpty(route))
                {
                    SetResponseAsBadRequest(dispatcherMessage);
                    return;
                }
                dispatcherMessage.EndPointModel.EndPointUri += $"{route}";


                var methodTypeValue = dispatcherMessage.RequestHeaders.GetValue(methodTypeKey).FirstOrDefault();
                if (int.TryParse(methodTypeValue, out int methodType) && !Enum.IsDefined(typeof(MethodType), methodType))
                {
                    SetResponseAsBadRequest(dispatcherMessage);
                    return;
                }

                switch ((MethodType)methodType)
                {
                    case MethodType.Post:
                        if (dispatcherMessage.BodyBytes == null || dispatcherMessage.BodyBytes.Length == 0)
                        {
                            SetResponseAsBadRequest(dispatcherMessage);
                            return;
                        }

                        dispatcherMessage.HttpMethod = HttpMethodType.Post;
                        dispatcherMessage.SecondaryBodyBytes = dispatcherMessage.BodyBytes;
                        break;
                    case MethodType.Get:
                        dispatcherMessage.HttpMethod = HttpMethodType.Get;
                        PrepareForGetRequest(dispatcherMessage);
                        break;
                    default:
                        SetResponseAsBadRequest(dispatcherMessage);
                        break;
                }

                dispatcherMessage.RequestHeaders.Remove(methodTypeKey);
                dispatcherMessage.RequestHeaders.Remove(routeKey);
                dispatcherMessage.RequestHeaders["Authorization"] = new[] { token };
                dispatcherMessage.ContentType = "application/json-patch+json";

            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch("SejamServiceCall", ex);
                throw new MediatorException(ex.Message, 0);
            }
        }

        #region private methods
        private static void SetResponseAsBadRequest(DispatcherMessage dispatcherMessage)
        {
            dispatcherMessage.StatusCode = HttpStatusCode.BadRequest;
            dispatcherMessage.FlowState = false;
            dispatcherMessage.EndPointResponse = new SejamResponseModel
            {
                error = new Error { errorCode = "400", customMessage = "BadRequest" }
            }.ToJson();
        }

        private void PrepareForGetRequest(DispatcherMessage dispatcherMessage)
        {
            if (dispatcherMessage.BodyBytes == null || dispatcherMessage.BodyBytes.Length == 0)
                return;

            var model = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<Dictionary<string, string>>();
            if (model != null)
                dispatcherMessage.EndPointModel.QueryStrings = model;

            dispatcherMessage.BodyBytes = null;
        }

        #endregion
    }
}
