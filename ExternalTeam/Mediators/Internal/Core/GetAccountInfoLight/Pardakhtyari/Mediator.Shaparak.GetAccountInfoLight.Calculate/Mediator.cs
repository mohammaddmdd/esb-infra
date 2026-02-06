using Mediator.Shaparak.GetAccountInfoLight.Calculate.Models.SubModels;
using Mediator.Shaparak.GetAccountInfoLight.Calculate.Helpers;
using Mediator.Shaparak.GetAccountInfoLight.Calculate.Models;
using Mediator.Shaparak.GetAccountInfoLight.Calculate.Shared;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Cache;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Threading.Tasks;
using System;
using System.Linq;

//ESBEX-3084
namespace Mediator.Shaparak.GetAccountInfoLight.Calculate
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var accountInfoLight = dispatcherMessage.GetExtraValue<string>($"{MediatorConst.Response}-{MediatorConst.SelfCallResponse}");
                if (string.IsNullOrWhiteSpace(accountInfoLight))
                    throw new MediatorException("GetAccountInfoLight EndPointResponse Is Empty", (int)RsCodeType.UnknownError);

                var inputData = accountInfoLight.JsonDeserialize<InputRequest>();
                var errorList = new List<Error>();
                var error = new Error();

                if (inputData?.ResultData is null)
                {
                    logger.LogInformation($"GetAccountInfoLight ResultData Is Null And Message Is : {inputData.Message}");

                    error = Error.Set(0, MediatorConst.UnknownErrorMessage, inputData.Message);
                    errorList.Add(error);                    
                }
                else
                {
                    var validAccountCode = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.ValidAccountCode).ToSafeInt();
                    var accountType = inputData.ResultData.AccountType;

                    if (accountType?.Code != null && accountType.Code == validAccountCode)
                        dispatcherMessage.IsPreMediationStep = true;
                    else
                    {
                        if (accountType?.Code is null)
                        {
                            error = Error.Set(0, MediatorConst.UnknownErrorMessage, MediatorConst.SourceIban);
                            errorList.Add(error);
                        }
                        else if (accountType.Code != validAccountCode)
                        {
                            error = Error.Set(13, MediatorConst.InvalidData, MediatorConst.SourceIban);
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
                var message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.UnknownError);
                throw new MediatorException(message.EnMessage, message.RsCode);
            }
        }

        #region Private Methods

        private static void SetUnsuccessResult(DispatcherMessage dispatcherMessage, List<Error> errorList)
        {
            var trackingNumber = dispatcherMessage.GetExtraValue<string>(MediatorConst.ShaparakTrackingNumber);
            var shaparakRegistrationDate = dispatcherMessage.GetExtraValue<long>(MediatorConst.ShaparakRegistrationDate);

            var result = Result.Set(errorList, trackingNumber, shaparakRegistrationDate, 3);
            var resultList = new List<Result>() { result };
            dispatcherMessage.EndPointResponse = resultList.ToSafeJson();

            dispatcherMessage.FlowState = false;
            dispatcherMessage.IsPreMediationStep = false;
        }

        #endregion
    }
}