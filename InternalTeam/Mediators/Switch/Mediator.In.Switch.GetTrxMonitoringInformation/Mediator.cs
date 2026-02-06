using Mediator.In.Switch.GetTrxMonitoringInformation.Models;
using Microsoft.Extensions.Logging;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mediator.In.Switch.GetTrxMonitoringInformation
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
                var requestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();
                var switchRequest = requestModel.SetSwitchRequest();
                dispatcherMessage.SecondaryBodyBytes = Encoding.UTF8.GetBytes(switchRequest);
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
                throw new MediatorException("InFlowException", 0);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                dynamic dynamicResponseModel = null;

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
                    Message message = await requestManager.GetThirdPartyResultMessages("Switch", responseModel.ResponseCode);
                    dispatcherMessage.EndPointResponse = ResultModel.Set(message, responseModel.Data);
                }
                else
                {
                    var failedResponseModel = dynamicResponseModel as FailedResponseModel;
                    Message message = await requestManager.GetThirdPartyResultMessages("Switch", failedResponseModel.ResponseCode);
                    dispatcherMessage.EndPointResponse = ResultModel.Set(message);
                }
                dispatcherMessage.ContentType = "application/json";
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException("OutFlowException", 0);
            }
        }

        private void AddHeader(DispatcherMessage dispatcherMessage, string switchToken, string xsrfToken)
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
    }
}
