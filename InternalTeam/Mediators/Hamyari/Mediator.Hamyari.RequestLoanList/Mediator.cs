using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using System.Net;
using System.Collections.Generic;
using Mediator.Hamyari.RequestLoanList.Models;
using Mediator.Hamyari.RequestLoanList.Helpers;

namespace Mediator.Hamyari.RequestLoanList
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();
                var badRequestResult = await CommonHelper.IsBadRequest(requestModel);
                if (badRequestResult != null && badRequestResult.Count > 0)
                {
                    var message = await requestManager.GetResultMessageByRsCode(1038);
                    throw new MediatorException("BadRequest", message.RsCode, badRequestResult);
                }
                dispatcherMessage.EndPointModel.QueryStrings = OutputRequestModel.Create(requestModel, dispatcherMessage);
                OutputRequestModel.AddHeaders(dispatcherMessage, requestModel);
                dispatcherMessage.ContentType = "application/json-patch+json";
                dispatcherMessage.HttpMethod = HttpMethodType.Get;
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
            string endpointResponse;
            try
            {
                if (dispatcherMessage.StatusCode == HttpStatusCode.OK)
                {
                    var response = dispatcherMessage.EndPointResponse.JsonDeserialize<List<SuccessResponseModel>>();
                    var message = await requestManager.GetResultMessageByRsCode(1);
                    endpointResponse = ResultModel.Create(message, response);
                }
                else
                {
                    var response = dispatcherMessage.EndPointResponse.JsonDeserialize<ErrorResponse>();
                    var message = await requestManager.GetThirdPartyResultMessages("Hamyari", response?.ErrorCode.ToString());
                    if (!string.IsNullOrEmpty(response?.Message))
                        message.FaMessage = response?.Message;
                    if (response?.ModelStateErrors != null && response?.ModelStateErrors.Count > 0)
                    {
                        var errorListResult = CommonHelper.SetErrorList(response);
                        if(errorListResult.Count > 0)
                            endpointResponse = ResultModel.CreateErrorResponse(message.FaMessage, errorListResult);
                        else
                            endpointResponse = ResultModel.Create(message);
                    }
                    else
                    endpointResponse = ResultModel.Create(message);
                }

                dispatcherMessage.EndPointResponse = endpointResponse;
                dispatcherMessage.StatusCode = HttpStatusCode.OK;
                dispatcherMessage.ContentType = "application/json";
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch("OutFlowException", ex);
                throw new MediatorException("OutFlowException", 0);
            }
        } 
    }
}
