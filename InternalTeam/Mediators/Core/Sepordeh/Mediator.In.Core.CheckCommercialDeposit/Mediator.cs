using Mediator.In.Core.CheckCommercialDeposit.Models;
using Mediator.In.Core.CheckCommercialDeposit.Shared;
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
using System;
using System.Threading.Tasks;

namespace Mediator.In.Core.CheckCommercialDeposit
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestContent = dispatcherMessage.GetExtraValue<string>($"REQUEST-{dispatcherMessage.GetMediatorName()}");
                if (string.IsNullOrEmpty(requestContent))
                    requestContent = dispatcherMessage.BodyBytes.ConvertToString();

                var inputRequestModel = requestContent.JsonDeserialize<InputRequestModel>();
                dispatcherMessage.X_Www_Form_Urlencoded_Content = OutputRequestModel.Create(dispatcherMessage, inputRequestModel);
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.ContentType = Consts.OutputContentType;
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception exception)
            {
                logger.MediatorInFlowCatch(exception.Message, exception);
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
                    var message = await requestManager.GetThirdPartyResultMessages(Consts.SourceName, responseModel.RsCode);
                    if (message.RsCode == 1)
                    {
                        dispatcherMessage.EndPointResponse = ResultModel.Create(message, responseModel);
                    }
                    else
                    {
                        if (!string.IsNullOrEmpty(responseModel.ErrorMessage))
                        {
                            message.FaMessage = responseModel.ErrorMessage;
                        }
                        dispatcherMessage.EndPointResponse = ResultModel.Create(message);
                    }
                }
                else
                {
                    var generalVoModel = deserializeResponse as GeneralVO;
                    var message = await requestManager.GetThirdPartyResultMessages(Consts.SourceName, generalVoModel?.rsCode);
                    if (!string.IsNullOrEmpty(generalVoModel?.errorMessage))
                    {
                        message.FaMessage = generalVoModel.errorMessage;
                    }
                    dispatcherMessage.EndPointResponse = ResultModel.Create(message);
                }

                dispatcherMessage.SetExtraValue($"RESPONSE-{dispatcherMessage.GetMediatorName()}", dispatcherMessage.EndPointResponse);
                dispatcherMessage.ContentType = Consts.ResultContentType;
            }
            catch (Exception exception)
            {
                logger.MediatorOutFlowCatch(exception.Message, exception);
                throw new MediatorException("OutFlowException", 0);
            }
        }
    }
}
