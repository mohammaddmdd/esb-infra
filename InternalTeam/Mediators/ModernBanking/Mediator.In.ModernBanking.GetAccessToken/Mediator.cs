using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.Enums;
using System;
using System.Threading.Tasks;
using System.Net;
using System.Collections.Generic;
using Mediator.In.ModernBanking.GetAccessToken.Models;

namespace Mediator.In.ModernBanking.GetAccessToken
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();
                GenerateRequest(dispatcherMessage, requestModel);
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.ContentType = "application/x-www-form-urlencoded";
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
                if (dispatcherMessage.StatusCode == HttpStatusCode.OK)
                {
                    var responseModel = dispatcherMessage.EndPointResponse.JsonDeserialize<SuccessResponseModel>();
                    var message = await requestManager.GetResultMessageByRsCode(1);
                    dispatcherMessage.EndPointResponse = ResultModel.Set(message, responseModel);
                }
                else if (dispatcherMessage.StatusCode == HttpStatusCode.BadRequest || dispatcherMessage.StatusCode == HttpStatusCode.InternalServerError)
                {
                    var unsuccessResponseModel = dispatcherMessage.EndPointResponse.JsonDeserialize<UnsuccessResponseModel>();
                    var message = await requestManager.GetThirdPartyResultMessages("ModernBanking", unsuccessResponseModel.Error);
                    if (string.IsNullOrEmpty(unsuccessResponseModel.Error_description))
                    {
                        var error = unsuccessResponseModel.Error.ToLower();
                        if (error == "invalid_client" || error == "unsupported_grant_type")
                        {
                            message = await requestManager.GetResultMessageByRsCode(1711);
                        }
                    }
                    else
                    {
                        message.FaMessage = unsuccessResponseModel.Error_description;
                    }
                    dispatcherMessage.EndPointResponse = ResultModel.Set(message);
                }
                else
                {
                    var message = await requestManager.GetResultMessageByRsCode(0);
                    dispatcherMessage.EndPointResponse = ResultModel.Set(message);
                }
                dispatcherMessage.StatusCode = HttpStatusCode.OK;
                dispatcherMessage.ContentType = "application/json";
            }
            catch (Exception exception)
            {
                logger.MediatorOutFlowCatch("OutFlowException", exception);
                throw new MediatorException("OutFlowException", 0);
            }
        }
        #region Private Methods
        private static void GenerateRequest(DispatcherMessage dispatcherMessage, RequestModel requestModel)
        {
            dispatcherMessage.UrlEncodeParams = new List<KeyValuePair<string, string>>
                        {
                             new KeyValuePair<string,string>("grant_type",requestModel.GrantType),
                             new KeyValuePair<string,string>("client_id",requestModel.ClientId),
                             new KeyValuePair<string,string>("client_secret",requestModel.ClientSecret),
                             new KeyValuePair<string,string>("username",requestModel.Username),
                             new KeyValuePair<string,string>("password",requestModel.Password),
                             new KeyValuePair<string,string>("newpassword",requestModel.NewPassword)
                        };
        }
        #endregion
    }
}