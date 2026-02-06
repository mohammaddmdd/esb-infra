using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.In.SSO.DigitalSignatureRequest.Models;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Linq;
using System.Net;
using Mediator.In.SSO.DigitalSignatureRequest.Helpers;

namespace Mediator.In.SSO.DigitalSignatureRequest
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var body = dispatcherMessage.GetExtraValue<string>($"REQUEST-{dispatcherMessage.GetMediatorName()}");
                if (string.IsNullOrWhiteSpace(body))
                    body = dispatcherMessage.BodyBytes.ConvertToString();
                var inputRequest = body.JsonDeserialize<InputRequest>();
                Validator.ValidateToken(dispatcherMessage);
                dispatcherMessage.SecondaryBodyBytes = OutputRequest.Create(inputRequest, dispatcherMessage.Client.OrganizationCodes?.FirstOrDefault());
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.ContentType = "application/json";
            }
            catch (MediatorException ex)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch("InFlowException", ex);
                throw new MediatorException("InFlowException", 0);
            }
        }
        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                Message message;

                   if (dispatcherMessage.StatusCode == HttpStatusCode.OK)
                {
                    var response = dispatcherMessage.EndPointResponse.JsonDeserialize<ResponseModel>();
                    message = await requestManager.GetThirdPartyResultMessages("SSO", response?.rs_code.ToSafeString());

                    if (message.RsCode == 1)
                        dispatcherMessage.EndPointResponse = ResultModel.Set(message, response);
                    else
                    {
                        message.FaMessage = string.IsNullOrEmpty(response?.ErrorMessage?.Message) ? message.FaMessage : response?.ErrorMessage?.Message;
                        dispatcherMessage.EndPointResponse = ResultModel.Set(message);
                    }
                }
                else if (dispatcherMessage.StatusCode == HttpStatusCode.RequestTimeout)
                    dispatcherMessage.EndPointResponse = ResultModel.Set(await requestManager.GetResultMessageByRsCode(804));

                else if (dispatcherMessage.StatusCode == HttpStatusCode.InternalServerError)

                    dispatcherMessage.EndPointResponse = ResultModel.Set(await requestManager.GetResultMessageByRsCode(805));
                else
                    dispatcherMessage.EndPointResponse = ResultModel.Set(await requestManager.GetResultMessageByRsCode(0));


                dispatcherMessage.ContentType = "application/json";
                dispatcherMessage.SetExtraValue($"RESPONSE-{dispatcherMessage.GetMediatorName()}", dispatcherMessage.EndPointResponse);
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch("OutFlowException", ex);
                if (dispatcherMessage.GetSkipProviderErrors() == 0)
                    throw new MediatorException("OutFlowException",0);
                else
                {
                    dispatcherMessage.EndPointResponse = ResultModel.Set(await requestManager.GetResultMessageByRsCode(0));
                    dispatcherMessage.SetExtraValue($"RESPONSE-{dispatcherMessage.GetMediatorName()}", dispatcherMessage.EndPointResponse);
                }
            }
        }
    }
}
