using System;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using Mediator.Ex.Safteh.EndorsementFinalize.Models;
using Mediator.Ex.Safteh.EndorsementFinalize.Shared;
using Mediator.Ex.Safteh.EndorsementFinalize.Helpers;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.Ex.Safteh.EndorsementFinalize
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var body = dispatcherMessage.GetExtraValue<string>($"REQUEST-{dispatcherMessage.GetMediatorName()}");
                if (string.IsNullOrEmpty(body))
                    body = dispatcherMessage.BodyBytes.ConvertToString();

                var inputRequest = body.JsonDeserialize<InputRequest>();                                
                var outputRequest = OutputRequest.Set(inputRequest);

                var saftehToken = dispatcherMessage.GetExtraValue<string>(SaftehConst.SaftehToken);

                CalculateHeaders(dispatcherMessage,saftehToken, inputRequest.ClientInfo);

                dispatcherMessage.SecondaryBodyBytes = outputRequest.ToSafeJson().ConvertToBytes();
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.ContentType = SaftehConst.JsonContentType;               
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
                    throw new MediatorException("EndPointResponseIsNull", (int)RsCodeType.InvalidServerResponse);

                var response = dispatcherMessage.EndPointResponse.JsonDeserialize<Response>();
                if (response == null)
                    throw new MediatorException("SimataResponseIsNull", (int)RsCodeType.InvalidServerResponse);

                var message = response.ResCode == (int)RsCodeType.SuccessResult
                     ? await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult)
                     : await requestManager.GetThirdPartyResultMessages(SaftehConst.SourceName, response.ResCode.ToSafeString());

                if (message.RsCode == (int)RsCodeType.UnknownError && !string.IsNullOrWhiteSpace(response.ResMessage))
                    message.FaMessage = response.ResMessage;

                var result = Result.Set(message, message.RsCode == (int)RsCodeType.SuccessResult ? response : null);

                dispatcherMessage.EndPointResponse = result.ToSafeJson();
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

        #region Pravate Methods

        public static void CalculateHeaders(DispatcherMessage dispatcherMessage, string saftehToken,string clientInfo)
        {
            var headersKeyValues = new Dictionary<string, string>
                {
                    { SaftehConst.TerminalId, dispatcherMessage.ApiOptions[SaftehConst.SaftehTerminalId] },
                    { SaftehConst.Token, saftehToken },
                    { SaftehConst.ClientInfo, clientInfo },
                };

            HeadersHelper.AddHeaders(dispatcherMessage, headersKeyValues);
        }

        #endregion
    }
}
