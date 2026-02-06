using System;
using Mediator.Ex.Pod.TransferList.Helpers;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System.Collections.Generic;
using Mediator.Ex.Pod.TransferList.Models;
using Mediator.Ex.Pod.TransferList.Shared;
using System.Net;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Linq;
using Mediator.Ex.Pod.TransferList.Models.TransactionalModels;
using Mediator.Ex.Pod.TransferList.Models.PodTransferModels;
using Mediator.Ex.Pod.TransferList.Interfaces;

namespace Mediator.Ex.Pod.TransferList
{
    /// <summary>
    /// ESBDGT-587 , ESBDGT-886
    ///  استعلام انتقال وجه از پاد
    /// </summary>
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                //کلمه HasRetry  عوض نمیشود چون PodTransfer  الان لایو شده 
                //مگرنه نام کلید به نام بهتری  تبدیل میشد

                IInputRequest inputRequest;
                var IsInPure = dispatcherMessage.GetExtraValue<bool?>(ConstVariable.HasRetry);

                if (IsInPure == true)
                    inputRequest = InPureInFlow(dispatcherMessage);
                else
                    inputRequest = PureInFlow(dispatcherMessage);

                var data = new Dictionary<string, string>
                {
                    { ConstVariable.Token, dispatcherMessage.ApiOptions[Settings.PodToken]},
                    { ConstVariable.TokenIssuer,dispatcherMessage.StaticValues[Settings.TokenIssuer] }
                };

               
                HeadersHelper.AddHeaders(dispatcherMessage, data);
                dispatcherMessage.HttpMethod = HttpMethodType.Get;
                dispatcherMessage.ContentType = ConstVariable.TextPlainContentType;
                dispatcherMessage.EndPointModel.QueryStrings = OutputRequstModel.Create(inputRequest);
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)ResultCodeTypes.UnknownError);
            }
        }
        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var response = dispatcherMessage.EndPointResponse?.JsonDeserialize<Response>();
                //کلمه HasRetry  عوض نمیشود چون PodTransfer  الان لایو شده 
                //مگرنه نام کلید به نام بهتری  تبدیل میشد

                var IsInPure = dispatcherMessage.GetExtraValue<bool?>(ConstVariable.HasRetry);

                if (IsInPure == true)
                {
                    await InPureOutFlow(dispatcherMessage, response, requestManager);
                }
                else
                {
                    await PureOutFlow(dispatcherMessage, response, requestManager);
                }
                dispatcherMessage.ContentType = ConstVariable.ContentTypeApplicationJson;
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)ResultCodeTypes.UnknownError);
            }

        }
        #region private methods

        private InPure InPureInFlow(DispatcherMessage dispatcherMessage)
        {

            var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InPure>();
            inputRequest.Offset = dispatcherMessage.StaticValues[ConstVariable.KeyOffset].ToSafeInt();
            inputRequest.Size = dispatcherMessage.StaticValues[ConstVariable.KeySize].ToSafeInt();
            int maxSize = dispatcherMessage.StaticValues[ConstVariable.MaxSize].ToSafeInt();
            inputRequest.Validate(maxSize);
            return inputRequest;
        }

        private Pure PureInFlow(DispatcherMessage dispatcherMessage)
        {
            var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<Pure>();
            return inputRequest;
        }

        private async Task InPureOutFlow(DispatcherMessage dispatcherMessage, Response response, IRequestManager requestManager)
        {
            int constCount = dispatcherMessage.StaticValues[ConstVariable.RetryCount].ToSafeInt();
            var countIteration = dispatcherMessage.GetExtraValue<int?>(ConstVariable.RetryCount);
            if (countIteration == null)
            {
                dispatcherMessage.SetExtraValue(ConstVariable.RetryCount, constCount);
                countIteration = constCount;
            }

            if (countIteration > 0)
            {
                if (response == null)
                {
                    dispatcherMessage.RepeatMediatorStep = true;
                    countIteration--;
                    dispatcherMessage.SetExtraValue(ConstVariable.RetryCount, countIteration);
                }
                else
                {
                    if (response.Result != null && response.Result.Any())
                    {
                        var message = (!response.HasError.GetValueOrDefault(true)) ?
                        await requestManager.GetResultMessageByRsCode((int)ResultCodeTypes.SuccessResult) :
                        await requestManager.GetThirdPartyResultMessages(ConstVariable.PodIpgSource, response.ErrorCode.ToSafeString());


                        var duplicateCodes = dispatcherMessage.StaticValues[Settings.DuplicateCodes].ToSafeString().Split(",", StringSplitOptions.RemoveEmptyEntries).ToList();
                        if (duplicateCodes.Contains(response.ErrorCode.ToSafeString()))
                            message.FaMessage = response.Message.ToSafeString();

                        if (message.RsCode == (int)ResultCodeTypes.UnknownError && !string.IsNullOrWhiteSpace(response?.Message))
                            message.FaMessage = response.Message;

                        var isSuccess = (message.RsCode == (int)ResultCodeTypes.SuccessResult);
                        dispatcherMessage.EndPointResponse = PodTransferResult.Create(message, response, isSuccess).ToSafeJson();
                        

                        countIteration = 0;
                        dispatcherMessage.SetExtraValue(ConstVariable.RetryCount, countIteration);
                        dispatcherMessage.RepeatMediatorStep = false;
                    }
                    else
                    {
                        dispatcherMessage.RepeatMediatorStep = true;
                        countIteration--;
                        dispatcherMessage.SetExtraValue(ConstVariable.RetryCount, countIteration);
                    }
                }
            }
            else
            {
                dispatcherMessage.RepeatMediatorStep = false;
                var timeOutMessage = await requestManager.GetResultMessageByRsCode((int)ResultCodeTypes.RequestTimeOut);
                dispatcherMessage.StatusCode = HttpStatusCode.RequestTimeout;
                dispatcherMessage.EndPointResponse = PodTransferResult.Create(timeOutMessage, null, false).ToSafeJson();
               
            }
        }
        private async Task PureOutFlow(DispatcherMessage dispatcherMessage, Response response, IRequestManager requestManager)
        {
            if (response == null)
                throw new MediatorException("PodResponseIsNull", (int)ResultCodeTypes.UnknownError);

            Message message;
            if (!response.HasError.GetValueOrDefault(true) && (response.Result == null || !response.Result.Any()))
            {
                message = await requestManager.GetResultMessageByRsCode((int)ResultCodeTypes.TransactionNotFound);
            }
            else
            {
                message = (!response.HasError.GetValueOrDefault(true)) ?
                            await requestManager.GetResultMessageByRsCode((int)ResultCodeTypes.SuccessResult) :
                            await requestManager.GetThirdPartyResultMessages(ConstVariable.PodIpgSource, response.ErrorCode.ToSafeString());
            }

            var duplicateCodes = dispatcherMessage.StaticValues[Settings.DuplicateCodes].ToSafeString().Split(",", StringSplitOptions.RemoveEmptyEntries).ToList();
            if (duplicateCodes.Contains(response.ErrorCode.ToSafeString()))
                message.FaMessage = response.Message.ToSafeString();

            if (message.RsCode == (int)ResultCodeTypes.UnknownError && !string.IsNullOrWhiteSpace(response?.Message))
                message.FaMessage = response.Message;

            var isSuccess = (message.RsCode == (int)ResultCodeTypes.SuccessResult || message.RsCode == (int)ResultCodeTypes.TransactionNotFound);
            dispatcherMessage.EndPointResponse = Result.Create(message, response, isSuccess).ToSafeJson();
        }
        #endregion
    }
}


