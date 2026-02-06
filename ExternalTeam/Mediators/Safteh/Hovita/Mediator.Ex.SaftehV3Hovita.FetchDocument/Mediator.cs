using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using Mediator.Ex.SaftehV3Hovita.FetchDocument.Helpers;
using Mediator.Ex.SaftehV3Hovita.FetchDocument.Models;
using Mediator.Ex.SaftehV3Hovita.FetchDocument.Shared;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Threading.Tasks;
using System;

//ESBEX-3634
namespace Mediator.Ex.SaftehV3Hovita.FetchDocument
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var token = dispatcherMessage.GetExtraValue<string>(MediatorConst.SaftehTokenV3Hovita);
                if (string.IsNullOrWhiteSpace(token))
                    throw new MediatorException("SaftehHovitaTokenIsNull", (int)RsCodeType.UnknownError);

                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                var outputRequest = OutputRequest.Create(inputRequest);
                var terminalId = CommonHelper.GetApiOptionOrStaticVal(dispatcherMessage, MediatorConst.TerminalIdValue);
                CalculateHeaders(dispatcherMessage, token, inputRequest.ClientInfo, terminalId);

                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.ContentType = MediatorConst.JsonContentType;
                dispatcherMessage.SecondaryBodyBytes = outputRequest.ToSafeJson().ConvertToBytes();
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
                if (string.IsNullOrWhiteSpace(dispatcherMessage.EndPointResponse))
                    throw new MediatorException("SaftehFetchDocumentResponseIsEmpty", (int)RsCodeType.InvalidServerResponse);

                var response = dispatcherMessage.EndPointResponse.JsonDeserialize<Response>() ?? throw new MediatorException("SaftehFetchDocumentResponseIsNull", (int)RsCodeType.InvalidServerResponse);

                Message message;

                if (response.ResCode.HasValue && response.ResCode == (int)RsCodeType.SuccessResult)
                    message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult);
                else
                {
                    var mappedUnsuccessRscodes = CommonHelper.GetApiOptionOrStaticVal(dispatcherMessage, MediatorConst.MappedUnsuccessRscodes, "20119:4866")?.SplitString(",").ToList();
                    var foundedResCode = mappedUnsuccessRscodes.FirstOrDefault(x => x.Contains(response.ResCode.ToString()));
                    if (!string.IsNullOrWhiteSpace(foundedResCode))
                        message = await requestManager.GetResultMessageByRsCode(foundedResCode.SplitString(":")[1].ToSafeInt());
                    else
                        message = await requestManager.GetThirdPartyResultMessagesOrSelectRsCode(MediatorConst.SourceName, response.ResCode.GetValueOrDefault((int)RsCodeType.InvalidServerResponse).ToSafeString());
                }

                if (message.RsCode == (int)RsCodeType.InvalidServerResponse && !string.IsNullOrWhiteSpace(response.ResMessage))
                    message.FaMessage = response.ResMessage;

                var result = Result.Create(message, response.Info);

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

        #region PrivateMethods

        private static void CalculateHeaders(DispatcherMessage dispatcherMessage, string token, string clientInfo, string terminalId)
        {
            var headersKeyValues = new Dictionary<string, string>
                {
                    { MediatorConst.TerminalId, terminalId},
                    { MediatorConst.ClientInfo, clientInfo },
                    { MediatorConst.Token, $"{token}" },
                };

            HeadersHelper.AddHeaders(dispatcherMessage, headersKeyValues);
        }

        #endregion
    }
}
