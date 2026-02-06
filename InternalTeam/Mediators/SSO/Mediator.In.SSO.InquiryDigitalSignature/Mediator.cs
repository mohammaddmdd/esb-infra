using Mediator.In.SSO.InquiryDigitalSignature.Helpers;
using Mediator.In.SSO.InquiryDigitalSignature.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System.Net;

namespace Mediator.In.SSO.InquiryDigitalSignature
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();
                Validator.AccessTokenValidation(dispatcherMessage);
                dispatcherMessage.SecondaryBodyBytes = OutputRequestModel.Create(inputRequestModel, dispatcherMessage.Client?.OrganizationCodes[0]);
                dispatcherMessage.SetExtraValue("REQUEST-MEDIATOR.IN.SSO.INQUIRYDIGITALSIGNATURE", inputRequestModel.ToJson());
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.ContentType = "application/json";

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
                var isNotPure = dispatcherMessage.MediatorNamespaces.Any(x => x.ToUpper() == "MEDIATOR.IN.CORE.SENDDIGITALCHEQUEBOOKREQUEST");
                Message message;
                if (dispatcherMessage.IsSuccessStatusCode || !string.IsNullOrEmpty(dispatcherMessage.EndPointResponse))
                {
                    var responseModel = dispatcherMessage.EndPointResponse.JsonDeserialize<ResponseModel>();
                    message = await requestManager.GetThirdPartyResultMessages("SSO", responseModel?.rs_code.ToSafeString());

                    if (message.RsCode != 1)
                    {
                        if (!string.IsNullOrEmpty(responseModel?.ErrorMessage?.Message))
                        {
                            message.FaMessage = responseModel?.ErrorMessage?.Message;
                        }
                        dispatcherMessage.EndPointResponse = ResultModel.Create(message);
                    }
                    else
                    {
                        dispatcherMessage.EndPointResponse = ResultModel.Create(message, responseModel);
                        dispatcherMessage.SetExtraValue("RESPONSE-MEDIATOR.IN.SSO.INQUIRYDIGITALSIGNATURE", dispatcherMessage.EndPointResponse);
                        if (isNotPure)
                            dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.IndexOf("Mediator.In.Core.SendDigitalChequeBookRequest");
                    }
                }
                else if (dispatcherMessage.StatusCode == HttpStatusCode.RequestTimeout)
                    dispatcherMessage.EndPointResponse = ResultModel.Create(await requestManager.GetResultMessageByRsCode(804));

                else if (dispatcherMessage.StatusCode == HttpStatusCode.InternalServerError)
                    dispatcherMessage.EndPointResponse = ResultModel.Create(await requestManager.GetResultMessageByRsCode(805));

                else
                    dispatcherMessage.EndPointResponse = ResultModel.Create(await requestManager.GetResultMessageByRsCode(0));

                if (isNotPure)
                    dispatcherMessage.FlowState = true;
            }
            catch (Exception exception)
            {
                logger.MediatorOutFlowCatch("OutFlowException", exception);
                throw new MediatorException("OutFlowException", 0);
            }
            dispatcherMessage.ContentType = "application/json";
        }
    }
}
