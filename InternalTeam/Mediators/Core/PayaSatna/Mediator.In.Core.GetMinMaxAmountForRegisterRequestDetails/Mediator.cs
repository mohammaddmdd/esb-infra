using Mediator.In.Core.GetMinMaxAmountForRegisterRequestDetails.Models;
using Microsoft.Extensions.Logging;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Mediator.In.Core.GetMinMaxAmountForRegisterRequestDetails
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequestModel = new InputRequestModel();
                if (dispatcherMessage.GetExtraValue<long>("REQUEST-Mediator.In.Core.GetMinMaxAmountForRegisterRequestDetails") != 0)
                {
                    inputRequestModel.ThresholdAmount = dispatcherMessage.GetExtraValue<long>("REQUEST-Mediator.In.Core.GetMinMaxAmountForRegisterRequestDetails");
                }
                else
                    inputRequestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();

                if (inputRequestModel?.ThresholdAmount != null && inputRequestModel.ThresholdAmount > 0)
                {
                    var key = "PayaMaxPayOrderAmount";
                    //   var thresholdAmount = await requestManager.SetRequestCache 
                    var result = await cacheService.GetKey<string>(key);
                    if (string.IsNullOrWhiteSpace(result))
                    {
                        await cacheService.GetLock("ThresholdPayaSatnaAmountLock");

                        result = await cacheService.GetKey<string>(key);
                        if (!string.IsNullOrWhiteSpace(result))
                        {
                            await cacheService.ReleaseLock("ThresholdPayaSatnaAmountLock");
                            await GetThresholdFromCatcheAndUpdateDB(dispatcherMessage, requestManager, inputRequestModel, result);
                        }
                        else
                        {
                            dispatcherMessage.X_Www_Form_Urlencoded_Content = OutputRequestModel.Create(dispatcherMessage);
                            dispatcherMessage.ContentType = "application/x-www-form-urlencoded";
                            dispatcherMessage.HttpMethod = HttpMethodType.Post;
                        }
                    }
                    else
                        await GetThresholdFromCatcheAndUpdateDB(dispatcherMessage, requestManager, inputRequestModel, result);

                }

            }
            catch (MediatorException)
            {
                await cacheService.ReleaseLock("ThresholdPayaSatnaAmountLock");
                throw;
            }
            catch (Exception exception)
            {
                logger.MediatorInFlowCatch("InFlowException", exception);
                await cacheService.ReleaseLock("ThresholdPayaSatnaAmountLock");
                throw new MediatorException("InFlowException", 0);
            }
        }

       

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                dynamic deserializeResponse = null;
                await Policy<dynamic>
                    .Handle<InvalidOperationException>()
                    .FallbackAsync(async cancellationToken => deserializeResponse = await dispatcherMessage.EndPointResponse.XmlDeserialize<GeneralVO>())
                    .ExecuteAsync(async () => deserializeResponse = await dispatcherMessage.EndPointResponse.XmlDeserialize<ResponseModel>());

               
                if (deserializeResponse is ResponseModel responseModel)
                {
                    var message = await requestManager.GetThirdPartyResultMessages("Core", responseModel.RsCode);
                    if (message.RsCode == 1)
                    {
                        dispatcherMessage.EndPointResponse = ResultModel.Create(message,dispatcherMessage, responseModel);
                        var key = "PayaMaxPayOrderAmount";
                        var expiresIn = TimeSpan.FromSeconds(dispatcherMessage.ApiOptions["In-ThresholdPayaSatnaExpireTime"].ToSafeDouble());
                        await cacheService.SetAsync(key, ResultDataModel.Create(responseModel).ToSafeJson(), expiresIn);
                       
                        long thresholdAmount = 0;
                        if (dispatcherMessage.GetExtraValue<long>("REQUEST-Mediator.In.Core.GetMinMaxAmountForRegisterRequestDetails") != 0)
                        {
                            thresholdAmount = dispatcherMessage.GetExtraValue<long>("REQUEST-Mediator.In.Core.GetMinMaxAmountForRegisterRequestDetails");
                        }
                        else
                            thresholdAmount = (long)dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>().ThresholdAmount;
                        if (thresholdAmount > responseModel.AchMaxPayOrderAmount.ToSafeLong() || thresholdAmount < responseModel.SatnaMinPayOrderAmount.ToSafeLong())
                        {
                            message = await requestManager.GetResultMessageByRsCode(4419);
                            dispatcherMessage.EndPointResponse = ResultModel.Create(message,dispatcherMessage);
                            UpdateTransactionToFailed(dispatcherMessage, message);
                        }
                        else
                        {
                            UpdateTransactionSetThresholdAmount(dispatcherMessage, responseModel.AchMaxPayOrderAmount.ToSafeLong());
                        }
                    }
                    else
                    {
                        if (!string.IsNullOrEmpty(responseModel.ErrorMessage))
                        {
                            message.FaMessage = responseModel.ErrorMessage;
                        }
                        dispatcherMessage.EndPointResponse = ResultModel.Create(message,dispatcherMessage);
                        UpdateTransactionToFailed(dispatcherMessage, message);
                    }
                }
                else
                {
                    var generalModel = deserializeResponse as GeneralVO;
                    var message = await requestManager.GetThirdPartyResultMessages("Core", generalModel.rsCode);
                    if (!string.IsNullOrEmpty(generalModel.errorMessage))
                    {
                        message.FaMessage = generalModel.errorMessage;
                    }
                    dispatcherMessage.EndPointResponse = ResultModel.Create(message,dispatcherMessage);
                    UpdateTransactionToFailed(dispatcherMessage, message);
                }
                dispatcherMessage.ContentType = "application/json";
            }
            catch (Exception exception)
            {
                logger.MediatorOutFlowCatch("OutFlowException", exception);
                throw new MediatorException("OutFlowException", 0);
            }
            finally
            {
                await cacheService.ReleaseLock("ThresholdPayaSatnaAmountLock");
            }
        }

        private async Task GetThresholdFromCatcheAndUpdateDB(DispatcherMessage dispatcherMessage, IRequestManager requestManager, InputRequestModel inputRequestModel, string result)
        {
            var response = result.JsonDeserialize<ResultDataModel>();

            if (inputRequestModel.ThresholdAmount > response.PayaMaxPayOrderAmount.ToSafeLong() || inputRequestModel.ThresholdAmount < response.SatnaMinPayOrderAmount.ToSafeLong())
            {
                var message = await requestManager.GetResultMessageByRsCode(4419);
                dispatcherMessage.EndPointResponse = ResultModel.Create(message, dispatcherMessage);
                UpdateTransactionToFailed(dispatcherMessage, message);
                dispatcherMessage.EndPointResponse = ResultModel.Create(message, dispatcherMessage);
            }
            else
            {
                UpdateTransactionSetThresholdAmount(dispatcherMessage, (long)inputRequestModel.ThresholdAmount);
                var message = await requestManager.GetResultMessageByRsCode(1);
                dispatcherMessage.EndPointResponse = ResultModel.Create(message, dispatcherMessage);
            }
            dispatcherMessage.IsPreMediationStep = true;
        }
      
        private void UpdateTransactionToFailed(DispatcherMessage dispatcherMessage, Message message)
        {
            var transaction = dispatcherMessage.Transactions.Last();
            transaction.RsCode = 0;
            var transactionObject = (GroupPaymentTransaction)transaction.TransactionObject;

            transactionObject.JobState = GroupPymentJobState.Failed;
            transactionObject.RsCode = message.RsCode;
            transactionObject.Message = message.FaMessage;
        }

        private void UpdateTransactionSetThresholdAmount(DispatcherMessage dispatcherMessage, long thresholdAmount)
        {
            var transaction = dispatcherMessage.Transactions.Last();
            var transactionObject = (GroupPaymentTransaction)transaction.TransactionObject;
            transactionObject.ThresholdAmount = thresholdAmount;
        }
    }

   

   
}
