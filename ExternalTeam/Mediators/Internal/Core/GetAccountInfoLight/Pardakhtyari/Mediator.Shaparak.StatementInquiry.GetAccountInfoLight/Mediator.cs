using Mediator.Shaparak.StatementInquiry.GetAccountInfoLight.Helpers;
using Mediator.Shaparak.StatementInquiry.GetAccountInfoLight.Models;
using Mediator.Shaparak.StatementInquiry.GetAccountInfoLight.Models.SubModels;
using Mediator.Shaparak.StatementInquiry.GetAccountInfoLight.Shared;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;

//ESBEX-3133
namespace Mediator.Shaparak.StatementInquiry.GetAccountInfoLight
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.GetExtraValue<string>($"{MediatorConst.Request}-{dispatcherMessage.GetMediatorName()}");
                dispatcherMessage.SecondaryBodyBytes = inputRequest.ConvertToBytes();
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(dispatcherMessage.EndPointResponse))
                    throw new MediatorException("EndPointResponseIsEmpty", 0);

                var response = dispatcherMessage.EndPointResponse.JsonDeserialize<Response>() ?? throw new MediatorException("GetAccountInfoLightResponseIsNull", 0);

                var errorList = new List<Error>();
                var error = new Error();

                var inputRequest = dispatcherMessage.GetExtraValue<string>($"{MediatorConst.Request}-{dispatcherMessage.GetMediatorName()}");
                var iban = inputRequest.JsonDeserialize<InputRequest>()?.DepositNumberOrIBAN;

                if (response.ResultData is null)
                {
                    logger.LogInformation($"GetAccountInfoLight ResultData Is Null And Message Is : {response.Message}");

                    error = Error.Set(0, MediatorConst.UnknownErrorMessage, response.Message);
                    errorList.Add(error);
                    SetUnsuccessResult(dispatcherMessage, errorList);
                }
                else
                {
                    var validAccountCode = CommonHelpers.GetConfig(dispatcherMessage, MediatorConst.ValidAccountCode).ToSafeInt();
                    var accountType = response.ResultData.AccountType;

                    if (accountType?.Code != null && accountType.Code == validAccountCode)
                        dispatcherMessage.IsPreMediationStep = true;
                    else
                    {
                        if (accountType?.Code is null)
                        {
                            error = Error.Set(0, MediatorConst.UnknownErrorMessage, $"{MediatorConst.Iban} : {iban}");
                            errorList.Add(error);
                        }
                        else if (accountType.Code != validAccountCode)
                        {
                            error = Error.Set(13, MediatorConst.InvalidData, $"{MediatorConst.Iban} : {iban}");
                            errorList.Add(error);
                        }
                    }
                }

                if (errorList.Any())
                    SetUnsuccessResult(dispatcherMessage, errorList);
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                var message = await requestManager.GetResultMessageByRsCode(0);
                throw new MediatorException(message.EnMessage, message.RsCode);
            }
        }

        #region Private Methods
        private void SetUnsuccessResult(DispatcherMessage dispatcherMessage, List<Error> errorList)
        {
            var result = Result.Set(errorList);
            dispatcherMessage.EndPointResponse = result.ToSafeJson();
            dispatcherMessage.FlowState = false;
            dispatcherMessage.IsPreMediationStep = false;
            dispatcherMessage.StatusCode = HttpStatusCode.OK;
        }

        #endregion
    }
}