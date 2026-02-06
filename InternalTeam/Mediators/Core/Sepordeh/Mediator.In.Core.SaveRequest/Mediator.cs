using Mediator.In.Core.SaveRequest.Helpers;
using Mediator.In.Core.SaveRequest.Models;
using Microsoft.Extensions.Logging;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.In.Core.SaveRequest
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var hasServiceCode = dispatcherMessage.StaticValues.TryGetValue("ESB-In-Core-ServiceCode", out string serviceCode);
                if (!hasServiceCode)
                {
                    throw new MediatorException("StaticValue with name: `ESB-In-Core-ServiceCode` not define on dashboard.", 0);
                }

                dispatcherMessage.X_Www_Form_Urlencoded_Content = await OutputRequestModel.CreateAsync(dispatcherMessage, serviceCode);
                dispatcherMessage.ContentType = "application/x-www-form-urlencoded";
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception exception)
            {
                logger.MediatorInFlowCatch("InFlowException", exception);
                throw new MediatorException("InFlowException", 0);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                dispatcherMessage.StaticValues.TryGetValue("ESB-In-Core-ServiceCode", out string serviceCode);

                dynamic deserializeResponse = null;
                await Policy<dynamic>
                    .Handle<InvalidOperationException>()
                    .FallbackAsync(async cancellationToken => deserializeResponse = await dispatcherMessage.EndPointResponse.XmlDeserialize<GeneralVO>())
                    .ExecuteAsync(async () => deserializeResponse = await dispatcherMessage.EndPointResponse.XmlDeserialize<ResponseModel>());

                if (deserializeResponse is ResponseModel responseModel)
                {
                    var message = await requestManager.GetThirdPartyResultMessages("Core", responseModel.rsCode);
                    if (message.RsCode != 1 && !string.IsNullOrEmpty(responseModel.errorMessage))
                    {
                        message.FaMessage = responseModel.errorMessage;
                    }
                    dispatcherMessage.EndPointResponse = ResultModel.Create(message);
                    CommonHelper.UpdateTransaction(dispatcherMessage, message, responseModel, serviceCode);
                }
                else
                {
                    var generalModel = deserializeResponse as GeneralVO;
                    var message = await requestManager.GetThirdPartyResultMessages("Core", generalModel.rsCode);
                    if (!string.IsNullOrEmpty(generalModel.errorMessage))
                    {
                        message.FaMessage = generalModel.errorMessage;
                    }
                    dispatcherMessage.EndPointResponse = ResultModel.Create(message);
                    CommonHelper.UpdateTransaction(dispatcherMessage, message, generalModel, serviceCode);
                }
                dispatcherMessage.ContentType = "application/json";
            }
            catch (Exception exception)
            {
                logger.MediatorOutFlowCatch("OutFlowException", exception);
                throw new MediatorException("OutFlowException", 0);
            }
        }
    }
}
