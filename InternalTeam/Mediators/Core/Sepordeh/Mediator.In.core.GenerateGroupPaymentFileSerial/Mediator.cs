using Mediator.In.core.GenerateGroupPaymentFileSerial.Models;
using Mediator.In.core.GenerateGroupPaymentFileSerial.Shared;
using Microsoft.Extensions.Logging;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Threading.Tasks;

namespace Mediator.In.core.GenerateGroupPaymentFileSerial
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                dispatcherMessage.X_Www_Form_Urlencoded_Content = OutputRequestModel.Create(dispatcherMessage);
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.ContentType = "application/x-www-form-urlencoded";
            }
            catch (MediatorException mex)
            {
                throw mex;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch("UnhandeledInflowExc", ex);
                throw new MediatorException("UnhandeledInflowExc", 0);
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
                    var message = await requestManager.GetThirdPartyResultMessages(Consts.SourceName, responseModel.RsCode);
                    if (message.RsCode == 1)
                    {
                        dispatcherMessage.EndPointResponse = ResultModel.Create(message, responseModel.FileName);
                    }
                    else
                    {                    
                        message.FaMessage = string.IsNullOrEmpty(responseModel.ErrorMessage) ? responseModel.ErrorMessage: message.FaMessage;
                        dispatcherMessage.EndPointResponse = ResultModel.Create(message);
                    }
                }
                else
                {
                    var generalVoModel = deserializeResponse as GeneralVO;
                    var message = await requestManager.GetThirdPartyResultMessages(Consts.SourceName, generalVoModel?.rsCode);
                    message.FaMessage = string.IsNullOrEmpty(generalVoModel.errorMessage) ? generalVoModel.errorMessage : message.FaMessage;
                    dispatcherMessage.EndPointResponse = ResultModel.Create(message);
                }

                dispatcherMessage.ContentType = "application/json";
            }
            catch (Exception exception)
            {
                logger.MediatorOutFlowCatch("UnhandeleOutFlowExc", exception);
                throw new MediatorException("UnhandeleOutFlowExc", 0);
            }

        }
    }
}