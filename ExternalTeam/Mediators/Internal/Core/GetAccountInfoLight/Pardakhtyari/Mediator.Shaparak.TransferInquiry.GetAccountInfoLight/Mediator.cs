using Mediator.Shaparak.TransferInquiry.GetAccountInfoLight.Models.SubModels;
using Mediator.Shaparak.TransferInquiry.GetAccountInfoLight.Helpers;
using Mediator.Shaparak.TransferInquiry.GetAccountInfoLight.Shared;
using Mediator.Shaparak.TransferInquiry.GetAccountInfoLight.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Cache;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;
using System.Net;
using System;

//ESBEX-3132
namespace Mediator.Shaparak.TransferInquiry.GetAccountInfoLight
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

                if (response?.ResultData is null)
                {
                    logger.LogInformation($"GetAccountInfoLight ResultData Is Null And Message Is : {response.Message}");

                    error = Error.Set(0, MediatorConst.UnknownErrorMessage, response.Message);
                    errorList.Add(error);
                }
                else
                {
                    var inputRequest = dispatcherMessage.GetExtraValue<string>($"{MediatorConst.Request}-{dispatcherMessage.GetMediatorName()}");
                    var ibans = inputRequest.JsonDeserialize<List<InputRequest>>();
                    var validAccountCode = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.ValidAccountCode).ToSafeInt();

                    for (int i = 0; i < response.ResultData?.Count; i++)
                    {
                        var accountType = response.ResultData[i]?.InnerResultData?.AccountType;
                        if (accountType is null)
                        {
                            error = Error.Set(0, MediatorConst.UnknownErrorMessage, $"{MediatorConst.SourceIban}[{i}] : {response.ResultData[i]?.Message}");
                            errorList.Add(error);
                        }
                        else
                        {
                            if (accountType?.Code is null)
                            {
                                error = Error.Set(0, MediatorConst.UnknownErrorMessage, $"{MediatorConst.SourceIban}[{i}] : {ibans[i].DepositNumberOrIBAN}");
                                errorList.Add(error);
                            }
                            else if (accountType?.Code != validAccountCode)
                            {
                                error = Error.Set(13, MediatorConst.InvalidData, $"{MediatorConst.SourceIban}[{i}] : {ibans[i].DepositNumberOrIBAN}");
                                errorList.Add(error);
                            }
                        }
                    }
                }

                if (errorList.Any())
                    SetEndpointError(dispatcherMessage, errorList);
                else
                    dispatcherMessage.IsPreMediationStep = true;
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

        private static void SetEndpointError(DispatcherMessage dispatcherMessage, List<Error> errorList)
        {
            var result = UnsuccessResult.Create(errorList);
            dispatcherMessage.EndPointResponse = result.ToSafeJson();
            dispatcherMessage.FlowState = false;
            dispatcherMessage.IsPreMediationStep = false;
            dispatcherMessage.StatusCode = HttpStatusCode.OK;
        }

        #endregion
    }
}