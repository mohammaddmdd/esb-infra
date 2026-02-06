using Mediator.Ex.Safteh.EndorsementRequest.Helpers;
using Mediator.Ex.Safteh.EndorsementRequest.Models;
using Mediator.Ex.Safteh.EndorsementRequest.Shared;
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
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Mediator.Ex.Safteh.EndorsementRequest
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var saftehToken = dispatcherMessage.GetExtraValue<string>(SaftehConst.SaftehToken);
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                var outputRequest = OutputRequest.Create(inputRequest);

                var headersKeyValues = new Dictionary<string, string>
                {
                    { SaftehConst.TerminalId, dispatcherMessage.ApiOptions[SaftehConst.SaftehTerminalId] },
                    { SaftehConst.Token, saftehToken },
                    { SaftehConst.ClientInfo, inputRequest.ClientInfo },
                };
                HeadersHelper.AddHeaders(dispatcherMessage, headersKeyValues);

                dispatcherMessage.SecondaryBodyBytes = outputRequest.ToJson().ConvertToBytes();
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.ContentType = SaftehConst.JsonContentType;
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message,ex);
                throw new MediatorException(ex.Message,(int)RsCodeType.UnknownError);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var response = dispatcherMessage.EndPointResponse?.JsonDeserialize<Response>();
                if (response == null)
                    throw new MediatorException("SimataResponseIsNull", (int)RsCodeType.UnknownError);

                var message = response.ResCode == (int)RsCodeType.SuccessResult
                    ? await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult)
                    : await requestManager.GetThirdPartyResultMessages(SaftehConst.SourceName, response?.ResCode.ToSafeString());

                if (message.RsCode == (int) RsCodeType.UnknownError && !string.IsNullOrWhiteSpace(response?.ResMessage))
                    message.FaMessage = response?.ResMessage;

                dispatcherMessage.EndPointResponse = Result.Create(message, message.RsCode == (int)RsCodeType.SuccessResult ? response : null).ToJson();
                dispatcherMessage.ContentType = SaftehConst.JsonContentType;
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
