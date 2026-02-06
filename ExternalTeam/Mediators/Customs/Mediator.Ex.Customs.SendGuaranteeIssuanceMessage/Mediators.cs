using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;
using System;
using Mediator.Ex.Customs.SendGuaranteeIssuanceMessage.Models;
using Mediator.Ex.Customs.SendGuaranteeIssuanceMessage.Shared;

namespace Mediator.Ex.Customs.SendGuaranteeIssuanceMessage
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();

                var outputRequest = OutputRequest.Create(inputRequest);

                dispatcherMessage.SecondaryBodyBytes = outputRequest.ConvertToBytes();
                dispatcherMessage.ContentType = "text/xml;charset=utf-8";
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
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
                    throw new MediatorException("ResponseIsNull", (int)RsCodeType.UnknownError);

                var response = (await dispatcherMessage.EndPointResponse?.XmlDeserialize<Response>());

                if (response == null)
                    throw new MediatorException("ResponseAfterDeserializeNull", (int)RsCodeType.UnknownError);

                ///ToDo:UnComment
                //var message = response == "t"
                //    ? await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult)
                //    : await requestManager.GetThirdPartyResultMessages("Customs", response);

                //if (message.RsCode == 0 && !string.IsNullOrWhiteSpace(finalResponse?.ResultMessage))
                //    message.FaMessage = finalResponse?.ResultMessage;

                //dispatcherMessage.EndPointResponse = Result.Create(message,response).ToJson();
                dispatcherMessage.ContentType = "application/json";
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
