using System;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;
using Mediator.Ex.Safteh.SettlementFinalize.Models;
using Mediator.Ex.Safteh.SettlementFinalize.Shared;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using Mediator.Ex.Safteh.SettlementFinalize.Helpers;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.Ex.Safteh.SettlementFinalize
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var bodyRequest = dispatcherMessage.GetExtraValue<string>($"{SaftehConst.Request}-{dispatcherMessage.GetMediatorName()}");
                if (string.IsNullOrWhiteSpace(bodyRequest))
                    bodyRequest = dispatcherMessage.BodyBytes.ConvertToString();

                var inputRequest = bodyRequest.JsonDeserialize<InputRequest>();
                var outputRequest = OutputRequest.Create(inputRequest);
                var saftehToken = dispatcherMessage.GetExtraValue<string>(SaftehConst.SaftehToken);
                var terminalId = dispatcherMessage.ApiOptions[SaftehConst.SaftehTerminalId];

                CalculateHeaders(dispatcherMessage, terminalId, saftehToken, inputRequest.ClientInfo);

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
                    throw new MediatorException("SaftehResponseIsNull", (int)RsCodeType.InvalidServerResponse);

                var message = response.ResCode == (int)RsCodeType.SuccessResult
                    ? await requestManager.GetResultMessageByRsCode(1)
                    : await requestManager.GetThirdPartyResultMessages(SaftehConst.SourceName, response.ResCode.ToSafeString());

                if (message.RsCode == 0)
                {
                    message.RsCode = (int)RsCodeType.InvalidServerResponse;
                    if (!string.IsNullOrEmpty(response.ResMessage))
                        message.FaMessage = response.ResMessage;
                    else
                        message.FaMessage = (await requestManager.GetResultMessageByRsCode((int)RsCodeType.InvalidServerResponse)).FaMessage;
                }

                var result = Result.Create(message, response);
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

        #region PRIVATE METHODS

        public void CalculateHeaders(DispatcherMessage dispatcherMessage, string terminalId, string saftehToken, string clientInfo)
        {
            var headers = new Dictionary<string, string>()
            {
                { SaftehConst.TerminalId,terminalId },
                { SaftehConst.Token , saftehToken },
                { SaftehConst.ClientInfo , clientInfo }
            };
            HeadersHelper.AddHeaders(dispatcherMessage, headers);
        }

        #endregion
    }
}
