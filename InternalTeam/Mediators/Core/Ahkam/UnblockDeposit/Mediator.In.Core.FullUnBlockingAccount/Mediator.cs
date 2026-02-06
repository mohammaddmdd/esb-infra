using Mediator.In.Core.FullUnBlockingAccount.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Threading.Tasks;
using Mediator.In.Core.FullUnBlockingAccount.Helpers;
using ServiceBus.ApiGateway.Core.Business.Enums;

namespace Mediator.In.Core.FullUnBlockingAccount
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var content = dispatcherMessage.GetExtraValue<string>("REQUEST-" + dispatcherMessage.GetMediatorName());
                var inputRequestModel = string.IsNullOrEmpty(content) ?
                    dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>() :
                    content.JsonDeserialize<InputRequestModel>();
                var getTran = await CommonHelper.GetRequestTransactionId(dispatcherMessage, inputRequestModel);
                dispatcherMessage.X_Www_Form_Urlencoded_Content = OutputRequestModel.Create(inputRequestModel,dispatcherMessage, getTran.RequestTransactionId);
                dispatcherMessage.ContentType = "application/x-www-form-urlencoded";
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                await CommonHelper.AddTransactionAsync(dispatcherMessage, inputRequestModel,getTran.TransactionId);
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
                            dispatcherMessage.EndPointResponse = ResultModel.Create(message, responseModel);
                        CommonHelper.UpdateTransaction(dispatcherMessage, message, responseModel);
                        }
                        else
                        {
                            if (!string.IsNullOrEmpty(responseModel.ErrorMessage))
                                message.FaMessage = responseModel.ErrorMessage;
                            
                            dispatcherMessage.EndPointResponse = ResultModel.Create(message);
                        CommonHelper.UpdateTransaction(dispatcherMessage, message);
                    }
                }
                else
                {
                    var generalModel = deserializeResponse as GeneralVO;
                    var message = await requestManager.GetThirdPartyResultMessages("Core", generalModel.rsCode);
                    if (!string.IsNullOrEmpty(generalModel.errorMessage))
                        message.FaMessage = generalModel.errorMessage;
                    CommonHelper.UpdateTransaction(dispatcherMessage, message);
                    dispatcherMessage.EndPointResponse = ResultModel.Create(message);
                }
                dispatcherMessage.ContentType = "application/json";
                dispatcherMessage.SetExtraValue("RESPONSE-" + dispatcherMessage.GetMediatorName(), dispatcherMessage.EndPointResponse);
            }
            catch (Exception exception)
            {
                var message = await requestManager.GetResultMessageByRsCode(0);
                CommonHelper.UpdateTransaction(dispatcherMessage, message);
                logger.MediatorOutFlowCatch("OutFlowException", exception);
                throw new MediatorException("OutFlowException", 0);
            }
        }
    }
}
