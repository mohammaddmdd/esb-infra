using Microsoft.Extensions.Logging;
using System.Threading.Tasks;
using System;
using Mediator.In.Switch.GetMonitoringInformation.Models;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Options;
using System.Linq;
using Polly;

namespace Mediator.In.Switch.GetMonitoringInformation
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var switchToken = dispatcherMessage.GetExtraValue<string>("SwitchToken");
                var xsrfToken = dispatcherMessage.GetExtraValue<string>("XSRF-TOKEN");

                if (string.IsNullOrWhiteSpace(switchToken) || string.IsNullOrWhiteSpace(xsrfToken))
                {
                    dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.FindIndex(f => f.Equals("Mediator.Switch.Login", StringComparison.OrdinalIgnoreCase));
                    return;
                }

                AddHeader(dispatcherMessage, switchToken, xsrfToken);
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.ContentType = "application/json";
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception exception)
            {
                logger.MediatorInFlowCatch(exception.Message);
                throw new MediatorException(exception.Message, 0);
            }
        }
        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                dynamic dynamicResponseModel = null;
                Message message;
                await Policy<dynamic>
                    .Handle<MediatorException>()
                    .FallbackAsync(async cancellationToken => dynamicResponseModel = dispatcherMessage.EndPointResponse.JsonDeserialize<FailedResponseModel>())
                    .ExecuteAsync(async () => dynamicResponseModel = dispatcherMessage.EndPointResponse.JsonDeserialize<ResponseModel>());

                if (dynamicResponseModel is ResponseModel responseModel)
                {
                    if (new[] { "2001", "2002", "2003", "3001" }.Contains(responseModel.ResponseCode))
                    {
                        await cacheService.DeleteKey("SwitchToken");
                        await cacheService.DeleteKey("XSRF-TOKEN");
                        dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.FindIndex(f => f.Equals("Mediator.Switch.Login", StringComparison.OrdinalIgnoreCase));
                        return;
                    }
                    message = await requestManager.GetThirdPartyResultMessages("Switch", responseModel.ResponseCode);
                    dispatcherMessage.EndPointResponse = ResultModel.Set(true, message.FaMessage, message.RsCode, responseModel.Data);
                }
                else
                {
                    var failedResponseModel = dynamicResponseModel as FailedResponseModel;
                    message = await requestManager.GetThirdPartyResultMessages("Switch", failedResponseModel.ResponseCode);
                    dispatcherMessage.EndPointResponse = ResultModel.Set(false, message.FaMessage, message.RsCode);
                }
                dispatcherMessage.ContentType = "application/json";
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException("OutFlowException", 0);
            }
        }

        #region Private Methods
        private static void AddHeader(DispatcherMessage dispatcherMessage, string switchToken, string xsrfToken)
        {
            if (!dispatcherMessage.RequestHeaders.ContainsKey("Authorization"))
                dispatcherMessage.RequestHeaders.Add("Authorization", new[] { switchToken });
            else
                dispatcherMessage.RequestHeaders["Authorization"] = new[] { switchToken };

            if (!dispatcherMessage.RequestHeaders.ContainsKey("X-XSRF-TOKEN"))
                dispatcherMessage.RequestHeaders.Add("X-XSRF-TOKEN", new[] { xsrfToken });
            else
                dispatcherMessage.RequestHeaders["X-XSRF-TOKEN"] = new[] { xsrfToken };

            if (!dispatcherMessage.RequestHeaders.ContainsKey("origin"))
                dispatcherMessage.RequestHeaders.Add("origin", new[] { dispatcherMessage.ApiOptions["SwitchOrigin"] });
        }
        #endregion
    }
}
