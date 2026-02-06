using Mediator.In.BCP.InquiryTypeList.Helpers;
using Mediator.In.BCP.InquiryTypeList.Models;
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

namespace Mediator.In.BCP.InquiryTypeList
{
    internal class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {

                Validator.ValidateInputRequestHeader(dispatcherMessage);

                var inputRequestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();
                Validator.ValidateInputIbanList(inputRequestModel);

                dispatcherMessage.SecondaryBodyBytes = OutputRequestModel.Create(inputRequestModel.Iban).ToSafeJson().ConvertToBytes();
                dispatcherMessage.ContentType = "application/json";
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
                dispatcherMessage.ContentType = "application/json";
                Message message;

                switch (dispatcherMessage.StatusCode)
                {
                    case HttpStatusCode.OK:
                        var responseModel = dispatcherMessage.EndPointResponse.JsonDeserialize<Models.ResponseModel>();
                        message = await requestManager.GetThirdPartyResultMessages("BCP", responseModel.RsCode);

                        if (responseModel.RsCode == "0")
                        {
                            dispatcherMessage.EndPointResponse = ResultModel.Create(message, responseModel);
                        }
                        else
                        {
                            if (!string.IsNullOrEmpty(responseModel.Error))
                            {
                                message.FaMessage = responseModel.Error;
                            }
                            dispatcherMessage.EndPointResponse = ResultModel.Create(message);
                        }
                        return;

                    case HttpStatusCode.RequestTimeout:
                        message = await requestManager.GetResultMessageByRsCode(804);
                        break;

                    case HttpStatusCode.InternalServerError:
                        message = await requestManager.GetResultMessageByRsCode(805);
                        break;

                    case HttpStatusCode.BadRequest:
                        var errorResponseModel = dispatcherMessage.EndPointResponse.JsonDeserialize<Models.ResponseModel>();
                        message = await requestManager.GetResultMessageByRsCode(1038);

                        if (!string.IsNullOrEmpty(errorResponseModel.Error))
                        {
                            message.FaMessage = errorResponseModel.Error;
                        }
                        dispatcherMessage.EndPointResponse = ResultModel.Create(message);
                        break;

                    default:
                        message = await requestManager.GetResultMessageByRsCode(0);
                        break;
                }
                dispatcherMessage.StatusCode = HttpStatusCode.OK;
                dispatcherMessage.EndPointResponse = ResultModel.Create(message);
            }
            catch (Exception exception)
            {
                logger.MediatorOutFlowCatch("OutFlowException", exception);
                throw new MediatorException("OutFlowException", 0);
            }
        }
    }
}
