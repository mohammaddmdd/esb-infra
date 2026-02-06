using System;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;
using Mediator.Ex.Safteh.SettlementRequest.Shares;
using Mediator.Ex.Safteh.SettlementRequest.Models;
using Mediator.Ex.Safteh.SettlementRequest.Helpers;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.Ex.Safteh.SettlementRequest
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                var outputRequest = OutputRequest.Create(inputRequest);
                dispatcherMessage.SecondaryBodyBytes = outputRequest.ToSafeJson().ConvertToBytes();
                CalculateHeaders(dispatcherMessage, inputRequest.ClientInfo);
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.ContentType = MediatorConst.JsonContentType;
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
                var response = dispatcherMessage.EndPointResponse?.JsonDeserialize<Response>();
                if (response == null)
                    throw new MediatorException("SimataResponseIsNull", (int)RsCodeType.InvalidServerResponse);

                var message = response.ResCode == (int)SimataRsCodeType.Success
                     ? await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult)
                     : await requestManager.GetThirdPartyResultMessagesOrSelectRsCode(MediatorConst.SourceName, response.ResCode.ToSafeString(), (int)RsCodeType.InvalidServerResponse, (int)RsCodeType.UnknownError);

                if (message.RsCode == (int)RsCodeType.InvalidServerResponse && !string.IsNullOrEmpty(response?.ResMessage))
                    message.FaMessage = response.ResMessage;

                var result = Result.Create(message, response);
                dispatcherMessage.EndPointResponse = result.ToSafeJson();
                dispatcherMessage.ContentType = MediatorConst.JsonContentType;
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
        private void CalculateHeaders(DispatcherMessage dispatcherMessage, string clientInfo)
        {
            var terminalId = dispatcherMessage.ApiOptions[MediatorConst.SaftehTerminalId];
            var token = dispatcherMessage.GetExtraValue<string>(MediatorConst.SaftehToken);
            var headers = new Dictionary<string, string>()
            {
                { MediatorConst.Token, token},
                { MediatorConst.ClientInfo, clientInfo},
                { MediatorConst.TerminalId, terminalId},
            };
            HeadersHelper.AddHeaders(dispatcherMessage, headers);
        }
        #endregion
    }
}
