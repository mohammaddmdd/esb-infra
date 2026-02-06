using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Threading.Tasks;
using System.Net;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Options;
using System.Linq;

namespace Mediator.ModernBanking.UserAccessInfo
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestItem = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();

                ValidateEnums(requestItem, dispatcherMessage);

                var modernBankingToken = dispatcherMessage.GetExtraValue<string>("ModernBankingToken");

                if (string.IsNullOrEmpty(modernBankingToken))
                {
                    MoveToPrevMediatorToGetValidToken(dispatcherMessage);
                    return;
                }

                AddTokenToHeader(dispatcherMessage, modernBankingToken);

                dispatcherMessage.EndPointModel.QueryStrings = new Dictionary<string, string>
                {
                    {"input.customerNumber", requestItem.CustomerNumber },
                    {"input.subsystem", requestItem.Subsystem.ToString()  },
                    {"input.authenticationMethod", requestItem.AuthenticationMethod.ToString()  },
                };
                dispatcherMessage.HttpMethod = HttpMethodType.Get;
                dispatcherMessage.ContentType = "application/json";

            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message);
                throw new MediatorException(ex.Message, 0);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                if (dispatcherMessage.StatusCode == HttpStatusCode.OK)
                {
                    var model = dispatcherMessage.EndPointResponse.JsonDeserialize<List<CustomerInfo>>();
                    if (model != null && model.Any())
                    {
                        var message = await requestManager.GetResultMessageByRsCode(1);
                        dispatcherMessage.EndPointResponse = SetSuccessResult(message, model);
                    }
                    else
                    {
                        var message = await requestManager.GetResultMessageByRsCode(1122);
                        dispatcherMessage.EndPointResponse = SetErrorResult(message, message.FaMessage);
                    }

                }
                else if (dispatcherMessage.StatusCode == HttpStatusCode.Unauthorized)
                {
                    logger.MediatorOutFlowData("UnAuthorized");
                    await ClearDependentCacheAndMoveBackward(cacheService, requestManager, dispatcherMessage);
                    return;
                }

                else if (dispatcherMessage.StatusCode == HttpStatusCode.InternalServerError || dispatcherMessage.StatusCode == HttpStatusCode.BadRequest)
                {
                    var response = dispatcherMessage.EndPointResponse.JsonDeserialize<ErrorResponseModel>();
                    var message = await requestManager.GetThirdPartyResultMessages("ModernBanking", response.code);
                    dispatcherMessage.EndPointResponse = SetErrorResult(message, response.message);
                }
                else
                {
                    var message = await requestManager.GetResultMessageByRsCode(0);
                    dispatcherMessage.EndPointResponse = SetErrorResult(message, message.FaMessage);
                }
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }

            dispatcherMessage.StatusCode = HttpStatusCode.OK;
            dispatcherMessage.ContentType = "application/json";
        }

        #region Private methods
        private void ValidateEnums(RequestModel requestItem, DispatcherMessage dispatcherMessage)
        {
            var SubsystemEnums = dispatcherMessage.ApiOptions["Subsystem"].Split(',').ToList();
            if (!SubsystemEnums.Contains(requestItem.Subsystem.ToString()))
                throw new MediatorException("Invalid input", 1038, new List<ErrorItem> { new ErrorItem { Code = 2941, Desc = "", ParamName = "Subsystem" } });

            var AuthenticationMethod = dispatcherMessage.ApiOptions["AuthenticationMethod"].Split(',').ToList();
            if (!AuthenticationMethod.Contains(requestItem.AuthenticationMethod.ToString()))
                throw new MediatorException("Invalid input", 1038, new List<ErrorItem> { new ErrorItem { Code = 2941, Desc = "", ParamName = "AuthenticationMethod" } });

        }

        private string SetErrorResult(Message message, string errorMessage)
        {
            return new
            {
                IsSuccess = false,
                message.RsCode,
                Message = errorMessage
            }.ToJson();
        }

        private string SetSuccessResult(Message message, List<CustomerInfo> model)
        {
            return new
            {
                IsSuccess = true,
                message.RsCode,
                Message = message.FaMessage,
                ResultData = model
            }.ToJson();
        }

        private void MoveToPrevMediatorToGetValidToken(IDispatcherMessage dispatcherMessage)
        {
            dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.IndexOf("Mediator.ModernBanking.GetToken");
            dispatcherMessage.IsPreMediationStep = true;
        }

        private void AddTokenToHeader(IDispatcherMessage dispatcherMessage, string token)
        {
            if (!dispatcherMessage.RequestHeaders.ContainsKey("Authorization"))
                dispatcherMessage.RequestHeaders.Add("Authorization", new[] { token });
            else
                dispatcherMessage.RequestHeaders["Authorization"] = new[] { token };
        }

        private async Task ClearDependentCacheAndMoveBackward(IBackendCacheService cacheService, IRequestManager requestManager, DispatcherMessage dispatcherMessage)
        {
            await cacheService.DeleteKey("ModernBankingToken");
            MoveToPrevMediatorToGetValidToken(dispatcherMessage);
        }
        #endregion

    }
}
