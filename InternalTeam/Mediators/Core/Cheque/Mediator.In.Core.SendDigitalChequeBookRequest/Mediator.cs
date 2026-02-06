using Polly;
using System;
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
using ServiceBus.ApiGateway.Core.Business.Models;
using Mediator.In.Core.SendDigitalChequeBookRequest.Models;
using Mediator.In.Core.SendDigitalChequeBookRequest.Shared;
using Mediator.In.Core.SendDigitalChequeBookRequest.Helpers;

namespace Mediator.In.Core.SendDigitalChequeBookRequest
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                Validator.RemoveExtraHeaders(dispatcherMessage);

                (string requestCode, string signature) = InputRequestModel.CreateRequestModel(dispatcherMessage);
                dispatcherMessage.X_Www_Form_Urlencoded_Content = OutputRequest.Create(
                               requestCode, signature,
                               dispatcherMessage.ApiOptions[Consts.CoreUsername],
                               dispatcherMessage.ApiOptions[Consts.CorePassword],
                               dispatcherMessage.ApiOptions[Consts.CoreIP],
                               dispatcherMessage.ApiOptions[Consts.CoreCurrentBranch]
                               );

                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.ContentType = Consts.UrlEncodedContentType;
            }
            catch (MediatorException exception)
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
                var deserializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<GeneralVO>();
                Message message = await requestManager.GetThirdPartyResultMessages(Consts.SourceName, deserializedResult?.rsCode);
                if (message.RsCode == 1)
                    dispatcherMessage.EndPointResponse = Result.Create(message);
                else
                {
                    message.FaMessage = string.IsNullOrEmpty(deserializedResult?.errorMessage) ? message.FaMessage : deserializedResult.errorMessage;
                    dispatcherMessage.EndPointResponse = Result.Create(message);
                }
                dispatcherMessage.ContentType = Consts.ContentTypeJson;
                dispatcherMessage.FlowState = false;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }
    }
}