using System;
using System.Collections.Generic;
using System.Net;
using System.Threading.Tasks;
using Mediator.In.ModernBanking.GetTransferOtp.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.In.ModernBanking.GetTransferOtp
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var otpRequestModel = dispatcherMessage.GetExtraValue<string>("OTPRequestModel".ToUpper());
                var requestModel = !string.IsNullOrEmpty(otpRequestModel)
                    ? otpRequestModel.JsonDeserialize<RequestModel>()
                    : dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();
                AddTokenToHeader(dispatcherMessage);
                dispatcherMessage.EndPointModel.QueryStrings = GenerateQueryStringRequest(requestModel);
                dispatcherMessage.HttpMethod = HttpMethodType.Get;
                dispatcherMessage.ContentType = "text/plain";
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception exception)
            {
                logger.MediatorInFlowCatch(exception.Message, exception);
                throw new MediatorException("InFlowException", 0);
            }
        }
        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                if (dispatcherMessage.StatusCode == HttpStatusCode.OK)
                {
                    var responseModel = dispatcherMessage.EndPointResponse.JsonDeserialize<ResponseModel>();
                    var message = await requestManager.GetResultMessageByRsCode(1);
                    dispatcherMessage.EndPointResponse = ResultModel.Set(true, message.FaMessage, message.RsCode, responseModel.Otp);
                }
                else if (dispatcherMessage.StatusCode == HttpStatusCode.Unauthorized)
                {
                    logger.MediatorOutFlowData("UnAuthorized");
                    var message = await requestManager.GetResultMessageByRsCode(1711);
                    dispatcherMessage.EndPointResponse = ResultModel.Set(false, message.FaMessage, message.RsCode);
                }
                else if ((dispatcherMessage.StatusCode == HttpStatusCode.BadRequest || dispatcherMessage.StatusCode == HttpStatusCode.InternalServerError) && !string.IsNullOrEmpty(dispatcherMessage.EndPointResponse))
                {
                    var responseModel = dispatcherMessage.EndPointResponse.JsonDeserialize<ErrorResponseModel>();
                    var message = await requestManager.GetThirdPartyResultMessages("ModernBanking", responseModel.Code);
                    if (!string.IsNullOrEmpty(responseModel.Validations?.InputReturnMode[0]))
                        message.FaMessage = responseModel.Validations?.InputReturnMode[0];
                    dispatcherMessage.EndPointResponse = ResultModel.Set(false, message.FaMessage, message.RsCode);
                }
                else
                {
                    var message = await requestManager.GetResultMessageByRsCode(804);
                    dispatcherMessage.EndPointResponse = ResultModel.Set(false, message.FaMessage, message.RsCode);
                }
                dispatcherMessage.StatusCode = HttpStatusCode.OK;
                dispatcherMessage.ContentType = "application/json";
                dispatcherMessage.SetExtraValue("OTPResponseModel".ToUpper(), dispatcherMessage.EndPointResponse);
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }

        #region Private Methods

        private Dictionary<string, string> GenerateQueryStringRequest(RequestModel requestModel)
        {
            return new Dictionary<string, string>
                {
                   { "input.returnMode", requestModel.ReturnMode.ToString() },
                   { "input.CustomerNumber", requestModel.CustomerNumber.ToString() }
                };
        }

        private void AddTokenToHeader(DispatcherMessage dispatcherMessage)
        {
            var modernBankingToken = dispatcherMessage.ApiOptions["ModernBankingToken"];
            if (!dispatcherMessage.RequestHeaders.ContainsKey("Authorization"))
                dispatcherMessage.RequestHeaders.Add("Authorization", new[] { modernBankingToken });
            else
                dispatcherMessage.RequestHeaders["Authorization"] = new[] { modernBankingToken };
        }

        #endregion
    }
}