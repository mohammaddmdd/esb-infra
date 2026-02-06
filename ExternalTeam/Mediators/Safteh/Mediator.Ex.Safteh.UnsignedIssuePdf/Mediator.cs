using System;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Helper;
using Mediator.Ex.Safteh.UnsignedIssuePdf.Models;
using Mediator.Ex.Safteh.UnsignedIssuePdf.Shared;
using Mediator.Ex.Safteh.UnsignedIssuePdf.Helpers;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

//ESBEX-2725
namespace Mediator.Ex.Safteh.UnsignedIssuePdf
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var token = dispatcherMessage.GetExtraValue<string>(MediatorConst.SaftehTokenV3);
                if (string.IsNullOrWhiteSpace(token))
                    throw new MediatorException("SaftehTokenIsNull", (int)RsCodeType.UnknownError);

                var body = dispatcherMessage.GetExtraValue<string>($"{MediatorConst.Request}-{dispatcherMessage.GetMediatorName()}");

                if (string.IsNullOrWhiteSpace(body))
                    body = dispatcherMessage.BodyBytes.ConvertToString();

                var inputRequest = body.JsonDeserialize<InputRequest>();                

                var methodName = string.Format(dispatcherMessage.ApiOptions[MediatorConst.MethodName], inputRequest.RequestId);

                dispatcherMessage.HttpMethod = HttpMethodType.Get;
                dispatcherMessage.EndPointModel.MethodName = methodName;
                CalculateHeaders(dispatcherMessage, token, inputRequest.ClientInfo);                                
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
                    throw new MediatorException("SaftehResponseIsEmpty", (int)RsCodeType.InvalidServerResponse);

                var response = dispatcherMessage.EndPointResponse.JsonDeserialize<Response>();

                if (response is null)
                    throw new MediatorException("SaftehResponseIsNull", (int)RsCodeType.InvalidServerResponse);

                var message = response.ResCode == (int)RsCodeType.SuccessResult
                    ? await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult)
                    : await requestManager.GetThirdPartyResultMessagesOrSelectRsCode(MediatorConst.SourceName, response.ResCode.ToSafeString());

                if (message.RsCode == (int)RsCodeType.InvalidServerResponse && !string.IsNullOrWhiteSpace(response.ResMessage))
                    message.FaMessage = response.ResMessage;

                var result = Result.Create(message, message.RsCode == (int)RsCodeType.SuccessResult ? response : null);

                dispatcherMessage.EndPointResponse = result.ToSafeJson();
                dispatcherMessage.ContentType = MediatorConst.JsonContentType;

                dispatcherMessage.SetExtraValue($"{MediatorConst.Response}-{dispatcherMessage.GetMediatorName()}",dispatcherMessage.EndPointResponse);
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

        private static void CalculateHeaders(DispatcherMessage dispatcherMessage, string saftehToken, string clientInfo)
        {
            var headersKeyValues = new Dictionary<string, string>
        {
                    { MediatorConst.Authorization, $"Token {saftehToken}" },
                    { MediatorConst.ClientInfo, clientInfo },
                };

            HeadersHelper.AddHeaders(dispatcherMessage, headersKeyValues);
        }

        #endregion
    }
}