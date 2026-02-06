using System;
using System.Threading.Tasks;
using Mediator.Core.SearchBlockAndUnblockLetter.Models;
using Microsoft.Extensions.Logging;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.Core.SearchBlockAndUnblockLetter
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var isCallFromAnotherMediator = !string.IsNullOrEmpty(dispatcherMessage.GetExtraValue<string>("DepositNumberOrIBAN"));

            try
            {
                var depositNumber = isCallFromAnotherMediator ?
                    dispatcherMessage.GetExtraValue<string>("DepositNumberOrIBAN") :
                    dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>().DepositNumber;

                dispatcherMessage.X_Www_Form_Urlencoded_Content = OutputRequestModel.Create(dispatcherMessage, depositNumber);
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.ContentType = "application/x-www-form-urlencoded";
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
            if (dispatcherMessage.StatusCode == System.Net.HttpStatusCode.OK)
            {
                try
                {
                    dynamic deserializedResult = null;

                    await Policy<dynamic>
                   .Handle<InvalidOperationException>()
                   .FallbackAsync(async cancellationToken => deserializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<GeneralVO>())
                   .ExecuteAsync(async () => deserializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<BlockLetterReturnVO>());

                    if (deserializedResult is BlockLetterReturnVO responseModel)
                    {
                        var message = await requestManager.GetThirdPartyResultMessages("Core", responseModel.rsCode);
                        if (message.RsCode == 1)
                        {
                            dispatcherMessage.EndPointResponse = ResultModel.Create(message, responseModel);
                        }
                        else
                        {
                            if (!string.IsNullOrEmpty(responseModel.errorMessage))
                            {
                                message.FaMessage = responseModel.errorMessage;
                            }
                            dispatcherMessage.EndPointResponse = ResultModel.Create(message);
                        }
                    }
                    else
                    {
                        var generalModel = deserializedResult as GeneralVO;
                        var message = await requestManager.GetThirdPartyResultMessages("Core", generalModel.rsCode);
                        if (!string.IsNullOrEmpty(generalModel.errorMessage))
                        {
                            message.FaMessage = generalModel.errorMessage;
                        }
                        dispatcherMessage.EndPointResponse = ResultModel.Create(message);
                    }
                }
                catch (Exception exception)
                {
                    logger.MediatorOutFlowCatch("OutFlowException", exception);
                    throw new MediatorException("OutFlowException", 0);
                }
            }
            dispatcherMessage.SetExtraValue("SearchBlockAndUnblockLetter", dispatcherMessage.EndPointResponse);
            dispatcherMessage.ContentType = "application/json";
        }
    }
}