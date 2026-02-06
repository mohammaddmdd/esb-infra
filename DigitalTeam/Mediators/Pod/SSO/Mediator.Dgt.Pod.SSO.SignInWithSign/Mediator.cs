using Mediator.Dgt.Pod.SSO.SignInWithSign.Helpers;
using Mediator.Dgt.Pod.SSO.SignInWithSign.Models;
using Mediator.Dgt.Pod.SSO.SignInWithSign.Shared;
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
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using HeaderHelper = Mediator.Dgt.Pod.SSO.SignInWithSign.Helpers.HeaderHelper;

namespace Mediator.Dgt.Pod.SSO.SignInWithSign
{
    /// <summary>
    /// ESBDGT-536
    /// ورود با امضای دیجیتال با ارسال مشخصه کاربر
    /// </summary>
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var impureInputRequest = dispatcherMessage.GetExtraValue<string>($"{ConstVariables.PrefixRequest}-{dispatcherMessage.GetMediatorName()}");

                var isPure = string.IsNullOrWhiteSpace(impureInputRequest);

                var inputRequest = isPure ?
                    dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>() :
                    impureInputRequest.JsonDeserialize<InputRequest>();

                if (isPure)
                    CommonHelper.IsNullOrWhiteSpaceTimpeStamp(inputRequest.Timestamp);
                else
                    inputRequest.Timestamp = ((long)DateTime.UtcNow.Subtract(new DateTime(1970, 1, 1)).TotalMilliseconds).ToSafeString();

                var headerKeyId = dispatcherMessage.ApiOptions[Settings.HeaderKeyId];
                var headerTimestamp = dispatcherMessage.ApiOptions[Settings.HeaderTimestamp];
                var headerIdentity = dispatcherMessage.ApiOptions[Settings.HeaderIdentity];

                if (string.IsNullOrWhiteSpace(inputRequest.ClientId))
                {
                    dispatcherMessage.ApiOptions.TryGetValue(Settings.PodTokenModule, out string podTokenModule);
                    inputRequest.ClientId = dispatcherMessage.ApiOptions[GetClientConfig(podTokenModule)];
                }

                var payload = $"{headerKeyId}: {inputRequest.KeyId}\n{headerTimestamp}: {inputRequest.Timestamp}\n{headerIdentity}: {inputRequest.Identity}";
                string signedData = payload.SignSHA256(dispatcherMessage.ApiOptions[Settings.PrivateKey], logger);
                var authorizationValue = $"Signature keyId=\"{inputRequest.KeyId}\",signature=\"{signedData}\",headers=\"{headerKeyId} {headerTimestamp} {headerIdentity}\"";

                var requestHeaders = new Dictionary<string, string>
                {
                    { "Authorization", authorizationValue },
                    { "Accept-Language", dispatcherMessage.ApiOptions[Settings.AcceptLanguage] }
                };

                HeaderHelper.AddOrUpdateRange(requestHeaders, dispatcherMessage);
                dispatcherMessage.EndPointModel.EndPointUri += $"/{inputRequest.Identity}";
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.ContentType = ConstVariables.ContentTypeUrlEncoded;
                dispatcherMessage.UrlEncodeParams = OutputRequest.Create(inputRequest);
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeTypes.UnknownError);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var response = dispatcherMessage.EndPointResponse?.JsonDeserialize<Response>();
                if (response == null)
                    throw new MediatorException("SignInWithSignIsNull", (int)RsCodeTypes.UnknownError);

                var message = (dispatcherMessage.IsSuccessStatusCode)
                                ? await requestManager.GetResultMessageByRsCode((int)RsCodeTypes.SuccessResult)
                                : await requestManager.GetThirdPartyResultMessages("DgtPodSSOSource", response.Error);

                var duplicateCodes = dispatcherMessage.StaticValues[Settings.DuplicateCode].ToSafeString().Split(",", StringSplitOptions.RemoveEmptyEntries).ToList();
                if (duplicateCodes.Contains(response.Error.ToSafeString()))
                    message.FaMessage = response.ErrorDescription.ToSafeString();

                if (message.RsCode == (int)RsCodeTypes.UnknownError && !string.IsNullOrWhiteSpace(response?.ErrorDescription))
                    message.FaMessage = response.ErrorDescription;

                dispatcherMessage.EndPointResponse = Result.Create(message, response).ToSafeJson();
                dispatcherMessage.ContentType = ConstVariables.ContentTypeApplicationJson;

                dispatcherMessage.SetExtraValue($"{ConstVariables.PrefixResponse}-{dispatcherMessage.GetMediatorName()}", dispatcherMessage.EndPointResponse);
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeTypes.UnknownError);
            }
        }

        private string GetClientConfig(string podTokenModule)
        {
            Enum.TryParse(typeof(PodTokenModule), podTokenModule, true, out object module);

            string clientKey = string.Empty ;

            switch (module)
            {
                case PodTokenModule.PodIpg:
                    clientKey = Settings.IpgClientId;
                    break;

                case PodTokenModule.PodDgt:
                    clientKey = Settings.DgtClientId;
                    break;

                default:
                    clientKey = Settings.DgtClientId;
                    break;
            }
            return clientKey;
        }
    }
}