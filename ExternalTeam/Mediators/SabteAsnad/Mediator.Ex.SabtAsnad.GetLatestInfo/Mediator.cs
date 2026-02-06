using Mediator.Ex.SabtAsnad.GetLatestInfo.Models;
using Mediator.Ex.SabtAsnad.GetLatestInfo.Shared;
using Microsoft.Extensions.Logging;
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
using Mediator.Ex.SabtAsnad.GetLatestInfo.Helpers;

namespace Mediator.Ex.SabtAsnad.GetLatestInfo
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                inputRequest.Validate();
                if (dispatcherMessage.StaticValues["SabteAsnadGsbEnable"].ToSafeBool())
                {
                    var auth = $"{dispatcherMessage.ApiOptions[SabtAsnadConst.GsbUsername]}:{dispatcherMessage.ApiOptions[SabtAsnadConst.GsbPassword]}";
                    HeadersHelper.AddAuthHeader(dispatcherMessage, auth);
                }               

                var outputRequest = OutputRequest.Create(
                    inputRequest,
                    dispatcherMessage.ApiOptions[SabtAsnadConst.SabtAsnadUsername],
                    dispatcherMessage.ApiOptions[SabtAsnadConst.SabtAsnadPassword]);

                dispatcherMessage.SecondaryBodyBytes = outputRequest.ToJson().ConvertToBytes();
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.ContentType = SabtAsnadConst.ContentType;
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeType.UnknownError);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                if (string.IsNullOrEmpty(dispatcherMessage.EndPointResponse))
                    throw new MediatorException("SabtAsnadResponseIsNull", (int)RsCodeType.UnknownError);

                var response = dispatcherMessage.EndPointResponse.JsonDeserialize<Response>();

                var message = await requestManager.GetThirdPartyResultMessages(SabtAsnadConst.SourceName, response?.Result?.Code);

                if (message.RsCode == (int)RsCodeType.UnknownError)
                    message.FaMessage = response?.Result?.Message;

                dispatcherMessage.EndPointResponse = Result.Set(message, response).ToJson();
                dispatcherMessage.ContentType = SabtAsnadConst.ContentType;
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeType.UnknownError);
            }
        }
    }
}
