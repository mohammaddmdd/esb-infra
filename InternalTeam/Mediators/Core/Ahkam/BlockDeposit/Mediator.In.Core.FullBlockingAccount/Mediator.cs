using Microsoft.Extensions.Logging;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using System;
using System.IO;
using System.Threading.Tasks;
using System.Xml.Linq;
using Mediator.In.Core.FullBlockingAccount.Helpers;
using Mediator.In.Core.FullBlockingAccount.Models;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace Mediator.In.Core.FullBlockingAccount
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var content = dispatcherMessage.GetExtraValue<string>("REQUEST-" + dispatcherMessage.GetMediatorName());
                var requestItem = string.IsNullOrEmpty(content) ?
                    dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>() :
                    content.JsonDeserialize<InputRequestModel>();

                var getTran = await CommonHelper.GetRequestTransactionId(dispatcherMessage, requestItem);

                dispatcherMessage.X_Www_Form_Urlencoded_Content = OutputRequestModel.CreateRequest(dispatcherMessage, requestItem, getTran.RequestTransactionId);

                await CommonHelper.AddTransaction(dispatcherMessage, requestItem,getTran.TransactionId);

                dispatcherMessage.ContentType = "application/x-www-form-urlencoded";
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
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
                dynamic deserializedResult = null;
                Message message;

                await Policy<dynamic>
               .Handle<InvalidOperationException>()
               .FallbackAsync(async (cancellationToken) => deserializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<GeneralVO>())
               .ExecuteAsync(async () => deserializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<ResponseModel>());

                if (deserializedResult is ResponseModel result)
                {
                    message = await requestManager.GetThirdPartyResultMessages("Core", result.RsCode);
                    if (message.RsCode == 1)
                    {
                        dispatcherMessage.EndPointResponse = ResultModel.Create(message, result);
                        await CommonHelper.CompeleteTransaction(dispatcherMessage, message, result.RsCode, result);
                    }
                    else
                    {
                        message.FaMessage = string.IsNullOrEmpty(result.ErrorMessage) ? message.FaMessage : result.ErrorMessage;
                        dispatcherMessage.EndPointResponse = ResultModel.Create(message);
                        await CommonHelper.CompeleteTransaction(dispatcherMessage, message, result.RsCode, null);
                    }
                }
                else
                {
                    var generalResult = deserializedResult as GeneralVO;
                    message = await requestManager.GetThirdPartyResultMessages("Core", generalResult.rsCode);
                    message.FaMessage = string.IsNullOrEmpty(generalResult.errorMessage) ? message.FaMessage : generalResult.errorMessage;
                    dispatcherMessage.EndPointResponse = ResultModel.Create(message);
                    await CommonHelper.CompeleteTransaction(dispatcherMessage, message, generalResult.rsCode, null);
                }
                dispatcherMessage.ContentType = "application/json";
                dispatcherMessage.SetExtraValue("RESPONSE-" + dispatcherMessage.GetMediatorName(), dispatcherMessage.EndPointResponse);
            }
            catch (Exception ex)
            {
                var message = await requestManager.GetResultMessageByRsCode(0);
                await CommonHelper.CompeleteTransaction(dispatcherMessage, message, null, null);
                logger.MediatorOutFlowCatch("OutFlowException", ex);
                throw new MediatorException("OutFlowException", 0);
            }
        }
    }
}
