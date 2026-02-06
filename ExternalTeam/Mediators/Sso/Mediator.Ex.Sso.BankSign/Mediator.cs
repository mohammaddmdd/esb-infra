using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using Mediator.Ex.Sso.BankSign.Shared;
using Mediator.Ex.Sso.BankSign.Models;
using Mediator.Ex.Sso.BankSign.Helpers;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.Ex.Sso.BankSign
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

                if (string.IsNullOrEmpty(inputRequest.DataToBeDisplayed) && dispatcherMessage.StaticValues.TryGetValue(BankSignConst.DataToBeDisplayed, out var dataToDisplay))
                    inputRequest.DataToBeDisplayed = dataToDisplay;

                var authorization = GetAuthorization(dispatcherMessage);
                var requestHeaders = new Dictionary<string, string> { { BankSignConst.Authorization, authorization } };
                HeadersHelper.AddHeaders(dispatcherMessage, requestHeaders);

                var ssoClientId = dispatcherMessage.ApiOptions[BankSignConst.SsoClientId];
                var reqType = dispatcherMessage.StaticValues[BankSignConst.RequestType];
                var reqId = Guid.NewGuid().ToString().Replace("-", "");
                var guid = $@"{ssoClientId}-{DateTime.Now:yyyyMMddHHmmss}{reqType}-{reqId}";

                var outputRequest = OutputRequest.Create(guid, reqId, reqType, inputRequest);

                dispatcherMessage.SecondaryBodyBytes = outputRequest.ToSafeJson().ConvertToBytes();
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.ContentType = BankSignConst.JsonContentType;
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
                    throw new MediatorException("SsoBankSignResponseIsNull", (int)RsCodeType.InvalidServerResponse);

                var message = response.RsCode == (int)BankSignRsCodeType.SUCCESSFUL_SIGN
                   ? await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult)
                   : await requestManager.GetThirdPartyResultMessagesOrSelectRsCode(BankSignConst.SourceName, response?.RsCode.ToSafeString());

                if (!string.IsNullOrWhiteSpace(response?.ErrorMessage?.Message))
                    message.FaMessage = response?.ErrorMessage?.Message;

                var result = Result.Create(message, response);

                dispatcherMessage.RequestHeaders.Remove(BankSignConst.Authorization);
                dispatcherMessage.EndPointResponse = result.ToSafeJson();
                dispatcherMessage.ContentType = BankSignConst.JsonContentType;
                dispatcherMessage.SetExtraValue($"RESPONSE-{dispatcherMessage.GetMediatorName()}", dispatcherMessage.EndPointResponse);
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

        private string GetAuthorization(DispatcherMessage dispatcherMessage)
        {
            if (dispatcherMessage.RequestHeaders.TryGetValue(BankSignConst.AccessToken, out var accessTokenHeader) && !string.IsNullOrWhiteSpace(accessTokenHeader.FirstOrDefault()))
                return accessTokenHeader.FirstOrDefault();
            else
            {
                var oauthTokenInputRequest = dispatcherMessage.GetExtraValue<string>($"{BankSignConst.Response}-{BankSignConst.OAuthTokenMediatorName}")?.JsonDeserialize<OAuthTokenInputRequest>();

                if (oauthTokenInputRequest?.ResultData == null || !oauthTokenInputRequest.IsSuccess || oauthTokenInputRequest.RsCode != (int)RsCodeType.SuccessResult)
                    throw new MediatorException("OAuthGetTokenResultIsNotValid", (int)RsCodeType.InvalidServerResponse);
                else
                    return $"{BankSignConst.Bearer} {oauthTokenInputRequest.ResultData.AccessToken}";
            }
        }
    }
    #endregion
}

