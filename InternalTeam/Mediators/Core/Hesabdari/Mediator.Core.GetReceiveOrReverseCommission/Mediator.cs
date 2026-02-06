using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Enums;
using System;
using System.Threading.Tasks;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Mediator.Core.GetReceiveOrReverseCommission.Models;
using Mediator.Core.GetReceiveOrReverseCommission.Helpers;

namespace Mediator.Core.GetReceiveOrReverseCommission
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();
                Validator.ValidateRequest(inputRequestModel);
                dispatcherMessage.X_Www_Form_Urlencoded_Content = OutputRequestModel.Create(dispatcherMessage, inputRequestModel);
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.ContentType = "application/x-www-form-urlencoded";
                if (inputRequestModel.ReturnOnlyCommissionAmount.HasValue && inputRequestModel.ReturnOnlyCommissionAmount.ToSafeBool())
                {
                    dispatcherMessage.Irreversible = true;
                }
                await TransactionHelper.AddTransactionAsync(dispatcherMessage, logger, inputRequestModel);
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
                dynamic serializeResult = null;
                await Policy<dynamic>
                     .Handle<InvalidOperationException>()
                     .FallbackAsync(async cancellationToken => serializeResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<GeneralVO>())
                     .ExecuteAsync(async () => serializeResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<ResponseModel>());

                if (serializeResult is ResponseModel responseModel)
                {
                    if (responseModel.RsCode.ToLower() == "ac_01")
                    {
                        var message = await requestManager.GetResultMessageByRsCode(1);
                        var transactionId = TransactionHelper.UpdateSuccessTransactionAndGetTransactionId(dispatcherMessage, message, responseModel);
                        dispatcherMessage.EndPointResponse = ResultModel.Create(message, responseModel, transactionId);
                    }
                    else
                    {
                        var message = await requestManager.GetThirdPartyResultMessages("Core", responseModel.RsCode);
                        TransactionHelper.UpdateFailedTransaction(dispatcherMessage, message.RsCode, responseModel.RsCode, responseModel.ErrorMessage);
                        if (!string.IsNullOrEmpty(responseModel.ErrorMessage))
                        {
                            message.FaMessage = responseModel.ErrorMessage;
                        }
                        dispatcherMessage.EndPointResponse = ResultModel.Create(message);
                    }
                }
                else
                {
                    var generalModel = serializeResult as GeneralVO;
                    var message = await requestManager.GetThirdPartyResultMessages("Core", generalModel.rsCode);
                    TransactionHelper.UpdateFailedTransaction(dispatcherMessage, message.RsCode, generalModel.rsCode, generalModel.errorMessage);
                    if (!string.IsNullOrEmpty(generalModel.errorMessage))
                    {
                        message.FaMessage = generalModel.errorMessage;
                    }
                    dispatcherMessage.EndPointResponse = ResultModel.Create(message);
                }
                dispatcherMessage.ContentType = "application/json";
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch("OutFlowException", ex);
                throw new MediatorException("OutFlowException", 0);
            }
        }
    }
}