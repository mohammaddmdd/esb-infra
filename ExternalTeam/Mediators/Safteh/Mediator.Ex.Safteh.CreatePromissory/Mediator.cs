using System;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Cache;
using Mediator.Ex.Safteh.CreatePromissory.Shared;
using ServiceBus.ApiGateway.Core.Business.Helper;
using Mediator.Ex.Safteh.CreatePromissory.Models;
using Mediator.Ex.Safteh.CreatePromissory.Helpers;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

//ESBEX-2727
namespace Mediator.Ex.Safteh.CreatePromissory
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

                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                var outputRequest = OutputRequest.Create(inputRequest);

                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.ContentType = MediatorConst.JsonContentType;
                dispatcherMessage.SecondaryBodyBytes = outputRequest.ToSafeJson().ConvertToBytes();
                CalculateHeaders(dispatcherMessage, token, inputRequest.ClientInfo);

                dispatcherMessage.SetExtraValue(MediatorConst.InputClientInfo, inputRequest.ClientInfo);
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

                Result result;

                if (response.ResCode.HasValue && response.ResCode == (int)SafteRsCodeType.Success)
                    result = Result.Create(await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult), response);
                else
                {
                    var message = await requestManager.GetThirdPartyResultMessagesOrSelectRsCode(MediatorConst.SourceName, response.ResCode.ToSafeString());

                    if (message.RsCode == (int)RsCodeType.InvalidServerResponse && !string.IsNullOrWhiteSpace(response.ResMessage))
                        message.FaMessage = response.ResMessage;

                    result = Result.Create(message);
                }
                dispatcherMessage.EndPointResponse = result.ToSafeJson();
                dispatcherMessage.SetExtraValue($"{MediatorConst.Response}-{dispatcherMessage.GetMediatorName()}", dispatcherMessage.EndPointResponse);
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

        private static void CalculateHeaders(DispatcherMessage dispatcherMessage, string saftehToken, string clientInfo)
        {
            var headersKeyValues = new Dictionary<string, string>
            {
                    { MediatorConst.Authorization, $"{MediatorConst.Token} {saftehToken}" },
                    { MediatorConst.ClientInfo, clientInfo },
            };

            HeadersHelper.AddHeaders(dispatcherMessage, headersKeyValues);
        }

        #endregion

    }
}